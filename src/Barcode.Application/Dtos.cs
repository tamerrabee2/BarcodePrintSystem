using Barcode.Domain;

namespace Barcode.Application;

public record ProductDto(int Id, string Code, string Name, string? Barcode, string? CategoryName, string? UnitName, decimal SalePrice, bool IsActive);
public record ProductCreateRequest(string Code, string Name, string? Barcode, int? CategoryId, int? UnitId, decimal SalePrice);
public record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);

public record PrinterDto(int Id, string Name, string? WindowsPrinterName, int Dpi, PrintEngine Engine, bool IsDefault);
public record LabelTemplateDto(int Id, string Name, decimal WidthMm, decimal HeightMm, decimal GapMm, BarcodeSymbology Symbology, bool IsA4Sheet);

public record PrintJobItemRequest(int ProductId, int Copies);
public record PrintJobCreateRequest(int PrinterProfileId, int LabelTemplateId, RequestSource Source, List<PrintJobItemRequest> Items);
public record PrintJobItemDto(int ProductId, string ProductName, string BarcodeText, decimal Price, int Copies);
public record PrintJobDto(long Id, int PrinterProfileId, int LabelTemplateId, PrintJobStatus Status, string RequestedBy, DateTime CreatedAt, IReadOnlyList<PrintJobItemDto> Items);
public record PrintJobStatusUpdate(PrintJobStatus Status, string? ErrorMessage);
