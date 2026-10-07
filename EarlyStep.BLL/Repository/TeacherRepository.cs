using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.TeacherRequests;
using EarlyStep.Contracts.DTOS.Responses.TeacherResponses;
using EarlyStep.DAL.Data;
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

        return new TeacherDashboardResponse
            {
            TotalChildren = totalChildren,
            TotalNotes = totalFeedbacks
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
                Gender = c.Gender.ToString()
                })
            .ToListAsync(cancellationToken);
        }
    public async Task<List<TrainingPlanFeedbackResponse>>
    GetFeedbacksAsync(
        Guid teacherId,
        CancellationToken cancellationToken = default)
        {
        var feedbacks = await _context.TrainingPlanFeedback
            .Include(f => f.Child)
            .Include(f => f.Teacher)
            .Where(f => f.TeacherId == teacherId)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync(cancellationToken);

        return feedbacks
            .Select(MapToResponse)
            .ToList();
        }
    public async Task<TrainingPlanFeedbackResponse?>
        GetFeedbackByIdAsync(
            Guid teacherId,
            Guid feedbackId,
            CancellationToken cancellationToken = default)
        {
        var feedback = await _context.TrainingPlanFeedback
            .Include(f => f.Child)
            .Include(f => f.Teacher)
            .FirstOrDefaultAsync(
                f =>
                    f.Id == feedbackId &&
                    f.TeacherId == teacherId,
                cancellationToken);

        if (feedback is null)
            return null;

        return MapToResponse(feedback);
        }

    public async Task<TrainingPlanFeedbackResponse>
        CreateFeedbackAsync(
            Guid teacherId,
            Guid childId,
            CreateTrainingPlanFeedbackRequest request,
            CancellationToken cancellationToken = default)
        {
        var child = await _context.Children
            .Include(c => c.Teacher)
            .FirstOrDefaultAsync(
                c =>
                    c.Id == childId &&
                    c.TeacherId == teacherId,
                cancellationToken);

        if (child is null)
            throw new KeyNotFoundException(
                "الطفل غير موجود أو غير تابع لهذا المعلم.");

        var feedback = new TrainingPlanFeedback
            {
            Id = Guid.NewGuid(),

            ChildId = childId,
            TeacherId = teacherId,

            Content = request.Content,

            CreatedAt = DateTime.UtcNow
            };

        await _context.TrainingPlanFeedback.AddAsync(
            feedback,
            cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);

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