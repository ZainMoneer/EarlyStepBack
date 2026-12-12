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

        // Per child: how many plan activities it has and how many are completed (cancelled plans
        // are left out). One query; the three counts below are worked out from it.
        var planProgress = await _context.Children
            .AsNoTracking()
            .Where(c => c.SpecialistId == specialistId)
            .Select(c => new
                {
                Total = _context.TrainingPlanActivities.Count(a =>
                    a.TrainingPlan.ChildId == c.Id &&
                    a.TrainingPlan.Status != TrainingPlanStatus.Cancelled),
                Completed = _context.TrainingPlanActivities.Count(a =>
                    a.TrainingPlan.ChildId == c.Id &&
                    a.TrainingPlan.Status != TrainingPlanStatus.Cancelled &&
                    a.IsCompleted)
                })
            .ToListAsync(cancellationToken);

        return new SpecialistDashboardResponse
            {
            TotalChildren = totalChildren,

            TotalReports = totalReports,

            ChildrenWithoutPlan = planProgress.Count(p => p.Total == 0),
            ChildrenCompletedPlan = planProgress.Count(p => p.Total > 0 && p.Completed == p.Total),
            ChildrenActivePlan = planProgress.Count(p => p.Total > 0 && p.Completed < p.Total),
            };
        }

    public async Task<List<SpecialistChildResponse>>
        GetChildrenAsync(
            Guid specialistId,
            CancellationToken cancellationToken = default)
        {
        return await _context.Children
            .AsNoTracking()
            .Where(c => c.SpecialistId == specialistId)
            .Select(c => new SpecialistChildResponse
                {
                Id = c.Id,
                FullName = c.FullName,
                ParentId = c.ParentId,
                ParentName = c.Parent.FullName,
                Age = c.Age,
                Gender = c.Gender.ToString(),

                Progress = c.TrainingPlans
                    .SelectMany(tp => tp.Activities)
                    .Where(tpa => !tpa.Activity.IsDeleted)
                    .Count() == 0
                    ? 0
                    : (int)Math.Floor(
                        c.TrainingPlans
                            .SelectMany(tp => tp.Activities)
                            .Count(tpa =>
                                !tpa.Activity.IsDeleted &&
                                tpa.IsCompleted) * 100.0
                        /
                        c.TrainingPlans
                            .SelectMany(tp => tp.Activities)
                            .Count(tpa => !tpa.Activity.IsDeleted)
                        + 0.5)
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

    public async Task<bool> AssignOrChangeTeacherAsync(
     Guid specialistId,
     AssignTeacherRequest request,
     CancellationToken cancellationToken = default)
        {
        // التأكد من وجود المعلم
        var teacher = await _userManager.FindByIdAsync(
            request.TeacherId.ToString());

        if (teacher == null || !teacher.IsActive)
            return false;

        // التأكد أن المستخدم معلم
        if (!await _userManager.IsInRoleAsync(teacher, "معلم/ة"))
            return false;

        // التأكد من وجود أطفال
        if (request.ChildIds == null ||
            !request.ChildIds.Any())
            return false;

        var childIds = request.ChildIds.Distinct().ToList();

        // جلب الأطفال التابعين للأخصائي
        var children = await _context.Children
            .Where(c =>
                childIds.Contains(c.Id) &&
                c.SpecialistId == specialistId)
            .ToListAsync(cancellationToken);

        if (children.Count != childIds.Count)
            return false;

        // تعيين أو تغيير المعلم
        foreach (var child in children)
            {
            child.TeacherId = teacher.Id;
            }

        await _context.SaveChangesAsync(cancellationToken);

        return true;
        }

    }