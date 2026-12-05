using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;

namespace CoreBiz.Erp.Web.Helpers;

/// <summary>
/// Dịch vụ đa ngôn ngữ đọc trực tiếp từ file JSON (Resources/vi.json, en.json, zh.json).
/// Tự động nạp lại khi file JSON thay đổi mà không cần build lại code.
/// </summary>
public class AppLocalizer(IWebHostEnvironment env)
{
    private readonly ConcurrentDictionary<string, (DateTime LastWriteUtc, Dictionary<string, string> Data)> _cache = new();

    private static readonly Dictionary<string, string> ValueKeyMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Nháp"] = "Status.Draft",
        ["Chờ duyệt"] = "Status.Pending",
        ["Đã duyệt"] = "Status.Approved",
        ["Hoàn tất"] = "Status.Completed",
        ["Hoàn thành"] = "Status.Completed",
        ["Đang làm việc"] = "Status.Working",
        ["Tạm nghỉ"] = "Status.OnLeave",
        ["Đã nghỉ việc"] = "Status.Resigned",
        ["Chờ xác nhận"] = "Status.PendingConfirm",
        ["Đang lập kế hoạch"] = "Status.Planning",
        ["Đang sản xuất"] = "Status.InProduction",
        ["Đang giao hàng"] = "Status.Shipping",
        ["Đã nhập kho"] = "Status.StockedIn",
        ["Chưa thanh toán"] = "Status.Unpaid",
        ["Đặt cọc 50%"] = "Status.Deposit50",
        ["Đã thanh toán"] = "Status.Paid",
        ["Chưa xuất"] = "Status.NotIssued",
        ["Đã xuất hóa đơn"] = "Status.Issued",
        ["Đã chi trả"] = "Status.PaidOut",
        ["Hết hàng"] = "Status.OutOfStock",
        ["Sắp hết hàng"] = "Status.LowStock",
        ["An toàn"] = "Status.Safe",
        ["Bình thường"] = "Priority.Normal",
        ["Cao"] = "Priority.High",
        ["Khẩn cấp"] = "Priority.Urgent",
        ["Nhập kho"] = "Type.StockIn",
        ["Xuất kho"] = "Type.StockOut",
        ["Phiếu thu"] = "Type.Receipt",
        ["Phiếu chi"] = "Type.Payment",
        ["Bút toán tổng hợp"] = "Type.Journal",
        ["Hồ sơ Bán hàng"] = "Type.SalesDossier",
        ["Hồ sơ Mua hàng"] = "Type.PurchaseDossier",
        ["Chuyển khoản"] = "Pay.BankTransfer",
        ["Tiền mặt"] = "Pay.Cash"
    };

    public string CurrentCulture
    {
        get
        {
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
            return lang is "en" or "zh" ? lang : "vi";
        }
    }

    public string this[string key] => GetString(key);

    public string Status(string? rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue)) return string.Empty;
        return ValueKeyMap.TryGetValue(rawValue.Trim(), out var key)
            ? GetString(key)
            : rawValue;
    }

    public string GetString(string key)
    {
        var lang = CurrentCulture;
        var dict = LoadDictionary(lang);
        if (dict.TryGetValue(key, out var value) && !string.IsNullOrEmpty(value))
            return value;

        if (lang != "vi")
        {
            var fallback = LoadDictionary("vi");
            if (fallback.TryGetValue(key, out var viValue) && !string.IsNullOrEmpty(viValue))
                return viValue;
        }

        return key;
    }

    private Dictionary<string, string> LoadDictionary(string lang)
    {
        var filePath = Path.Combine(env.ContentRootPath, "Resources", $"{lang}.json");
        if (!File.Exists(filePath)) return [];

        var lastWrite = File.GetLastWriteTimeUtc(filePath);
        if (_cache.TryGetValue(lang, out var cached) && cached.LastWriteUtc == lastWrite)
            return cached.Data;

        var json = File.ReadAllText(filePath);
        var data = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? [];
        _cache[lang] = (lastWrite, data);
        return data;
    }
}
