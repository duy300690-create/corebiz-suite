using System.Globalization;

namespace CoreBiz.Erp.Web.Helpers;

/// <summary>
/// Hàm định dạng tiền tệ VND thống nhất có dấu chấm phân tách hàng nghìn (VD: 1.250.000 VND).
/// </summary>
public static class MoneyHelper
{
    private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

    public static string Vnd(decimal amount)
        => $"{Math.Round(amount, 0).ToString("#,##0", ViCulture)} VND";

    public static string VndPerKg(decimal amount)
        => $"{Math.Round(amount, 0).ToString("#,##0", ViCulture)} VND/kg";

    public static string VndPlain(decimal amount)
        => Math.Round(amount, 0).ToString("#,##0", ViCulture);
}

