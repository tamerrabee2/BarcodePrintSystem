namespace Barcode.Domain;

public enum BarcodeSymbology : byte { Auto = 0, Code128 = 1, EAN13 = 2, Code39 = 3, QRCode = 4 }

public enum PrintEngine : byte { GdiDriverStock = 0, GdiCustomSize = 1, TsplDirect = 2 }

public enum PrintJobStatus : byte { Pending = 0, Printing = 1, Printed = 2, Failed = 3, Cancelled = 4 }

public enum RequestSource : byte { Desktop = 0, Web = 1, Mobile = 2 }
