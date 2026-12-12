using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.TeacherRequests;
using EarlyStep.Contracts.DTOS.Responses.TeacherResponses;
using EarlyStep.DAL.Data;
using EarlyStep.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace EarlyStep.BLL.Repository;

public class TeacherRepository : ITeacherRepository
    {
    private readonly ApplicationDbContext _context;

    public TeacherRepository(ApplicationDbContext context)
        {
        _context = context;
        }

    public async Task<TeacherDashboardResponse>
        GetDashboardAsync(
            Guid teacherId,
            CancellationToken cancellationToken = default)
        {
        var totalChildren = await _context.Children
            .CountAsync(
                c => c.TeacherId == teacherId,
                cancellationToken);

        var totalFeedbacks = await _context.TrainingPlanFeedback
            .CountAsync(
                f => f.TeacherId == teacherId,
                cancellationToken);

        // Per child: plan activities (cancelled plans left out) and completed ones. One query;
        // the counts are worked out below.
        var children = await _context.Children
            .AsNoTracking()
            .Where(c => c.TeacherId == teacherId)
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

        var allActivities = children.Sum(c => c.Total);
        var completedActivities = children.Sum(c => c.Completed);

        return new TeacherDashboardResponse
            {
            TotalChildren = totalChildren,
            TotalNotes = totalFeedbacks,
            ChildrenActivePlan = children.Count(c => c.Total > 0 && c.Completed < c.Total),
            ChildrenCompletedPlan = children.Count(c => c.Total > 0 && c.Completed == c.Total),
            AveragePlanProgress = allActivities == 0
                ? 0
                : (int)Math.Round(completedActivities * 100.0 / allActivities)
            };
        }

    public async Task<List<TeacherChildResponse>>
        GetChildrenAsync(
            Guid teacherId,
            CancellationToken cancellationToken = default)
        {
        return await _context.Children
            .Where(c => c.TeacherId == teacherId)
            .Select(c => new TeacherChildResponse
                {
                Id = c.Id,
                FullName = c.FullName,
                Age = c.Age,
                Gender = c.Gender.ToString(),
                ParentName = c.Parent.FullName,
                SpecialistName = c.Specialist != null ? c.Specialist.FullName : null
                })
            .ToListAsync(cancellationToken);
        }

    public async Task<List<TrainingPlanFeedbackResponse>> GetChildFeedbacksAsync(
        Guid currentUserId,
        Guid childId,
        bool isSpecialist,
        CancellationToken cancellationToken = default)
        {
        // 1. Check whether the current user has access to this child
        var hasAccess = await _context.Children
            .AsNoTracking()
            .AnyAsync(c =>
                c.Id == childId &&
                (
                    (isSpecialist && c.SpecialistId == currentUserId) ||
                    (!isSpecialist && c.TeacherId == currentUserId)
                ),
                cancellationToken);

        if (!hasAccess)
            {
            throw new KeyNotFoundException(
                "الطفل غير موجود أو ليس لديك صلاحية لعرض ملاحظاته.");
            }

        // 2. Find the child's training plan
        var trainingPlan = await _context.TrainingPlans
            .AsNoTracking()
            .FirstOrDefaultAsync(
                p => p.ChildId == childId,
                cancellationToken);

        if (trainingPlan is null)
            {
            return new List<TrainingPlanFeedbackResponse>();
            }

        // 3. Get feedbacks belonging to this training plan
        var feedbacks = await _context.TrainingPlanFeedback
            .AsNoTracking()
            .Include(f => f.Child)
            .Include(f => f.Teacher)
            .Where(f =>
                f.ChildId == childId &&
                f.TrainingPlanId == trainingPlan.Id)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync(cancellationToken);

        return feedbacks
            .Select(MapToResponse)
            .ToList();
        }

    public async Task<TrainingPlanFeedbackResponse?> GetFeedbackByIdAsync(
    Guid currentUserId,
    Guid feedbackId,
    bool isSpecialist,
    CancellationToken cancellationToken = default)
        {
        var query = _context.TrainingPlanFeedback
            .AsNoTracking()
            .Include(f => f.Child)
            .Include(f => f.Teacher)
            .Where(f => f.Id == feedbackId);

        if (isSpecialist)
            {
            // Specialist can access feedback for assigned children
            query = query.Where(f =>
                f.Child.SpecialistId == currentUserId);
            }
        else
            {
            // Teacher can access only their own feedback
            query = query.Where(f =>
                f.TeacherId == currentUserId);
            }

        var feedback = await query
            .FirstOrDefaultAsync(cancellationToken);

        if (feedback is null)
            return null;

        return MapToResponse(feedback);
        }


    public async Task<TrainingPlanFeedbackResponse> CreateFeedbackAsync(
        Guid teacherId,
        Guid childId,
        CreateTrainingPlanFeedbackRequest request,
        CancellationToken cancellationToken = default)
        {
        // 1. Verify child belongs to teacher
        var child = await _context.Children
            .Include(c => c.Teacher)
            .FirstOrDefaultAsync(
                c => c.Id == childId &&
                     c.TeacherId == teacherId,
                cancellationToken);

        if (child is null)
            {
            throw new KeyNotFoundException(
                "الطفل غير موجود أو غير تابع لهذا المعلم.");
            }

        // 2. Get child's training plan assigned to this teacher
        var trainingPlan = await _context.TrainingPlans
            .FirstOrDefaultAsync(
                p => p.ChildId == childId &&
                     p.TeacherId == teacherId,
                cancellationToken);

        if (trainingPlan is null)
            {
            throw new KeyNotFoundException(
                "لا توجد خطة تدريبية لهذا الطفل مرتبطة بهذا المعلم.");
            }

        // 3. Validate feedback content
        if (string.IsNullOrWhiteSpace(request.Content))
            {
            throw new ArgumentException(
                "محتوى الملاحظة مطلوب.");
            }

        // 4. Create feedback
        var feedback = new TrainingPlanFeedback
            {
            Id = Guid.NewGuid(),

            TrainingPlanId = trainingPlan.Id,
            ChildId = childId,
            TeacherId = teacherId,

            Content = request.Content.Trim(),
            CreatedAt = DateTime.UtcNow
            };

        // 5. Save
        _context.TrainingPlanFeedback.Add(feedback);

        await _context.SaveChangesAsync(cancellationToken);

        // 6. Return response
        return new TrainingPlanFeedbackResponse
            {
            Id = feedback.Id,

            ChildId = child.Id,
            ChildName = child.FullName,

            TeacherId = teacherId,
            TeacherName = child.Teacher?.FullName,

            Content = feedback.Content,
            CreatedAt = feedback.CreatedAt
            };
        }



    public async Task<bool>
        UpdateFeedbackAsync(
            Guid teacherId,
            Guid feedbackId,
            UpdateTrainingPlanFeedbackRequest request,
            CancellationToken cancellationToken = default)
        {
        var feedback = await _context.TrainingPlanFeedback
            .FirstOrDefaultAsync(
                f =>
                    f.Id == feedbackId &&
                    f.TeacherId == teacherId,
                cancellationToken);

        if (feedback is null)
            return false;

        feedback.Content = request.Content;

        await _context.SaveChangesAsync(
            cancellationToken);

        return true;
        }

    public async Task<bool>
        DeleteFeedbackAsync(
            Guid teacherId,
            Guid feedbackId,
            CancellationToken cancellationToken = default)
        {
        var feedback = await _context.TrainingPlanFeedback
            .FirstOrDefaultAsync(
                f =>
                    f.Id == feedbackId &&
                    f.TeacherId == teacherId,
                cancellationToken);

        if (feedback is null)
            return false;

        _context.TrainingPlanFeedback.Remove(feedback);

        await _context.SaveChangesAsync(
            cancellationToken);

        return true;
        }

    private static TrainingPlanFeedbackResponse MapToResponse(
        TrainingPlanFeedback feedback)
        {
        return new TrainingPlanFeedbackResponse
            {
            Id = feedback.Id,

            ChildId = feedback.ChildId,
            ChildName = feedback.Child?.FullName,

            TeacherId = feedback.TeacherId,
            TeacherName = feedback.Teacher?.FullName,

            Content = feedback.Content,
            CreatedAt = feedback.CreatedAt
            };
        }
    }