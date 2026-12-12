using Barcode.Domain;
using Microsoft.EntityFrameworkCore;

namespace Barcode.Application;

public interface IPrintJobService
{
    Task<IReadOnlyList<PrinterDto>> ListPrintersAsync(CancellationToken ct);
    Task<IReadOnlyList<LabelTemplateDto>> ListTemplatesAsync(CancellationToken ct);
    Task<PrintJobDto> CreateAsync(PrintJobCreateRequest request, string requestedBy, CancellationToken ct);
    Task<IReadOnlyList<PrintJobDto>> GetPendingAsync(int printerProfileId, CancellationToken ct);
    Task UpdateStatusAsync(long jobId, PrintJobStatusUpdate update, CancellationToken ct);
}

public class PrintJobService(IAppDbContext db) : IPrintJobService
{
    public async Task<IReadOnlyList<PrinterDto>> ListPrintersAsync(CancellationToken ct) =>
        await db.PrinterProfiles.AsNoTracking().Where(p => p.IsActive).OrderBy(p => p.Name)
            .Select(p => new PrinterDto(p.Id, p.Name, p.WindowsPrinterName, p.Dpi, p.Engine, p.IsDefault))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<LabelTemplateDto>> ListTemplatesAsync(CancellationToken ct) =>
        await db.LabelTemplates.AsNoTracking().OrderBy(t => t.Name)
            .Select(t => new LabelTemplateDto(t.Id, t.Name, t.WidthMm, t.HeightMm, t.GapMm, t.Symbology, t.IsA4Sheet))
            .ToListAsync(ct);

    public async Task<PrintJobDto> CreateAsync(PrintJobCreateRequest r, string requestedBy, CancellationToken ct)
    {
        if (r.Items is null || r.Items.Count == 0 || r.Items.Count > 500)
            throw new AppException(AppErrorKind.Validation, "A job needs between 1 and 500 items.");
        if (r.Items.Any(i => i.Copies < 1 || i.Copies > 1000))
            throw new AppException(AppErrorKind.Validation, "Copies must be between 1 and 1000.");

        if (!await db.PrinterProfiles.AnyAsync(p => p.Id == r.PrinterProfileId && p.IsActive, ct))
            throw new AppException(AppErrorKind.NotFound, "Printer not found.");
        if (!await db.LabelTemplates.AnyAsync(t => t.Id == r.LabelTemplateId, ct))
            throw new AppException(AppErrorKind.NotFound, "Label template not found.");

        var ids = r.Items.Select(i => i.ProductId).Distinct().ToList();
        var found = await db.Products.CountAsync(p => ids.Contains(p.Id) && p.IsActive, ct);
        if (found != ids.Count)
            throw new AppException(AppErrorKind.NotFound, "One or more products were not found or are inactive.");

        var job = new PrintJob
        {
            PrinterProfileId = r.PrinterProfileId,
            LabelTemplateId = r.LabelTemplateId,
            Source = r.Source,
            RequestedBy = string.IsNullOrWhiteSpace(requestedBy) ? "unknown" : requestedBy,
            Items = r.Items.Select(i => new PrintJobItem { ProductId = i.ProductId, Copies = i.Copies }).ToList()
        };
        db.PrintJobs.Add(job);
        await db.SaveChangesAsync(ct);
        return await LoadAsync(job.Id, ct);
    }

    public async Task<IReadOnlyList<PrintJobDto>> GetPendingAsync(int printerProfileId, CancellationToken ct)
    {
        var ids = await db.PrintJobs.AsNoTracking()
            .Where(j => j.PrinterProfileId == printerProfileId && j.Status == PrintJobStatus.Pending)
            .OrderBy(j => j.CreatedAt).Select(j => j.Id).Take(50).ToListAsync(ct);
        var result = new List<PrintJobDto>();
        foreach (var id in ids) result.Add(await LoadAsync(id, ct));
        return result;
    }

    public async Task UpdateStatusAsync(long jobId, PrintJobStatusUpdate u, CancellationToken ct)
    {
        var job = await db.PrintJobs.FirstOrDefaultAsync(j => j.Id == jobId, ct)
            ?? throw new AppException(AppErrorKind.NotFound, "Print job not found.");
        if (job.Status is PrintJobStatus.Printed or PrintJobStatus.Cancelled)
            throw new AppException(AppErrorKind.Conflict, "Job is already finished.");

        job.Status = u.Status;
        job.ErrorMessage = u.Status == PrintJobStatus.Failed ? u.ErrorMessage : null;
        if (u.Status is PrintJobStatus.Printed or PrintJobStatus.Failed or PrintJobStatus.Cancelled)
            job.CompletedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    private async Task<PrintJobDto> LoadAsync(long id, CancellationToken ct)
    {
        var job = await db.PrintJobs.AsNoTracking()
            .Include(j => j.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(j => j.Id == id, ct)
            ?? throw new AppException(AppErrorKind.NotFound, "Print job not found.");
        var items = job.Items.Select(i => new PrintJobItemDto(
            i.ProductId, i.Product!.Name, BarcodeRules.TextFor(i.Product), i.Product.SalePrice, i.Copies)).ToList();
        return new PrintJobDto(job.Id, job.PrinterProfileId, job.LabelTemplateId, job.Status, job.RequestedBy, job.CreatedAt, items);
    }
}
