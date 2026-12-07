namespace CoreBiz.Public.Web.Helpers;

/// <summary>
/// Các hàm C# dùng chung cho cổng PR quảng bá Thức ăn Thủy sản.
/// </summary>
public static class FormatHelper
{
    public static string FormatDate(DateTime date) => date.ToString("dd/MM/yyyy");

    public static string ProductIcon(string? code) => (code ?? string.Empty).ToUpperInvariant() switch
    {
        "AQ-TOM-42P-25" or "AQ-TOM-38P-25" => "bi-water",
        "AQ-CA-30P-25" or "AQ-CA-35P-25" => "bi-tsunami",
        "AQ-BIO-MEN-01" => "bi-droplet-half",
        "AQ-MIN-KHOANG-10" => "bi-gem",
        _ => "bi-box-seam"
    };

    public static string ProductImage(string? code) => (code ?? string.Empty).ToUpperInvariant() switch
    {
        "AQ-TOM-42P-25" => "/images/aqua-slide-2.jpg",
        "AQ-TOM-38P-25" => "/images/aqua-slide-1.jpg",
        "AQ-CA-30P-25" => "/images/aqua-slide-3.jpg",
        "AQ-CA-35P-25" => "/images/aqua-slide-2.jpg",
        "AQ-BIO-MEN-01" => "/images/aqua-slide-1.jpg",
        "AQ-MIN-KHOANG-10" => "/images/aqua-slide-3.jpg",
        _ => "/images/aqua-slide-2.jpg"
    };

    public static string NewsImage(string? slug, int index = 0) => (index % 3) switch
    {
        0 => "/images/aqua-slide-1.jpg",
        1 => "/images/aqua-slide-3.jpg",
        _ => "/images/aqua-slide-2.jpg"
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
    {
        if (string.IsNullOrWhiteSpace(phone)) return "#";
        var digits = new string(phone.Where(c => char.IsDigit(c) || c == '+').ToArray());
        return string.IsNullOrEmpty(digits) ? "#" : "tel:" + digits;
    }
}
