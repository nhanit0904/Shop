using System.Globalization;

namespace LaptopStore.Services;

public static class Format
{
    private static readonly CultureInfo Vi = new("vi-VN");

    /// <summary>2929000 → "2.929.000₫"</summary>
    public static string Vnd(this decimal value) => value.ToString("N0", Vi) + "₫";
}
