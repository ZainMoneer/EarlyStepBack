using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.SpecialistRequests;
using EarlyStep.Contracts.DTOS.Responses.SpecialistResponses;
using EarlyStep.DAL.Data;
using EarlyStep.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EarlyStep.BLL.Repository;

[Authorize(Roles = "أخصائي/ة")]

public class SpecialistRepository : ISpecialistRepository
    {
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public SpecialistRepository(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
        {
        _context = context;
        _userManager = userManager;
        }
    public async Task<SpecialistDashboardResponse>
        GetDashboardAsync(
            Guid specialistId,
            CancellationToken cancellationToken = default)
        {
        var totalChildren = await _context.Children
            .CountAsync(
                c => c.SpecialistId == specialistId,
                cancellationToken);


        var totalReports = await _context.Reports
            .CountAsync(
                r => r.SpecialistId == specialistId,
                cancellationToken);

        return new SpecialistDashboardResponse
            {
            TotalChildren = totalChildren,

            TotalReports = totalReports,

            };
        }
    public async Task<List<SpecialistChildResponse>>
        GetChildrenAsync(
            Guid specialistId,
            CancellationToken cancellationToken = default)
        {
        return await _context.Children
            .Include(c => c.Parent)
            .Where(c => c.SpecialistId == specialistId)
            .Select(c => new SpecialistChildResponse
                {
                Id = c.Id,

                FullName = c.FullName,

                ParentId = c.ParentId,

                ParentName = c.Parent.FullName,

                Age = c.Age,

                Gender = c.Gender.ToString()
                })
            .ToListAsync(cancellationToken);
        }
    public async Task<List<TeacherResponse>>
    GetTeachersAsync(
        CancellationToken cancellationToken = default)
        {
        var teachers = await _userManager
            .GetUsersInRoleAsync("معلم/ة");

        return teachers
            .Where(t => t.IsActive)
            .Select(t => new TeacherResponse
                {
                Id = t.Id,
                FullName = t.FullName
                })
            .ToList();
        }

    public async Task<bool> AssignTeacherToChildAsync(
        Guid specialistId,
        AssignTeacherRequest request,
        CancellationToken cancellationToken = default)
        {
        // التأكد أن المعلم موجود
        var teacher = await _context.Users
            .FirstOrDefaultAsync(
                u => u.Id == request.TeacherId,
                cancellationToken);

        if (teacher == null)
            return false;

        // التأكد أن هناك أطفال
        if (request.ChildIds == null || !request.ChildIds.Any())
            return false;

        // جلب الأطفال التابعين لهذا الأخصائي فقط
        var children = await _context.Children
            .Where(c =>
                request.ChildIds.Contains(c.Id) &&
                c.SpecialistId == specialistId)
            .ToListAsync(cancellationToken);

        // إذا لم نجد كل الأطفال المطلوبة
        if (children.Count != request.ChildIds.Count)
            return false;

        // تعيين المعلم لجميع الأطفال
        foreach (var child in children)
            {
            child.TeacherId = request.TeacherId;
            }

        await _context.SaveChangesAsync(cancellationToken);

        return true;
        }

    }