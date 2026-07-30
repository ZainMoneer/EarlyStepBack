using EarlyStep.Contracts.DTOS.Requests.AccountRequests;
using EarlyStep.Contracts.DTOS.Responses.AccountResponses;
using Microsoft.AspNetCore.Identity;

namespace EarlyStep.BLL.Interfaces;

public interface IAuthRepository
    {
    Task<bool> RegisterAsync(RegisterRequests register, CancellationToken cancellationToken = default);
    Task<AuthResponse?> LoginAsync(LoginRequests login, CancellationToken cancellationToken = default);
    Task<IdentityResult> ConfirmEmailAsync(string userId, string token, CancellationToken cancellationToken = default);

    }