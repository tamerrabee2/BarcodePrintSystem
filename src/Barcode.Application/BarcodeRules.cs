using Barcode.Domain;

namespace Barcode.Application;

/// <summary>Barcode rules shared by every client. Ported from BarcodePrintHelper in the Sales project.</summary>
public static class BarcodeRules
{
    /// <summary>Auto: 12 or 13 digits resolve to EAN13, anything else to Code128.</summary>
    public static BarcodeSymbology Resolve(BarcodeSymbology requested, string text)
    {
        if (requested != BarcodeSymbology.Auto) return requested;
        var t = (text ?? string.Empty).Trim();
        bool digits = t.Length > 0 && t.All(char.IsAsciiDigit);
        return digits && (t.Length == 12 || t.Length == 13) ? BarcodeSymbology.EAN13 : BarcodeSymbology.Code128;
    }

    public static int Ean13CheckDigit(string first12)
    {
        if (first12 is null || first12.Length != 12 || !first12.All(char.IsAsciiDigit))
            throw new ArgumentException("EAN-13 requires exactly 12 digits.", nameof(first12));
        int sum = 0;
        for (int i = 0; i < 12; i++)
            sum += (first12[i] - '0') * (i % 2 == 0 ? 1 : 3);
        return (10 - sum % 10) % 10;
    }

    public static bool IsValidEan13(string value) =>
        value is { Length: 13 } && value.All(char.IsAsciiDigit) &&
        Ean13CheckDigit(value[..12]) == value[12] - '0';

    /// <summary>Text printed under the bars: the barcode, or the product code when no barcode exists.</summary>
    public static string TextFor(Product p) =>
        string.IsNullOrWhiteSpace(p.Barcode) ? p.Code : p.Barcode.Trim();
}
