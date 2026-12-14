using System.Net.Http.Json;
using CoreBiz.Public.Web.Helpers;
using CoreBiz.Public.Web.Models;
using CoreBiz.Shared.Contracts.Public;

namespace CoreBiz.Public.Web.Services;

/// <summary>
/// Kết nối Public API lấy dữ liệu quảng bá sản phẩm Thức ăn Thủy sản (kèm dữ liệu mẫu dự phòng khi API offline).
/// </summary>
public class PublicApiService(HttpClient httpClient, ILogger<PublicApiService> logger)
{
    public async Task<CompanyProfileDto> GetProfileAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await httpClient.GetFromJsonAsync<CompanyProfileDto>("api/public/profile", cancellationToken)
                ?? new CompanyProfileDto();
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "Public API không phản hồi khi tải hồ sơ công ty, dùng dữ liệu dự phòng.");
            return new CompanyProfileDto();
        }
    }

    public async Task<IReadOnlyList<FeaturedProductDto>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await httpClient.GetFromJsonAsync<List<FeaturedProductDto>>("api/public/products", cancellationToken)
                ?? FallbackProducts();
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "Public API không phản hồi khi tải sản phẩm nổi bật, dùng dữ liệu dự phòng.");
            return FallbackProducts();
        }
    }

    public async Task<ProductDetailViewModel?> GetProductByCodeAsync(string? code, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        var products = await GetProductsAsync(cancellationToken);
        var match = products.FirstOrDefault(p => p.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase));
        return match is null ? null : BuildProductDetail(match);
    }

    public async Task<IReadOnlyList<NewsPostDto>> GetNewsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await httpClient.GetFromJsonAsync<List<NewsPostDto>>("api/public/news", cancellationToken)
                ?? FallbackNews();
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "Public API không phản hồi khi tải tin tức, dùng dữ liệu dự phòng.");
            return FallbackNews();
        }
    }

    public async Task<IReadOnlyList<NewsArticleViewModel>> GetNewsArticlesAsync(CancellationToken cancellationToken = default)
    {
        var posts = await GetNewsAsync(cancellationToken);
        return posts.Select((post, idx) => new NewsArticleViewModel
        {
            Post = post,
            ImageUrl = FormatHelper.NewsImage(post.Slug, idx),
            ReadMinutes = 3 + (idx % 3),
            BodyKey = post.Excerpt
        }).ToList();
    }

    public async Task<bool> SubmitContactAsync(ContactInquiryDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var res = await httpClient.PostAsJsonAsync("api/public/contact", dto, cancellationToken);
            return res.IsSuccessStatusCode;
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Lỗi gửi yêu cầu liên hệ tới Public API.");
            return false;
        }
    }

    public IReadOnlyList<MilestoneItem> GetMilestones() =>
    [
        new() { Year = "2012", TitleKey = "Khởi đầu hệ thống phân phối thủy sản", DescKey = "Cung ứng những lô thức ăn tôm cá đầu tiên cho khu vực nuôi trọng điểm.", TagKey = "Nền móng" },
        new() { Year = "2017", TitleKey = "Mở rộng kho mát & đội xe vận tải riêng", DescKey = "Đầu tư kho chuẩn khô thoáng và đội xe giao hàng tận ao/trại trong ngày.", TagKey = "Hạ tầng" },
        new() { Year = "2022", TitleKey = "Đa dạng hóa danh mục dinh dưỡng & vi sinh", DescKey = "Phát triển trọn bộ giải pháp thức ăn tôm, cá và chế phẩm sinh học bảo vệ môi trường ao.", TagKey = "Đột phá" },
        new() { Year = "2026", TitleKey = "Số hóa chuỗi cung ứng & quản trị lô FEFO", DescKey = "Áp dụng nền tảng quản trị hiện đại giúp kiểm soát hạn dùng từng lô cám và giao hàng chính xác 99.6%.", TagKey = "Hiện đại" }
    ];

    public IReadOnlyList<EquipmentItem> GetEquipments() =>
    [
        new() { Code = "LAB-QA", NameKey = "Phòng kiểm nghiệm độ đạm & độ bền nước", OriginKey = "Tiêu chuẩn nội bộ", CapacityKey = "Kiểm tra 100% lô nhập", PrecisionKey = "Độ bền nước > 3 giờ", StatusKey = "Đang hoạt động" },
        new() { Code = "WH-COOL", NameKey = "Hệ thống kho bảo quản chống ẩm chuẩn FEFO", OriginKey = "Kho mẫu trung tâm", CapacityKey = "Sức chứa 5.000 tấn", PrecisionKey = "Độ ẩm < 65%", StatusKey = "Đang hoạt động" },
        new() { Code = "LOG-TRK", NameKey = "Đội xe tải & ghe sà lan giao tận ao", OriginKey = "Vận tải đa phương thức", CapacityKey = "Xe 5T – 15T & Ghe", PrecisionKey = "Giao trong 24h", StatusKey = "Sẵn sàng 24/7" }
    ];

    public IReadOnlyList<FaqItem> GetFaqs() =>
    [
        new() { Id = "faq1", QuestionKey = "Đại lý mới cần đặt tối thiểu bao nhiêu tấn để hưởng giá sỉ?", AnswerKey = "Chúng tôi hỗ trợ chính sách linh hoạt cho cả đại lý cấp 1, cấp 2 và trang trại nuôi quy mô vừa đến lớn. Liên hệ để nhận bảng giá mẫu chi tiết." },
        new() { Id = "faq2", QuestionKey = "Có hỗ trợ giao thẳng từ nhà máy về ao/trại cho đơn lớn không?", AnswerKey = "Có. Với đơn hàng từ 10 tấn trở lên, hệ thống hỗ trợ điều xe giao thẳng tận trại giúp tiết kiệm tối đa chi phí bốc xếp và thời gian chờ." },
        new() { Id = "faq3", QuestionKey = "Làm sao chọn đúng cỡ viên thức ăn theo từng giai đoạn tôm/cá?", AnswerKey = "Đội ngũ kỹ thuật thủy sản luôn tư vấn miễn phí bảng chuyển đổi cỡ viên theo tuần tuổi và trọng lượng đàn nuôi để tối ưu FCR." }
    ];

    private static ProductDetailViewModel BuildProductDetail(FeaturedProductDto product)
    {
        var code = (product.Code ?? string.Empty).ToUpperInvariant();
        var (protein, pellet, pack, shelfLife, target) = code switch
        {
            "AQ-TOM-42P-25" => ("Đạm thô ≥ 42% • Béo ≥ 6%", "Viên mảnh 1.2 – 1.8 mm", "Bao 25 kg chống ẩm", "90 ngày kể từ NSX", "Tôm thẻ chân trắng giai đoạn 15–60 ngày"),
            "AQ-TOM-38P-25" => ("Đạm thô ≥ 38% • Béo ≥ 5%", "Viên 2.0 – 2.2 mm", "Bao 25 kg chống ẩm", "90 ngày kể từ NSX", "Tôm sú & tôm thẻ giai đoạn về đích"),
            "AQ-CA-30P-25" => ("Đạm thô ≥ 30% • Xơ ≤ 6%", "Viên nổi 3.0 – 6.0 mm", "Bao 25 kg", "120 ngày kể từ NSX", "Cá tra, cá basa, cá da trơn thương phẩm"),
            "AQ-CA-35P-25" => ("Đạm thô ≥ 35% • Khoáng hữu cơ", "Viên nổi 2.5 – 5.0 mm", "Bao 25 kg", "120 ngày kể từ NSX", "Cá biển, cá lóc, cá rô phi mật độ cao"),
            "AQ-BIO-MEN-01" => ("Bacillus spp ≥ 10⁹ CFU/g", "Dạng bột hòa tan nhanh", "Gói 1 kg / Xô 5 kg", "18 tháng kể từ NSX", "Xử lý đáy ao & hỗ trợ đường ruột tôm cá"),
            _ => ("Ca, Mg, K & Khoáng vi lượng", "Dạng hạt siêu mịn", "Bao 10 kg", "24 tháng kể từ NSX", "Tạt trực tiếp xuống ao hỗ trợ cứng vỏ")
        };

        return new ProductDetailViewModel
        {
            Product = product,
            ImageUrl = FormatHelper.ProductImage(product.Code),
            MaterialKey = protein,
            ToleranceKey = pellet,
            LeadTimeKey = pack,
            MoqKey = shelfLife,
            StandardKey = target,
            Specs =
            [
                new() { LabelKey = "Hàm lượng dinh dưỡng", ValueKey = protein },
                new() { LabelKey = "Kích cỡ viên / Dạng bào chế", ValueKey = pellet },
                new() { LabelKey = "Quy cách đóng gói", ValueKey = pack },
                new() { LabelKey = "Hạn sử dụng tiêu chuẩn", ValueKey = shelfLife },
                new() { LabelKey = "Đối tượng áp dụng", ValueKey = target }
            ],
            ApplicationKeys =
            [
                "Nuôi tôm công nghiệp mật độ cao",
                "Trang trại cá thương phẩm xuất khẩu",
                "Hệ thống đại lý phân phối vật tư thủy sản",
                "Mô hình ao lót bạt tuần hoàn ít thay nước"
            ]
        };
    }

    private static List<FeaturedProductDto> FallbackProducts() =>
    [
        new() { Code = "AQ-TOM-42P-25", Name = "Thức Ăn Tôm Thẻ Siêu Tăng Trọng 42% Đạm", Category = "Thức ăn Tôm", Highlight = "Đạm thô 42% • Viên 1.2–1.8mm • Bao 25kg", Summary = "Công thức bổ sung dầu gan mực và acid amin thiết yếu giúp tôm bắt mồi mạnh, lột xác đồng đều, giảm FCR chỉ còn 1.05–1.15.", Badge = "Bán chạy" },
        new() { Code = "AQ-TOM-38P-25", Name = "Thức Ăn Tôm Sú Cao Cấp Giai Đoạn Về Đích", Category = "Thức ăn Tôm", Highlight = "Đạm thô 38% • Ổn định trong nước > 3 giờ", Summary = "Độ bền viên cao hạn chế tan rã gây ô nhiễm đáy ao, tăng sắc tố vỏ bóng đẹp và chắc thịt khi thu hoạch size lớn.", Badge = "Chủ lực" },
        new() { Code = "AQ-CA-30P-25", Name = "Thức Ăn Cá Tra & Cá Da Trơn Nổi 30% Đạm", Category = "Thức ăn Cá", Highlight = "Viên nổi 3–6mm • Tỷ lệ thịt fillet trắng cao", Summary = "Cân bằng năng lượng tiêu hóa và vitamin C ổn định giúp cá lớn nhanh, gan khỏe, giảm mỡ bụng và tiết kiệm chi phí vụ nuôi.", Badge = "Chủ lực" },
        new() { Code = "AQ-CA-35P-25", Name = "Thức Ăn Cá Biển & Cá Lóc Tăng Trưởng Nhanh", Category = "Thức ăn Cá", Highlight = "Đạm thô 35% • Bổ sung khoáng hữu cơ", Summary = "Hàm lượng bột cá biển chọn lọc cao giúp cá săn chắc, sức đề kháng tốt trong điều kiện thời tiết giao mùa.", Badge = "Mới" },
        new() { Code = "AQ-BIO-MEN-01", Name = "Men Vi Sinh Xử Lý Đáy Ao & Tiêu Hóa Đường Ruột", Category = "Chế phẩm Sinh học", Highlight = "Bacillus mật độ cao • Gói 1kg / Xô 5kg", Summary = "Phân hủy nhanh thức ăn dư thừa, cắt tảo độc, giảm khí độc NH3/H2S và bảo vệ đường ruột tôm cá suốt vụ nuôi.", Badge = "Trọn gói" },
        new() { Code = "AQ-MIN-KHOANG-10", Name = "Khoáng Tạt Đa Vi Lượng Hỗ Trợ Lột Xác Nhanh", Category = "Chế phẩm Sinh học", Highlight = "Hòa tan 100% • Bao 10kg tiện dụng", Summary = "Bổ sung Ca, Mg, K giúp tôm cứng vỏ nhanh sau lột xác, hạn chế cong thân đục cơ ở ao nuôi mật độ cao.", Badge = "Mới" }
    ];

    private static List<NewsPostDto> FallbackNews() =>
    [
        new() { Slug = "bi-quyet-toi-uu-fcr-vu-tom-2026", Title = "5 nguyên tắc quản lý cho ăn giúp hạ hệ số FCR xuống dưới 1.15", Category = "Kỹ thuật nuôi", PublishedDate = DateTime.Today.AddDays(-5), Excerpt = "Cách điều chỉnh khẩu phần theo nhiệt độ nước, chu kỳ lột xác và cỡ viên cám để tiết kiệm 10–15% chi phí thức ăn mỗi vụ." },
        new() { Slug = "chinh-sach-dai-ly-thuy-san-mua-vu-moi", Title = "Chính sách đồng hành cùng Đại lý & Trang trại nuôi thủy sản vụ mới", Category = "Tin phân phối", PublishedDate = DateTime.Today.AddDays(-14), Excerpt = "Hỗ trợ giao hàng nhanh tận ao/trại, tư vấn chuyển đổi cỡ viên kịp thời và kiểm soát chất lượng lô hàng mới xuất xưởng." },
        new() { Slug = "kiem-soat-moi-truong-ao-nuoi-mua-mua", Title = "Giải pháp giữ ổn định pH và kiềm ao nuôi khi chuyển mùa mưa nắng", Category = "Kỹ thuật nuôi", PublishedDate = DateTime.Today.AddDays(-26), Excerpt = "Kết hợp men vi sinh xử lý đáy và khoáng tạt định kỳ giúp giảm stress cho đàn tôm cá và phòng ngừa phân trắng hiệu quả." }
    ];
}
