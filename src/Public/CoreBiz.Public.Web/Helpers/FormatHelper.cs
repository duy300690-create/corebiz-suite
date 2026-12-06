namespace CoreBiz.Public.Web.Helpers;

/// <summary>
/// Các hàm C# dùng chung cho giao diện Public (định dạng ngày theo ngôn ngữ, icon, badge, ảnh sản phẩm, liên kết).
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
        "JIG-AUTO" => "bi-bullseye",
        "PNL-HMI" => "bi-display",
        _ => "bi-box-seam"
    };

    public static string ProductImage(string? code) => (code ?? string.Empty).ToUpperInvariant() switch
    {
        "CNC-5AX" => "/images/prod-cnc-5ax.jpg",
        "CAB-IP65" => "/images/prod-cabinet-ip65.jpg",
        "STL-304" => "/images/prod-conveyor-304.jpg",
        "OEM-PRO" => "/images/prod-oem-turnkey.jpg",
        "JIG-AUTO" => "/images/prod-cnc-5ax.jpg",
        "PNL-HMI" => "/images/prod-cabinet-ip65.jpg",
        _ => "/images/prod-oem-turnkey.jpg"
    };

    public static string NewsImage(string? slug, int index = 0)
    {
        var key = (slug ?? string.Empty).ToLowerInvariant();
        if (key.Contains("cnc")) return "/images/hero-factory.jpg";
        if (key.Contains("iso")) return "/images/prod-cnc-5ax.jpg";
        if (key.Contains("erp")) return "/images/prod-oem-turnkey.jpg";

        return (index % 4) switch
        {
            0 => "/images/hero-factory.jpg",
            1 => "/images/prod-cnc-5ax.jpg",
            2 => "/images/prod-oem-turnkey.jpg",
            _ => "/images/prod-conveyor-304.jpg"
        };
    }

    public static string BadgeCss(string? badge) => (badge ?? string.Empty).Trim().ToLowerInvariant() switch
    {
        "bán chạy" or "best seller" => "cb-badge cb-badge-amber",
        "chủ lực" or "flagship" => "cb-badge cb-badge-blue",
        "mới" or "new" => "cb-badge cb-badge-emerald",
        "trọn gói" or "turnkey" => "cb-badge cb-badge-indigo",
        _ => "cb-badge cb-badge-slate"
    };

    public static string CleanTel(string? phone)
        => string.IsNullOrWhiteSpace(phone)
            ? "#"
            : "tel:" + new string(phone.Where(c => char.IsDigit(c) || c == '+').ToArray());
}
