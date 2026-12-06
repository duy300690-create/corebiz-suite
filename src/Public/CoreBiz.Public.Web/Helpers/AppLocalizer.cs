using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;

namespace CoreBiz.Public.Web.Helpers;

/// <summary>
/// Dịch vụ đa ngôn ngữ cho cổng thông tin Public, đọc trực tiếp từ Resources/{vi,en,zh}.json.
/// </summary>
public class AppLocalizer(IWebHostEnvironment env)
{
    private readonly ConcurrentDictionary<string, (DateTime LastWriteUtc, Dictionary<string, string> Data)> _cache = new();

    private static readonly Dictionary<string, string> ValueKeyMap = new(StringComparer.OrdinalIgnoreCase)
    {
        // Thông tin hồ sơ doanh nghiệp mặc định
        ["Giải pháp Sản xuất Chính xác & Vận hành Doanh nghiệp Toàn diện"] = "Profile.Slogan",
        ["Đồng hành cùng hơn 350+ doanh nghiệp tối ưu chuỗi cung ứng, sản xuất tự động hóa và kiểm soát chất lượng chuẩn quốc tế."] = "Profile.SubHeadline",
        ["KCN VSIP II, TP. Thủ Dầu Một, Bình Dương"] = "Profile.Address",

        // Danh mục & Nhãn sản phẩm
        ["Cơ khí chính xác"] = "Category.PrecisionMachining",
        ["Tủ điện & Vỏ máy"] = "Category.Cabinets",
        ["Kết cấu thép"] = "Category.SteelStructure",
        ["Giải pháp sản xuất"] = "Category.ManufacturingSolution",
        ["Bán chạy"] = "Badge.BestSeller",
        ["Chủ lực"] = "Badge.Flagship",
        ["Mới"] = "Badge.New",
        ["Trọn gói"] = "Badge.Turnkey",

        // Sản phẩm nổi bật
        ["Linh kiện Nhôm CNC 5 Trục"] = "Product.CNC5AX.Name",
        ["Dung sai ±0.005mm • Chuẩn ISO 9001"] = "Product.CNC5AX.Highlight",
        ["Gia công chi tiết máy độ chính xác cao cho ngành tự động hóa, y tế và robot công nghiệp."] = "Product.CNC5AX.Summary",
        ["Gia công chi tiết máy độ chính xác cao cho ngành tự động hóa và robot công nghiệp."] = "Product.CNC5AX.Summary",

        ["Vỏ Tủ Điều Khiển Công Nghiệp"] = "Product.CABIP65.Name",
        ["Sơn tĩnh điện IP65 • Chống ăn mòn"] = "Product.CABIP65.Highlight",
        ["Thiết kế và sản xuất hàng loạt vỏ tủ điện, khung máy theo bản vẽ kỹ thuật riêng của nhà máy."] = "Product.CABIP65.Summary",
        ["Thiết kế và sản xuất hàng loạt vỏ tủ điện theo bản vẽ kỹ thuật riêng của nhà máy."] = "Product.CABIP65.Summary",

        ["Khung Gá & Băng Tải Inox 304"] = "Product.STL304.Name",
        ["Chịu tải cao • Hàn TIG thẩm mỹ"] = "Product.STL304.Highlight",
        ["Hệ khung gá, bàn thao tác và dây chuyền lắp ráp đáp ứng tiêu chuẩn phòng sạch và thực phẩm."] = "Product.STL304.Summary",
        ["Hệ khung gá, bàn thao tác và dây chuyền lắp ráp đáp ứng tiêu chuẩn phòng sạch."] = "Product.STL304.Summary",

        ["Dịch Vụ Gia Công OEM Trọn Gói"] = "Product.OEMPRO.Name",
        ["Từ mẫu thử đến sản xuất hàng loạt"] = "Product.OEMPRO.Highlight",
        ["Tư vấn tối ưu vật liệu, gia công thử nghiệm nhanh và kiểm soát chất lượng 100% trước xuất xưởng."] = "Product.OEMPRO.Summary",
        ["Tư vấn tối ưu vật liệu và kiểm soát chất lượng 100% trước xuất xưởng."] = "Product.OEMPRO.Summary",

        ["Đồ Gá Kiểm Tra & Lắp Ráp Tự Động"] = "Product.JIGAUTO.Name",
        ["Anodize cứng • Chống tĩnh điện ESD"] = "Product.JIGAUTO.Highlight",
        ["Thiết kế chế tạo đồ gá (Jig/Fixture) độ lặp lại cao cho dây chuyền SMT và lắp ráp linh kiện điện tử."] = "Product.JIGAUTO.Summary",

        ["Bệ Điều Khiển HMI & Tủ Rack Kín"] = "Product.PNLHMI.Name",
        ["Thép mạ kẽm / Inox • Chuẩn công nghiệp"] = "Product.PNLHMI.Highlight",
        ["Trạm điều khiển vận hành máy tích hợp màn hình HMI, nút dừng khẩn và quản lý cáp gọn gàng."] = "Product.PNLHMI.Summary",

        // Danh mục & Nội dung tin tức
        ["Tin doanh nghiệp"] = "NewsCategory.Corporate",
        ["Chất lượng"] = "NewsCategory.Quality",
        ["Công nghệ"] = "NewsCategory.Technology",

        ["CoreBiz đưa vào vận hành dây chuyền phay CNC 5 trục thế hệ mới"] = "News.Item1.Title",
        ["Nâng công suất gia công chính xác thêm 45%, rút ngắn thời gian giao hàng cho các đối tác FDI."] = "News.Item1.Excerpt",
        ["Nâng công suất gia công chính xác thêm 45%, rút ngắn thời gian giao hàng."] = "News.Item1.Excerpt",

        ["Tái chứng nhận hệ thống quản lý chất lượng ISO 9001:2015 năm 2026"] = "News.Item2.Title",
        ["Tái chứng nhận hệ thống quản lý chất lượng ISO 9001:2015"] = "News.Item2.Title",
        ["Cam kết minh bạch toàn bộ quy trình kiểm soát từ nguyên liệu đầu vào đến thành phẩm."] = "News.Item2.Excerpt",
        ["Cam kết minh bạch toàn bộ quy trình kiểm soát từ đầu vào đến thành phẩm."] = "News.Item2.Excerpt",

        ["Ứng dụng CoreBiz ERP giúp rút ngắn 30% thời gian điều độ sản xuất"] = "News.Item3.Title",
        ["Số hóa đồng bộ từ đơn hàng, kho vận, sản xuất đến kế toán để kiểm soát tiến độ theo thời gian thực."] = "News.Item3.Excerpt",
        ["Số hóa đồng bộ từ đơn hàng, kho vận, sản xuất đến kế toán."] = "News.Item3.Excerpt"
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

    /// <summary>
    /// Dịch dữ liệu tĩnh/mẫu trả về từ API sang ngôn ngữ hiện tại; giữ nguyên nếu là dữ liệu mới chưa định nghĩa khóa.
    /// </summary>
    public string Map(string? rawValue)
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

