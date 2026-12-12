using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.ReportRequests;
using EarlyStep.Contracts.DTOS.Responses.ReportResponses;
using EarlyStep.DAL.Data;
using EarlyStep.DAL.Model;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace EarlyStep.BLL.Repository;

public class ReportRepository : IReportRepository
    {
    private readonly ApplicationDbContext _context;

    public ReportRepository(ApplicationDbContext context)
        {
        _context = context;
        }

    public async Task<ReportResponse?> 
        CreateReportAsync(
        CreateReportRequest request,
        Guid specialistId,
        CancellationToken cancellationToken = default)
        {
        // التأكد أن الطفل موجود
        var child = await _context.Children
            .FirstOrDefaultAsync(
                c => c.Id == request.ChildId,
                cancellationToken);

        if (child == null)
            return null;

        // التأكد أن الأخصائي موجود
        var specialist = await _context.Users
            .FirstOrDefaultAsync(
                u => u.Id == specialistId,
                cancellationToken);

        if (specialist == null)
            return null;

        // التأكد أن الأخصائي معين لهذا الطفل
        if (child.SpecialistId != specialistId)
            return null;
        var reportExists = await _context.Reports
    .AnyAsync(
        r => r.ChildId == request.ChildId,
        cancellationToken);

        if (reportExists)
            {
            throw new InvalidOperationException(
                "يوجد تقرير لهذا الطفل بالفعل.");
            }

        var report = new Report
            {
            Id = Guid.NewGuid(),

            ChildId = request.ChildId,

            SpecialistId = specialistId,

            Title = request.Title,

            Weaknesses = request.Weaknesses,

            Recommendations = request.Recommendations,

            CreatedAt = DateTime.UtcNow
            };

        _context.Reports.Add(report);

        await _context.SaveChangesAsync(cancellationToken);

        return new ReportResponse
            {
            Id = report.Id,

            ChildId = report.ChildId,

            ChildName = child.FullName,

            SpecialistId = report.SpecialistId,

            SpecialistName = specialist.FullName,

            Title = report.Title,

            Weaknesses = report.Weaknesses,

            Recommendations = report.Recommendations,

            CreatedAt = report.CreatedAt
            };
        }

    public async Task<ReportResponse?> GetReportByChildIdAsync(
        Guid childId,
        CancellationToken cancellationToken = default)
        {
        var report = await _context.Reports
            .Include(r => r.Child)
            .Include(r => r.Specialist)
            .FirstOrDefaultAsync(
                r => r.ChildId == childId,
                cancellationToken);

        if (report == null)
            return null;

        return new ReportResponse
            {
            Id = report.Id,

            ChildId = report.ChildId,

            ChildName = report.Child.FullName,

            SpecialistId = report.SpecialistId,

            SpecialistName = report.Specialist.FullName,

            Title = report.Title,

            Weaknesses = report.Weaknesses,

            Recommendations = report.Recommendations,

            CreatedAt = report.CreatedAt
            };
        }

    public async Task<List<ReportResponse>> GetAllReportsAsync(
        CancellationToken cancellationToken = default)
        {
        return await _context.Reports
            .AsNoTracking()
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReportResponse
                {
                Id = r.Id,
                ChildId = r.ChildId,
                ChildName = r.Child.FullName,
                SpecialistId = r.SpecialistId,
                SpecialistName = r.Specialist.FullName,
                Title = r.Title,
                Weaknesses = r.Weaknesses,
                Recommendations = r.Recommendations,
                CreatedAt = r.CreatedAt
                })
            .ToListAsync(cancellationToken);
        }

    public async Task<List<ReportResponse>> GetMyReportsAsync(
        Guid specialistId,
        CancellationToken cancellationToken = default)
        {
        return await _context.Reports
            .Include(r => r.Child)
            .Include(r => r.Specialist)
            .Where(r => r.SpecialistId == specialistId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReportResponse
                {
                Id = r.Id,

                ChildId = r.ChildId,

                ChildName = r.Child.FullName,

                SpecialistId = r.SpecialistId,

                SpecialistName = r.Specialist.FullName,

                Title = r.Title,

                Weaknesses = r.Weaknesses,

                Recommendations = r.Recommendations,

                CreatedAt = r.CreatedAt
                })
            .ToListAsync(cancellationToken);
        }

    public async Task<bool> UpdateReportAsync(
        Guid reportId,
        UpdateReportRequest request,
        Guid specialistId,
        CancellationToken cancellationToken = default)
        {
        var report = await _context.Reports
            .FirstOrDefaultAsync(
                r =>
                    r.Id == reportId &&
                    r.SpecialistId == specialistId,
                cancellationToken);

        if (report == null)
            return false;

        if (request.Title != null)
            report.Title = request.Title;

        if (request.Weaknesses != null)
            report.Weaknesses = request.Weaknesses;

        if (request.Recommendations != null)
            report.Recommendations = request.Recommendations;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
        }
    public async Task<bool> DeleteReportAsync(
        Guid reportId,
        Guid specialistId,
        CancellationToken cancellationToken = default)
        {
        var report = await _context.Reports
            .FirstOrDefaultAsync(
                r =>
                    r.Id == reportId &&
                    r.SpecialistId == specialistId,
                cancellationToken);

        if (report == null)
            return false;

        _context.Reports.Remove(report);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
        }

    public async Task<byte[]?> DownloadReportAsync(
    Guid reportId,
    CancellationToken cancellationToken = default)
        {
        var report = await _context.Reports
            .Include(r => r.Child)
            .Include(r => r.Specialist)
            .FirstOrDefaultAsync(
                r => r.Id == reportId,
                cancellationToken);

        if (report == null)
            return null;

        var pdf = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);

                page.Margin(40);

                page.PageColor(Colors.White);

                page.DefaultTextStyle(
                    x => x.FontSize(14));

                // Header
                page.Header()
                    .AlignCenter()
                    .Column(column =>
                    {
                        column.Item()
                            .Text("EarlyStep")
                            .Bold()
                            .FontSize(24);

                        column.Item()
                            .Text("تقرير الطفل")
                            .Bold()
                            .FontSize(20);
                    });

                // Content
                page.Content()
                    .PaddingVertical(30)
                    .Column(column =>
                    {
                        column.Spacing(15);

                        column.Item()
                            .Text($"اسم الطفل: {report.Child.FullName}")
                            .Bold();

                        column.Item()
                            .Text(
                                $"الأخصائي/ة: {report.Specialist.FullName}");

                        column.Item()
                            .Text(
                                $"تاريخ التقرير: {report.CreatedAt:yyyy/MM/dd}");

                        column.Item()
                            .PaddingTop(15)
                            .Text("عنوان التقرير")
                            .Bold()
                            .FontSize(16);

                        column.Item()
                            .Text(report.Title);

                        column.Item()
                            .PaddingTop(15)
                            .Text("نقاط الضعف")
                            .Bold()
                            .FontSize(16);

                        column.Item()
                            .Text(report.Weaknesses);

                        column.Item()
                            .PaddingTop(15)
                            .Text("التوصيات")
                            .Bold()
                            .FontSize(16);

                        column.Item()
                            .Text(report.Recommendations);
                    });

                // Footer
                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("EarlyStep - ");

                        text.Span("صفحة ");

                        text.CurrentPageNumber();
                    });
            });
        })
        .GeneratePdf();

        return pdf;
        }
    }