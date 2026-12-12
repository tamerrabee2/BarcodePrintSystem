-- Barcode Print System - SQL Server schema (schema: bp). Idempotent.
IF DB_ID(N'BarcodePrintDb') IS NULL CREATE DATABASE BarcodePrintDb;
GO
USE BarcodePrintDb;
GO
IF SCHEMA_ID(N'bp') IS NULL EXEC(N'CREATE SCHEMA bp');
GO

IF OBJECT_ID(N'bp.Category') IS NULL
CREATE TABLE bp.Category (
    Id   INT IDENTITY(1,1) CONSTRAINT PK_Category PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);

IF OBJECT_ID(N'bp.Unit') IS NULL
CREATE TABLE bp.Unit (
    Id   INT IDENTITY(1,1) CONSTRAINT PK_Unit PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);

IF OBJECT_ID(N'bp.Product') IS NULL
CREATE TABLE bp.Product (
    Id         INT IDENTITY(1,1) CONSTRAINT PK_Product PRIMARY KEY,
    Code       NVARCHAR(50)  NOT NULL,
    Name       NVARCHAR(200) NOT NULL,
    Barcode    NVARCHAR(64)  NULL,
    CategoryId INT NULL CONSTRAINT FK_Product_Category REFERENCES bp.Category(Id) ON DELETE SET NULL,
    UnitId     INT NULL CONSTRAINT FK_Product_Unit REFERENCES bp.Unit(Id) ON DELETE SET NULL,
    SalePrice  DECIMAL(18,2) NOT NULL CONSTRAINT DF_Product_Price DEFAULT 0,
    IsActive   BIT NOT NULL CONSTRAINT DF_Product_Active DEFAULT 1,
    CreatedAt  DATETIME2 NOT NULL CONSTRAINT DF_Product_Created DEFAULT SYSUTCDATETIME(),
    UpdatedAt  DATETIME2 NULL,
    RowVersion ROWVERSION NOT NULL,
    CONSTRAINT CK_Product_Price CHECK (SalePrice >= 0)
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Product_Code')
    CREATE UNIQUE INDEX UX_Product_Code ON bp.Product(Code);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Product_Barcode')
    CREATE UNIQUE INDEX UX_Product_Barcode ON bp.Product(Barcode) WHERE Barcode IS NOT NULL;
GO

IF OBJECT_ID(N'bp.PrinterProfile') IS NULL
CREATE TABLE bp.PrinterProfile (
    Id                 INT IDENTITY(1,1) CONSTRAINT PK_PrinterProfile PRIMARY KEY,
    Name               NVARCHAR(100) NOT NULL,
    WindowsPrinterName NVARCHAR(200) NULL,
    Dpi                INT NOT NULL CONSTRAINT DF_Printer_Dpi DEFAULT 203,
    Engine             TINYINT NOT NULL CONSTRAINT DF_Printer_Engine DEFAULT 0, -- 0 GdiDriverStock, 1 GdiCustomSize, 2 TsplDirect
    IsDefault          BIT NOT NULL CONSTRAINT DF_Printer_Default DEFAULT 0,
    IsActive           BIT NOT NULL CONSTRAINT DF_Printer_Active DEFAULT 1
);

IF OBJECT_ID(N'bp.LabelTemplate') IS NULL
CREATE TABLE bp.LabelTemplate (
    Id                  INT IDENTITY(1,1) CONSTRAINT PK_LabelTemplate PRIMARY KEY,
    Name                NVARCHAR(100) NOT NULL,
    WidthMm             DECIMAL(6,2) NOT NULL DEFAULT 50,
    HeightMm            DECIMAL(6,2) NOT NULL DEFAULT 30,
    GapMm               DECIMAL(6,2) NOT NULL DEFAULT 2,
    IsLandscape         BIT NOT NULL DEFAULT 0,
    Symbology           TINYINT NOT NULL DEFAULT 0, -- 0 Auto, 1 Code128, 2 EAN13, 3 Code39, 4 QRCode
    IsA4Sheet           BIT NOT NULL DEFAULT 0,
    A4Columns           INT NOT NULL DEFAULT 3,
    A4Rows              INT NOT NULL DEFAULT 8,
    A4TopMarginMm       DECIMAL(6,2) NOT NULL DEFAULT 0,
    A4LeftMarginMm      DECIMAL(6,2) NOT NULL DEFAULT 0,
    A4RowGapMm          DECIMAL(6,2) NOT NULL DEFAULT 0,
    A4ColGapMm          DECIMAL(6,2) NOT NULL DEFAULT 0,
    OffsetXMm           DECIMAL(6,2) NOT NULL DEFAULT 0,
    OffsetYMm           DECIMAL(6,2) NOT NULL DEFAULT 0,
    ShowStoreName       BIT NOT NULL DEFAULT 1,
    StoreName           NVARCHAR(100) NULL,
    ShowProductName     BIT NOT NULL DEFAULT 1,
    ProductNameFontSize DECIMAL(4,1) NOT NULL DEFAULT 8,
    ShowPrice           BIT NOT NULL DEFAULT 1,
    PriceFontSize       DECIMAL(4,1) NOT NULL DEFAULT 9,
    ShowBarcodeCode     BIT NOT NULL DEFAULT 1,
    ShowBorder          BIT NOT NULL DEFAULT 0,
    CurrencySymbol      NVARCHAR(10) NOT NULL DEFAULT N'EGP'
);

IF OBJECT_ID(N'bp.PrintJob') IS NULL
CREATE TABLE bp.PrintJob (
    Id               BIGINT IDENTITY(1,1) CONSTRAINT PK_PrintJob PRIMARY KEY,
    PrinterProfileId INT NOT NULL CONSTRAINT FK_PrintJob_Printer  REFERENCES bp.PrinterProfile(Id),
    LabelTemplateId  INT NOT NULL CONSTRAINT FK_PrintJob_Template REFERENCES bp.LabelTemplate(Id),
    Status           TINYINT NOT NULL DEFAULT 0, -- 0 Pending, 1 Printing, 2 Printed, 3 Failed, 4 Cancelled
    Source           TINYINT NOT NULL DEFAULT 0, -- 0 Desktop, 1 Web, 2 Mobile
    RequestedBy      NVARCHAR(100) NOT NULL,
    CreatedAt        DATETIME2 NOT NULL CONSTRAINT DF_PrintJob_Created DEFAULT SYSUTCDATETIME(),
    CompletedAt      DATETIME2 NULL,
    ErrorMessage     NVARCHAR(1000) NULL
);

IF OBJECT_ID(N'bp.PrintJobItem') IS NULL
CREATE TABLE bp.PrintJobItem (
    Id         BIGINT IDENTITY(1,1) CONSTRAINT PK_PrintJobItem PRIMARY KEY,
    PrintJobId BIGINT NOT NULL CONSTRAINT FK_PrintJobItem_Job REFERENCES bp.PrintJob(Id) ON DELETE CASCADE,
    ProductId  INT NOT NULL CONSTRAINT FK_PrintJobItem_Product REFERENCES bp.Product(Id),
    Copies     INT NOT NULL DEFAULT 1 CONSTRAINT CK_PrintJobItem_Copies CHECK (Copies BETWEEN 1 AND 1000)
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PrintJob_Printer_Status')
    CREATE INDEX IX_PrintJob_Printer_Status ON bp.PrintJob(PrinterProfileId, Status);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PrintJobItem_Job')
    CREATE INDEX IX_PrintJobItem_Job ON bp.PrintJobItem(PrintJobId);
GO

-- Seed defaults
IF NOT EXISTS (SELECT 1 FROM bp.LabelTemplate)
    INSERT INTO bp.LabelTemplate (Name, WidthMm, HeightMm, GapMm) VALUES (N'50x30 thermal', 50, 30, 2);
IF NOT EXISTS (SELECT 1 FROM bp.PrinterProfile)
    INSERT INTO bp.PrinterProfile (Name, Dpi, Engine, IsDefault) VALUES (N'Default thermal printer', 203, 2, 1);
GO
