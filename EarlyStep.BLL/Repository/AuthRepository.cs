using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.AccountRequests;
using EarlyStep.Contracts.DTOS.Responses.AccountResponses;
using EarlyStep.DAL.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace EarlyStep.BLL.Repository;

public class AuthRepository : IAuthRepository
    {
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly RoleManager<ApplicationRole> _roleManager;


    public AuthRepository(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        RoleManager<ApplicationRole> roleManager,
        ITokenService tokenService)
        {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _roleManager = roleManager;

        }

    public async Task<bool> RegisterAsync(RegisterRequests register, CancellationToken cancellationToken = default)
        {
        if (register.Password != register.ConfirmPassword)
            return false;

        var exists = await _userManager.FindByEmailAsync(register.Email);
        if (exists != null)
            return false;

        // تحقق إن الرول المطلوب موجود من الأساس (مسموح بيه)
        var allowedRoles = new[] { "ولي أمر", "معلم/ة", "أخصائي/ة" };
        if (!allowedRoles.Contains(register.Role))
            return false;

        var user = new ApplicationUser
            {
            FullName = register.FullName,
            Email = register.Email,
            UserName = register.Email
            };

        var result = await _userManager.CreateAsync(user, register.Password);
        if (!result.Succeeded)
            {
            var errors = result.Errors.Select(e => e.Description);
            throw new Exception(string.Join(", ", errors));
            }

        // إنشاء الرول لو مش موجود، وربطه باليوزر
        if (!await _roleManager.RoleExistsAsync(register.Role))
            await _roleManager.CreateAsync(new ApplicationRole { Name = register.Role });

        await _userManager.AddToRoleAsync(user, register.Role);

        return true;
        }
    public async Task<AuthResponse?> LoginAsync(
        LoginRequests login,
        CancellationToken cancellationToken = default)
        {
        var user = await _userManager.FindByEmailAsync(login.Email);

        if (user == null)
            return null;

        if (!user.IsActive)
            return null;

        // Prevent login before email confirmation
        if (!user.EmailConfirmed) //
            throw new Exception("Please confirm your email first.");

        var result = await _signInManager.CheckPasswordSignInAsync(
            user,
            login.Password,
            lockoutOnFailure: false);

        if (!result.Succeeded)
            return null;

        return await _tokenService.CreateTokenAsync(user);
        }

    public async Task<IdentityResult> ConfirmEmailAsync(
        string userId,
        string token,
        CancellationToken cancellationToken = default)
        {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            {
            return IdentityResult.Failed(
                new IdentityError
                    {
                    Description = "User not found."
                    });
            }

        var decodedToken =
            Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));

        return await _userManager.ConfirmEmailAsync(user, decodedToken);
        }
    }