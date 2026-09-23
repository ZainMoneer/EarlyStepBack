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

        var totalNotes = await _context.TeacherNotes
            .CountAsync(
                n => n.TeacherId == teacherId,
                cancellationToken);

        return new TeacherDashboardResponse
        {
            TotalChildren = totalChildren,
            TotalNotes = totalNotes
        };
    }



    public async Task<List<TeacherChildResponse>>
        GetChildrenAsync(
            Guid teacherId,
            CancellationToken cancellationToken = default)
    {
        var children = await _context.Children
            .Where(c => c.TeacherId == teacherId)
            .Select(c => new TeacherChildResponse
            {
                Id = c.Id,
                FullName = c.FullName,
                Age = c.Age,
                Gender = c.Gender.ToString()
            })
            .ToListAsync(cancellationToken);

        return children;
    }



    public async Task<TeacherNoteResponse?>
        GetNoteByIdAsync(
            Guid teacherId,
            Guid noteId,
            CancellationToken cancellationToken = default)
    {
        var note = await _context.TeacherNotes
            .Include(n => n.Child)
            .Include(n => n.Teacher)
            .FirstOrDefaultAsync(
                n => n.Id == noteId &&
                     n.TeacherId == teacherId,
                cancellationToken);

        if (note == null)
            return null;

        return MapToResponse(note);
    }


    public async Task<TeacherNoteResponse>
        CreateNoteAsync(
            Guid teacherId,
            Guid childId,
            CreateTeacherNoteRequest request,
            CancellationToken cancellationToken = default)
    {
        var child = await _context.Children
            .Include(c => c.Teacher)
            .FirstOrDefaultAsync(
                c => c.Id == childId &&
                     c.TeacherId == teacherId,
                cancellationToken);

        if (child == null)
            throw new KeyNotFoundException(
                "الطفل غير موجود أو غير تابع لهذا المعلم.");

        var note = new TeacherNote
        {
            Id = Guid.NewGuid(),

            ChildId = childId,

            TeacherId = teacherId,

            Content = request.Content,

            CreatedAt = DateTime.UtcNow
        };

        await _context.TeacherNotes.AddAsync(
            note,
            cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);

        return new TeacherNoteResponse
        {
            Id = note.Id,

            ChildId = child.Id,

            ChildName = child.FullName,

            TeacherId = teacherId,

            TeacherName = child.Teacher?.FullName,

            Content = note.Content,

            CreatedAt = note.CreatedAt
        };
    }

    public async Task<bool>
        UpdateNoteAsync(
            Guid teacherId,
            Guid noteId,
            UpdateTeacherNoteRequest request,
            CancellationToken cancellationToken = default)
    {
        var note = await _context.TeacherNotes
            .FirstOrDefaultAsync(
                n => n.Id == noteId &&
                     n.TeacherId == teacherId,
                cancellationToken);

        if (note == null)
            return false;

        note.Content = request.Content;

        await _context.SaveChangesAsync(
            cancellationToken);

        return true;
    }


    public async Task<bool>
        DeleteNoteAsync(
            Guid teacherId,
            Guid noteId,
            CancellationToken cancellationToken = default)
    {
        var note = await _context.TeacherNotes
            .FirstOrDefaultAsync(
                n => n.Id == noteId &&
                     n.TeacherId == teacherId,
                cancellationToken);

        if (note == null)
            return false;

        _context.TeacherNotes.Remove(note);

        await _context.SaveChangesAsync(
            cancellationToken);

        return true;
    }


    private static TeacherNoteResponse MapToResponse(
        TeacherNote note)
    {
        return new TeacherNoteResponse
        {
            Id = note.Id,

            ChildId = note.ChildId,

            ChildName = note.Child?.FullName,

            TeacherId = note.TeacherId,

            TeacherName = note.Teacher?.FullName,

            Content = note.Content,

            CreatedAt = note.CreatedAt
        };
    }
}