using Barcode.Application;
using Barcode.Domain;
using Xunit;

namespace Barcode.UnitTests;

public class BarcodeRulesTests
{
    [Theory]
    [InlineData("400638133393", BarcodeSymbology.EAN13)]
    [InlineData("4006381333931", BarcodeSymbology.EAN13)]
    [InlineData("ABC-123", BarcodeSymbology.Code128)]
    [InlineData("12345", BarcodeSymbology.Code128)]
    public void Auto_picks_symbology(string text, BarcodeSymbology expected) =>
        Assert.Equal(expected, BarcodeRules.Resolve(BarcodeSymbology.Auto, text));

    [Fact]
    public void Explicit_symbology_is_kept() =>
        Assert.Equal(BarcodeSymbology.QRCode, BarcodeRules.Resolve(BarcodeSymbology.QRCode, "400638133393"));

    [Fact]
    public void Ean13_check_digit() => Assert.Equal(1, BarcodeRules.Ean13CheckDigit("400638133393"));

    [Fact]
    public void Ean13_validation()
    {
        Assert.True(BarcodeRules.IsValidEan13("4006381333931"));
        Assert.False(BarcodeRules.IsValidEan13("4006381333932"));
    }

    [Fact]
    public void Text_falls_back_to_code()
    {
        Assert.Equal("P1", BarcodeRules.TextFor(new Product { Code = "P1", Barcode = " " }));
        Assert.Equal("999", BarcodeRules.TextFor(new Product { Code = "P1", Barcode = "999" }));
    }
}
