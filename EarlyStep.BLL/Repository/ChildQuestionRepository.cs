using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.ChildQuestionRequests;
using EarlyStep.Contracts.DTOS.Responses.ChildQuestionResponses;
using EarlyStep.DAL.Data;
using EarlyStep.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace EarlyStep.BLL.Repository;

/*
 * أسئلة نعم/لا بين أخصائي الطفل ومعلمه.
 * الصلاحية دائماً من الطفل نفسه: Child.SpecialistId للأخصائي و Child.TeacherId للمعلم.
 */
public class ChildQuestionRepository : IChildQuestionRepository
    {
    public const int MaxTextLength = 300;
    public const int MaxNoteLength = 500;

    private readonly ApplicationDbContext _context;

    public ChildQuestionRepository(ApplicationDbContext context)
        {
        _context = context;
        }

    public async Task<List<ChildQuestionResponse>> GetForChildAsync(
        Guid currentUserId, Guid childId, bool isSpecialist, CancellationToken cancellationToken = default)
        {
        var hasAccess = await _context.Children
            .AsNoTracking()
            .AnyAsync(c =>
                c.Id == childId &&
                ((isSpecialist && c.SpecialistId == currentUserId) ||
                 (!isSpecialist && c.TeacherId == currentUserId)),
                cancellationToken);

        if (!hasAccess)
            throw new KeyNotFoundException("الطفل غير موجود أو ليس لديك صلاحية لعرض أسئلته.");

        var questions = await _context.ChildTeacherQuestions
            .AsNoTracking()
            .Include(q => q.Specialist)
            .Include(q => q.AnsweredBy)
            .Where(q => q.ChildId == childId)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync(cancellationToken);

        return questions.Select(Map).ToList();
        }

    public async Task<ChildQuestionResponse> CreateAsync(
        Guid specialistId, Guid childId, CreateChildQuestionRequest request, CancellationToken cancellationToken = default)
        {
        var text = ValidText(request.Text);

        var child = await _context.Children
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == childId && c.SpecialistId == specialistId, cancellationToken)
            ?? throw new KeyNotFoundException("الطفل غير موجود أو ليس لديك صلاحية عليه.");

        if (child.TeacherId is null)
            throw new InvalidOperationException("لم يُعيَّن معلم لهذا الطفل بعد، عيّن معلماً أولاً.");

        var question = new ChildTeacherQuestion
            {
            Id = Guid.NewGuid(),
            ChildId = childId,
            SpecialistId = specialistId,
            Text = text,
            CreatedAt = DateTime.UtcNow
            };

        _context.ChildTeacherQuestions.Add(question);
        await _context.SaveChangesAsync(cancellationToken);

        return await LoadAsync(question.Id, cancellationToken);
        }

    public async Task<ChildQuestionResponse> UpdateAsync(
        Guid specialistId, Guid questionId, UpdateChildQuestionRequest request, CancellationToken cancellationToken = default)
        {
        var text = ValidText(request.Text);

        var question = await _context.ChildTeacherQuestions
            .FirstOrDefaultAsync(q => q.Id == questionId && q.SpecialistId == specialistId, cancellationToken)
            ?? throw new KeyNotFoundException("السؤال غير موجود أو ليس لديك صلاحية لتعديله.");

        if (question.Text != text)
            {
            // السؤال تغيّر: الإجابة القديمة لم تعد تخصه، فينتظر إجابة جديدة من المعلم.
            question.Text = text;
            question.Answer = null;
            question.TeacherNote = null;
            question.AnsweredById = null;
            question.AnsweredAt = null;
            await _context.SaveChangesAsync(cancellationToken);
            }

        return await LoadAsync(question.Id, cancellationToken);
        }

    public async Task<ChildQuestionResponse> AnswerAsync(
        Guid teacherId, Guid questionId, AnswerChildQuestionRequest request, CancellationToken cancellationToken = default)
        {
        var question = await _context.ChildTeacherQuestions
            .Include(q => q.Child)
            .FirstOrDefaultAsync(q => q.Id == questionId && q.Child.TeacherId == teacherId, cancellationToken)
            ?? throw new KeyNotFoundException("السؤال غير موجود أو ليس لديك صلاحية للإجابة عليه.");

        var note = request.Note?.Trim();
        if (note is { Length: > MaxNoteLength })
            throw new ArgumentException($"الملاحظة طويلة جداً (الحد {MaxNoteLength} حرفاً).");

        question.Answer = request.Answer;
        question.TeacherNote = string.IsNullOrEmpty(note) ? null : note;
        question.AnsweredById = teacherId;
        question.AnsweredAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return await LoadAsync(question.Id, cancellationToken);
        }

    public async Task DeleteAsync(
        Guid specialistId, Guid questionId, CancellationToken cancellationToken = default)
        {
        var question = await _context.ChildTeacherQuestions
            .FirstOrDefaultAsync(q => q.Id == questionId && q.SpecialistId == specialistId, cancellationToken)
            ?? throw new KeyNotFoundException("السؤال غير موجود أو ليس لديك صلاحية لحذفه.");

        _context.ChildTeacherQuestions.Remove(question);
        await _context.SaveChangesAsync(cancellationToken);
        }

    private static string ValidText(string? value)
        {
        var text = value?.Trim() ?? string.Empty;

        if (text.Length == 0)
            throw new ArgumentException("اكتب نص السؤال.");

        if (text.Length > MaxTextLength)
            throw new ArgumentException($"السؤال طويل جداً (الحد {MaxTextLength} حرفاً).");

        return text;
        }

    private async Task<ChildQuestionResponse> LoadAsync(Guid id, CancellationToken cancellationToken)
        {
        var question = await _context.ChildTeacherQuestions
            .AsNoTracking()
            .Include(q => q.Specialist)
            .Include(q => q.AnsweredBy)
            .FirstAsync(q => q.Id == id, cancellationToken);

        return Map(question);
        }

    private static ChildQuestionResponse Map(ChildTeacherQuestion q) => new()
        {
        Id = q.Id,
        ChildId = q.ChildId,
        SpecialistId = q.SpecialistId,
        SpecialistName = q.Specialist?.FullName ?? string.Empty,
        Text = q.Text,
        Answer = q.Answer,
        TeacherNote = q.TeacherNote,
        AnsweredByName = q.AnsweredBy?.FullName,
        AnsweredAt = q.AnsweredAt,
        CreatedAt = q.CreatedAt
        };
    }
