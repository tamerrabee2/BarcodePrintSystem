namespace Barcode.Domain;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class Unit
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class Product
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    public int? UnitId { get; set; }
    public Unit? Unit { get; set; }
    public decimal SalePrice { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}

public class PrinterProfile
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? WindowsPrinterName { get; set; }
    public int Dpi { get; set; } = 203;
    public PrintEngine Engine { get; set; } = PrintEngine.GdiDriverStock;
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
}

public class LabelTemplate
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal WidthMm { get; set; } = 50;
    public decimal HeightMm { get; set; } = 30;
    public decimal GapMm { get; set; } = 2;
    public bool IsLandscape { get; set; }
    public BarcodeSymbology Symbology { get; set; } = BarcodeSymbology.Auto;
    public bool IsA4Sheet { get; set; }
    public int A4Columns { get; set; } = 3;
    public int A4Rows { get; set; } = 8;
    public decimal A4TopMarginMm { get; set; }
    public decimal A4LeftMarginMm { get; set; }
    public decimal A4RowGapMm { get; set; }
    public decimal A4ColGapMm { get; set; }
    public decimal OffsetXMm { get; set; }
    public decimal OffsetYMm { get; set; }
    public bool ShowStoreName { get; set; } = true;
    public string? StoreName { get; set; }
    public bool ShowProductName { get; set; } = true;
    public decimal ProductNameFontSize { get; set; } = 8;
    public bool ShowPrice { get; set; } = true;
    public decimal PriceFontSize { get; set; } = 9;
    public bool ShowBarcodeCode { get; set; } = true;
    public bool ShowBorder { get; set; }
    public string CurrencySymbol { get; set; } = "EGP";
}

public class PrintJob
{
    public long Id { get; set; }
    public int PrinterProfileId { get; set; }
    public PrinterProfile? PrinterProfile { get; set; }
    public int LabelTemplateId { get; set; }
    public LabelTemplate? LabelTemplate { get; set; }
    public PrintJobStatus Status { get; set; } = PrintJobStatus.Pending;
    public RequestSource Source { get; set; }
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public string? ErrorMessage { get; set; }
    public List<PrintJobItem> Items { get; set; } = new();
}

public class PrintJobItem
{
    public long Id { get; set; }
    public long PrintJobId { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int Copies { get; set; } = 1;
}
