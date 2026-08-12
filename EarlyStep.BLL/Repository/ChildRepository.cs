using EarlyStep.BLL.Interfaces;
using EarlyStep.BLL.Utility;
using EarlyStep.Contracts.DTOS.Requests.ChildRequests;
using EarlyStep.Contracts.DTOS.Responses.ChildResponses;
using EarlyStep.DAL.Data;
using EarlyStep.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace EarlyStep.BLL.Repository;

public class ChildRepository : IChildRepository
    {
    private readonly ApplicationDbContext _context;

    public ChildRepository(ApplicationDbContext context)
        {
        _context = context;
        }

    public async Task<ChildResponse> CreateAsync(Guid parentId, CreateChildRequest request, CancellationToken cancellationToken = default)
        {
        var child = new Child
            {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            BirthDate = request.BirthDate,
            Gender = request.Gender!.Value,
            ParentId = parentId
            };

        _context.Children.Add(child);
        await _context.SaveChangesAsync(cancellationToken);

        return ToResponse(child);
        }

    public async Task<List<ChildResponse>> GetMyChildrenAsync(Guid parentId, CancellationToken cancellationToken = default)
        {
        var children = await _context.Children
            .AsNoTracking()
            .Where(c => c.ParentId == parentId)
            .OrderBy(c => c.FullName)
            .ToListAsync(cancellationToken);

        return children.Select(ToResponse).ToList();
        }

    public async Task<ChildResponse?> UpdateAsync(Guid childId, Guid parentId, UpdateChildRequest request, CancellationToken cancellationToken = default)
        {
        var child = await _context.Children
            .FirstOrDefaultAsync(c => c.Id == childId, cancellationToken);

        if (child is null || child.ParentId != parentId)
            return null;

        if (!string.IsNullOrWhiteSpace(request.FullName))
            child.FullName = request.FullName;

        if (request.BirthDate.HasValue)
            child.BirthDate = request.BirthDate.Value;

        if (request.Gender.HasValue)
            child.Gender = request.Gender.Value;

        await _context.SaveChangesAsync(cancellationToken);

        return ToResponse(child);
        }

    public async Task<bool> DeleteAsync(Guid childId, Guid parentId, CancellationToken cancellationToken = default)
        {
        var child = await _context.Children
            .FirstOrDefaultAsync(c => c.Id == childId, cancellationToken);

        if (child is null || child.ParentId != parentId)
            return false;

        _context.Children.Remove(child);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
        }

    public async Task<ChildOverviewResponse?> GetOverviewAsync(Guid childId, Guid requesterId, CancellationToken cancellationToken = default)
        {
        var child = await _context.Children
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == childId, cancellationToken);


        var hasInitialAssessment = await _context.InitialAssessments
            .AnyAsync(ia => ia.ChildId == childId, cancellationToken);

        var reportsCount = await _context.Reports
            .CountAsync(r => r.ChildId == childId, cancellationToken);

        var initialAssessmentActivityIds = await _context.InitialAssessmentActivities
            .Where(iaa => iaa.InitialAssessment!.ChildId == childId)
            .Select(iaa => iaa.ActivityId)
            .ToListAsync(cancellationToken);

        var trainingPlanActivityIds = await _context.ActivityAttempts
            .Where(a => a.TrainingPlanActivity.TrainingPlan.ChildId == childId)
            .Select(a => a.TrainingPlanActivity.ActivityId)
            .ToListAsync(cancellationToken);

        var attemptedActivityIds = initialAssessmentActivityIds
            .Union(trainingPlanActivityIds)
            .Distinct()
            .ToList();

        var attemptedActivities = await _context.Activities
            .Where(a => attemptedActivityIds.Contains(a.Id))
            .Select(a => new { a.Type, a.CategoryId })
            .ToListAsync(cancellationToken);

        return new ChildOverviewResponse
            {
            Id = child.Id,
            FullName = child.FullName,
            Age = AgeCalculator.CalculateAge(child.BirthDate),
            Gender = child.Gender,
            HasInitialAssessment = hasInitialAssessment,
            ReportsCount = reportsCount,
            TestsCompletedCount = attemptedActivities.Count(a => a.Type == ActivityType.اختبارات),
            GamesCompletedCount = attemptedActivities.Count(a => a.Type == ActivityType.ألعاب),
            };
        }

    private static ChildResponse ToResponse(Child child) => new()
        {
        Id = child.Id,
        FullName = child.FullName,
        Age = AgeCalculator.CalculateAge(child.BirthDate),
        Gender = child.Gender,
        };
    }
