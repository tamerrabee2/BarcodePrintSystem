# Source analysis: tamerrabee2/Sales (branch master)

Source: WinForms ERP, .NET Framework 4.7.2, DevExpress v22, EF6 Database First, SQL Server. There is no HR module. The barcode functionality is spread across the ERP.

## Dependency matrix

| Component | Source files | Tables / objects | Dependencies | Status |
|---|---|---|---|---|
| Label rendering and printing (GDI, A4 sheets, TSPL direct, gap calibration) | Sales/Helpers/BarcodePrintHelper.cs | none | DevExpress BarCodeControl, System.Drawing, RawPrinterHelper, ReceiptPrinter80mm, Serilog | Rules ported (Application/BarcodeRules). Rendering moves to the Desktop print agent. |
| Printer settings | Sales/Helpers/AppSettings.cs | settings store | BarcodePrinterName, BarcodePrintEngine, BarcodePrinterDpi | Replaced by bp.PrinterProfile |
| Label layout settings | BarcodeLabelSettings model | n/a | n/a | Replaced by bp.LabelTemplate |
| Product master | Sales/EF/tblProduct.cs, Sales/DataAccess/ProductDAL.cs | tblProduct (barcode nullable), tblItem (category), tblUnit | Orders, inventory, price lists (not migrated) | Reduced to bp.Product, bp.Category, bp.Unit |
| Barcode uniqueness | Sales/Database/Migration_AddUniqueIndex_Barcode.sql | unique index on tblProduct.barcode, nulls allowed | n/a | Ported as filtered unique index |
| Product search | ProductDAL.cs | LoadProductsSP | n/a | Ported to ProductService.SearchAsync |
| Excel product import | Sales/BusinessLogic/ProductExcelImportBLL.cs | tblProduct | Excel reader | Planned |
| LAN scanner | Sales/Helpers/Network/BarcodeScanHub.cs, BarcodeScanModels.cs, docs/NETWORK_BARCODE_SCANNER_PLAN.md | none | HTTP listener on the desktop | Replaced by the REST API (GET /products/by-barcode) |
| Mobile scanner | MobileApp (Flutter), MSS_Scanner.apk | none | Flutter, http | Mobile client will call the new API |
| Manufacturing barcodes | Sales/BusinessLogic/Mfg/* | tblProduct | Manufacturing module | Out of scope |

## Not migrated

Sales, purchases, inventory transactions, price lists, stock-take, customers and suppliers. Printing needs only product identity and sale price.

## Behaviours preserved

- Barcode text falls back to the product code when the barcode is empty.
- Auto symbology: 12 or 13 digits use EAN-13, anything else Code128.
- EAN-13 passes 12 digits to the generator, which adds the check digit.
- Barcode is unique when present.
- Default thermal resolution is 203 dpi (8 dots per mm).

## Recommended additions (not in source)

Users, roles and an audit log, label template designer, print history reports, offline queue for mobile, product import.
