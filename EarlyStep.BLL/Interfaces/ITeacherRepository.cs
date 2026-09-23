using EarlyStep.Contracts.DTOS.Requests.TeacherRequests;
using EarlyStep.Contracts.DTOS.Responses.TeacherResponses;

namespace EarlyStep.BLL.Interfaces;

public interface ITeacherRepository
{

    Task<TeacherDashboardResponse>
        GetDashboardAsync(
            Guid teacherId,
            CancellationToken cancellationToken = default);



    Task<List<TeacherChildResponse>>
        GetChildrenAsync(
            Guid teacherId,
            CancellationToken cancellationToken = default);


    Task<TeacherNoteResponse?>
        GetNoteByIdAsync(
            Guid teacherId,
            Guid noteId,
            CancellationToken cancellationToken = default);


    Task<TeacherNoteResponse>
        CreateNoteAsync(
            Guid teacherId,
            Guid childId,
            CreateTeacherNoteRequest request,
            CancellationToken cancellationToken = default);

    Task<bool>
        UpdateNoteAsync(
            Guid teacherId,
            Guid noteId,
            UpdateTeacherNoteRequest request,
            CancellationToken cancellationToken = default);

    Task<bool>
        DeleteNoteAsync(
            Guid teacherId,
            Guid noteId,
            CancellationToken cancellationToken = default);
}