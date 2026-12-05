namespace CoreBiz.Public.Web.Helpers;

/// <summary>
/// Các hàm C# dùng chung cho giao diện Public (định dạng ngày theo ngôn ngữ, icon, badge, liên kết).
/// </summary>
public static class FormatHelper
{
    public static string FormatDate(DateTime date, string culture) => culture switch
    {
        "en" => date.ToString("MMM dd, yyyy"),
        "zh" => date.ToString("yyyy-MM-dd"),
        _ => date.ToString("dd/MM/yyyy")
    };

    public static string ProductIcon(string? code) => (code ?? string.Empty).ToUpperInvariant() switch
    {
        "CNC-5AX" => "bi-cpu",
        "CAB-IP65" => "bi-hdd-rack",
        "STL-304" => "bi-boxes",
        "OEM-PRO" => "bi-gear-wide-connected",
        _ => "bi-box-seam"
    };

    public static string BadgeCss(string? badge) => (badge ?? string.Empty).Trim().ToLowerInvariant() switch
    {
        "bán chạy" => "cb-badge cb-badge-amber",
        "chủ lực" => "cb-badge cb-badge-blue",
        "mới" => "cb-badge cb-badge-emerald",
        "trọn gói" => "cb-badge cb-badge-indigo",
        _ => "cb-badge cb-badge-slate"
    };

    public static string CleanTel(string? phone)
        => string.IsNullOrWhiteSpace(phone)
            ? "#"
            : "tel:" + new string(phone.Where(c => char.IsDigit(c) || c == '+').ToArray());
}

