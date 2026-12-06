using System.Net.Http.Json;
using CoreBiz.Public.Web.Helpers;
using CoreBiz.Public.Web.Models;
using CoreBiz.Shared.Contracts.Public;

namespace CoreBiz.Public.Web.Services;

/// <summary>
/// Lớp kết nối Public API và cung cấp dữ liệu doanh nghiệp, sản phẩm, tin tức cho các Razor Pages.
/// Sau này chỉ cần mở rộng thêm endpoint trên CoreBiz.Public.Api là các trang tự đồng bộ.
/// </summary>
public class PublicApiService(HttpClient httpClient)
{
    public async Task<CompanyProfileDto> GetProfileAsync()
    {
        try
        {
            return await httpClient.GetFromJsonAsync<CompanyProfileDto>("api/public/profile")
                ?? new CompanyProfileDto();
        }
        catch
        {
            return new CompanyProfileDto();
        }
    }

    public async Task<IReadOnlyList<FeaturedProductDto>> GetProductsAsync()
    {
        IReadOnlyList<FeaturedProductDto> apiProducts;
        try
        {
            apiProducts = await httpClient.GetFromJsonAsync<List<FeaturedProductDto>>("api/public/products")
                ?? FallbackProducts();
        }
        catch
        {
            apiProducts = FallbackProducts();
        }

        // Bổ sung thêm các dòng sản phẩm trưng bày nếu API chưa trả về đầy đủ 6 mã chuẩn
        var merged = apiProducts.ToList();
        foreach (var extra in ExtraShowcaseProducts())
        {
            if (!merged.Any(p => p.Code.Equals(extra.Code, StringComparison.OrdinalIgnoreCase)))
            {
                merged.Add(extra);
            }
        }

        return merged;
    }

    public async Task<IReadOnlyList<ProductDetailViewModel>> GetProductDetailsAsync()
    {
        var products = await GetProductsAsync();
        return products.Select(BuildProductDetail).ToList();
    }

    public async Task<ProductDetailViewModel?> GetProductByCodeAsync(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        var products = await GetProductsAsync();
        var match = products.FirstOrDefault(p => p.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase));
        return match is null ? null : BuildProductDetail(match);
    }

    public async Task<IReadOnlyList<NewsPostDto>> GetNewsAsync()
    {
        try
        {
            return await httpClient.GetFromJsonAsync<List<NewsPostDto>>("api/public/news")
                ?? FallbackNews();
        }
        catch
        {
            return FallbackNews();
        }
    }

    public async Task<IReadOnlyList<NewsArticleViewModel>> GetNewsArticlesAsync()
    {
        var posts = await GetNewsAsync();
        return posts.Select((post, idx) => new NewsArticleViewModel
        {
            Post = post,
            ImageUrl = FormatHelper.NewsImage(post.Slug, idx),
            ReadMinutes = 3 + (idx % 3),
            BodyKey = post.Slug switch
            {
                "mo-rong-nha-xuong-cnc-2026" => "News.Item1.Body",
                "chung-nhan-iso-9001-2026" => "News.Item2.Body",
                "chuyen-doi-so-nha-may-corebiz-erp" => "News.Item3.Body",
                _ => string.Empty
            }
        }).ToList();
    }

    public async Task<bool> SubmitContactAsync(ContactInquiryDto dto)
    {
        try
        {
            var res = await httpClient.PostAsJsonAsync("api/public/contact", dto);
            return res.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public IReadOnlyList<MilestoneItem> GetMilestones() =>
    [
        new() { Year = "2014", TitleKey = "About.M1.Title", DescKey = "About.M1.Desc", TagKey = "About.M1.Tag" },
        new() { Year = "2018", TitleKey = "About.M2.Title", DescKey = "About.M2.Desc", TagKey = "About.M2.Tag" },
        new() { Year = "2022", TitleKey = "About.M3.Title", DescKey = "About.M3.Desc", TagKey = "About.M3.Tag" },
        new() { Year = "2026", TitleKey = "About.M4.Title", DescKey = "About.M4.Desc", TagKey = "About.M4.Tag" }
    ];

    public IReadOnlyList<EquipmentItem> GetEquipments() =>
    [
        new() { Code = "DMG-5AX", NameKey = "Equip.E1.Name", OriginKey = "Equip.E1.Origin", CapacityKey = "Equip.E1.Cap", PrecisionKey = "±0.005 mm", StatusKey = "Equip.StatusActive" },
        new() { Code = "LASER-6KW", NameKey = "Equip.E2.Name", OriginKey = "Equip.E2.Origin", CapacityKey = "Equip.E2.Cap", PrecisionKey = "±0.03 mm", StatusKey = "Equip.StatusActive" },
        new() { Code = "CMM-ZEISS", NameKey = "Equip.E3.Name", OriginKey = "Equip.E3.Origin", CapacityKey = "Equip.E3.Cap", PrecisionKey = "±0.0018 mm", StatusKey = "Equip.StatusCalibrated" },
        new() { Code = "COAT-AUTO", NameKey = "Equip.E4.Name", OriginKey = "Equip.E4.Origin", CapacityKey = "Equip.E4.Cap", PrecisionKey = "IP65 / 80µm", StatusKey = "Equip.StatusActive" }
    ];

    public IReadOnlyList<FaqItem> GetFaqs() =>
    [
        new() { Id = "faq1", QuestionKey = "Solutions.Faq1.Q", AnswerKey = "Solutions.Faq1.A" },
        new() { Id = "faq2", QuestionKey = "Solutions.Faq2.Q", AnswerKey = "Solutions.Faq2.A" },
        new() { Id = "faq3", QuestionKey = "Solutions.Faq3.Q", AnswerKey = "Solutions.Faq3.A" },
        new() { Id = "faq4", QuestionKey = "Solutions.Faq4.Q", AnswerKey = "Solutions.Faq4.A" }
    ];

    private static ProductDetailViewModel BuildProductDetail(FeaturedProductDto product)
    {
        var code = (product.Code ?? string.Empty).ToUpperInvariant();
        var (material, tolerance, leadTime, moq, std) = code switch
        {
            "CNC-5AX" => ("Spec.CNC5AX.Material", "±0.005 mm", "Spec.LeadTime.7Days", "Spec.Moq.10Pcs", "ISO 9001:2015 / ISO 2768-f"),
            "CAB-IP65" => ("Spec.CABIP65.Material", "±0.10 mm", "Spec.LeadTime.10Days", "Spec.Moq.5Units", "IEC 60529 (IP65) / RoHS"),
            "STL-304" => ("Spec.STL304.Material", "±0.15 mm", "Spec.LeadTime.12Days", "Spec.Moq.1Line", "SUS304 Cleanroom / HACCP"),
            "OEM-PRO" => ("Spec.OEMPRO.Material", "±0.01 mm", "Spec.LeadTime.14Days", "Spec.Moq.Flexible", "ISO 9001:2015 / CO-CQ"),
            "JIG-AUTO" => ("Spec.JIGAUTO.Material", "±0.008 mm", "Spec.LeadTime.7Days", "Spec.Moq.5Sets", "ISO 9001:2015 / ESD Safe"),
            _ => ("Spec.PNLHMI.Material", "±0.08 mm", "Spec.LeadTime.10Days", "Spec.Moq.5Units", "IP65 / CE Compliant")
        };

        return new ProductDetailViewModel
        {
            Product = product,
            ImageUrl = FormatHelper.ProductImage(product.Code),
            MaterialKey = material,
            ToleranceKey = tolerance,
            LeadTimeKey = leadTime,
            MoqKey = moq,
            StandardKey = std,
            Specs =
            [
                new() { LabelKey = "Spec.Label.Material", ValueKey = material },
                new() { LabelKey = "Spec.Label.Tolerance", ValueKey = tolerance },
                new() { LabelKey = "Spec.Label.LeadTime", ValueKey = leadTime },
                new() { LabelKey = "Spec.Label.Moq", ValueKey = moq },
                new() { LabelKey = "Spec.Label.Standard", ValueKey = std },
                new() { LabelKey = "Spec.Label.Inspection", ValueKey = "Spec.Inspection.CMM" }
            ],
            ApplicationKeys =
            [
                "Spec.App.Automation",
                "Spec.App.Electronics",
                "Spec.App.Cleanroom",
                "Spec.App.ExportOem"
            ]
        };
    }

    private static List<FeaturedProductDto> FallbackProducts() =>
    [
        new() { Code = "CNC-5AX", Name = "Linh kiện Nhôm CNC 5 Trục", Category = "Cơ khí chính xác", Highlight = "Dung sai ±0.005mm • Chuẩn ISO 9001", Summary = "Gia công chi tiết máy độ chính xác cao cho ngành tự động hóa, y tế và robot công nghiệp.", Badge = "Bán chạy" },
        new() { Code = "CAB-IP65", Name = "Vỏ Tủ Điều Khiển Công Nghiệp", Category = "Tủ điện & Vỏ máy", Highlight = "Sơn tĩnh điện IP65 • Chống ăn mòn", Summary = "Thiết kế và sản xuất hàng loạt vỏ tủ điện, khung máy theo bản vẽ kỹ thuật riêng của nhà máy.", Badge = "Chủ lực" },
        new() { Code = "STL-304", Name = "Khung Gá & Băng Tải Inox 304", Category = "Kết cấu thép", Highlight = "Chịu tải cao • Hàn TIG thẩm mỹ", Summary = "Hệ khung gá, bàn thao tác và dây chuyền lắp ráp đáp ứng tiêu chuẩn phòng sạch và thực phẩm.", Badge = "Mới" },
        new() { Code = "OEM-PRO", Name = "Dịch Vụ Gia Công OEM Trọn Gói", Category = "Giải pháp sản xuất", Highlight = "Từ mẫu thử đến sản xuất hàng loạt", Summary = "Tư vấn tối ưu vật liệu, gia công thử nghiệm nhanh và kiểm soát chất lượng 100% trước xuất xưởng.", Badge = "Trọn gói" }
    ];

    private static List<FeaturedProductDto> ExtraShowcaseProducts() =>
    [
        new() { Code = "JIG-AUTO", Name = "Đồ Gá Kiểm Tra & Lắp Ráp Tự Động", Category = "Cơ khí chính xác", Highlight = "Anodize cứng • Chống tĩnh điện ESD", Summary = "Thiết kế chế tạo đồ gá (Jig/Fixture) độ lặp lại cao cho dây chuyền SMT và lắp ráp linh kiện điện tử.", Badge = "Mới" },
        new() { Code = "PNL-HMI", Name = "Bệ Điều Khiển HMI & Tủ Rack Kín", Category = "Tủ điện & Vỏ máy", Highlight = "Thép mạ kẽm / Inox • Chuẩn công nghiệp", Summary = "Trạm điều khiển vận hành máy tích hợp màn hình HMI, nút dừng khẩn và quản lý cáp gọn gàng.", Badge = "Chủ lực" }
    ];

    private static List<NewsPostDto> FallbackNews() =>
    [
        new() { Slug = "mo-rong-nha-xuong-cnc-2026", Title = "CoreBiz đưa vào vận hành dây chuyền phay CNC 5 trục thế hệ mới", Category = "Tin doanh nghiệp", PublishedDate = DateTime.Today.AddDays(-10), Excerpt = "Nâng công suất gia công chính xác thêm 45%, rút ngắn thời gian giao hàng cho các đối tác FDI." },
        new() { Slug = "chung-nhan-iso-9001-2026", Title = "Tái chứng nhận hệ thống quản lý chất lượng ISO 9001:2015 năm 2026", Category = "Chất lượng", PublishedDate = DateTime.Today.AddDays(-24), Excerpt = "Cam kết minh bạch toàn bộ quy trình kiểm soát từ nguyên liệu đầu vào đến thành phẩm." },
        new() { Slug = "chuyen-doi-so-nha-may-corebiz-erp", Title = "Ứng dụng CoreBiz ERP giúp rút ngắn 30% thời gian điều độ sản xuất", Category = "Công nghệ", PublishedDate = DateTime.Today.AddDays(-40), Excerpt = "Số hóa đồng bộ từ đơn hàng, kho vận, sản xuất đến kế toán để kiểm soát tiến độ theo thời gian thực." }
    ];
}
