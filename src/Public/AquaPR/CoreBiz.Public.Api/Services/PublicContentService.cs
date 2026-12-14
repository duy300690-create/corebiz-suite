using CoreBiz.Public.Api.Interfaces;
using CoreBiz.Shared.Contracts.Public;

namespace CoreBiz.Public.Api.Services;

public class PublicContentService : IPublicContentService
{
    private readonly object _sync = new();
    private readonly CompanyProfileDto _profile = new();

    private readonly List<FeaturedProductDto> _products =
    [
        new()
        {
            Code = "AQ-TOM-42P-25",
            Name = "Thức Ăn Tôm Thẻ Siêu Tăng Trọng 42% Đạm",
            Category = "Thức ăn Tôm",
            Highlight = "Đạm thô 42% • Viên 1.2–1.8mm • Bao 25kg",
            Summary = "Công thức bổ sung dầu gan mực và acid amin thiết yếu giúp tôm bắt mồi mạnh, lột xác đồng đều, giảm FCR chỉ còn 1.05–1.15.",
            Badge = "Bán chạy"
        },
        new()
        {
            Code = "AQ-TOM-38P-25",
            Name = "Thức Ăn Tôm Sú Cao Cấp Giai Đoạn Về Đích",
            Category = "Thức ăn Tôm",
            Highlight = "Đạm thô 38% • Ổn định trong nước > 3 giờ",
            Summary = "Độ bền viên cao hạn chế tan rã gây ô nhiễm đáy ao, tăng sắc tố vỏ bóng đẹp và chắc thịt khi thu hoạch size lớn.",
            Badge = "Chủ lực"
        },
        new()
        {
            Code = "AQ-CA-30P-25",
            Name = "Thức Ăn Cá Tra & Cá Da Trơn Nổi 30% Đạm",
            Category = "Thức ăn Cá",
            Highlight = "Viên nổi 3–6mm • Tỷ lệ thịt fillet trắng cao",
            Summary = "Cân bằng năng lượng tiêu hóa và vitamin C ổn định giúp cá lớn nhanh, gan khỏe, giảm mỡ bụng và tiết kiệm chi phí vụ nuôi.",
            Badge = "Chủ lực"
        },
        new()
        {
            Code = "AQ-CA-35P-25",
            Name = "Thức Ăn Cá Biển & Cá Lóc Tăng Trưởng Nhanh",
            Category = "Thức ăn Cá",
            Highlight = "Đạm thô 35% • Bổ sung khoáng hữu cơ",
            Summary = "Hàm lượng bột cá biển chọn lọc cao giúp cá săn chắc, sức đề kháng tốt trong điều kiện thời tiết giao mùa.",
            Badge = "Mới"
        },
        new()
        {
            Code = "AQ-BIO-MEN-01",
            Name = "Men Vi Sinh Xử Lý Đáy Ao & Tiêu Hóa Đường Ruột",
            Category = "Chế phẩm Sinh học",
            Highlight = "Bacillus mật độ cao • Gói 1kg / Xô 5kg",
            Summary = "Phân hủy nhanh thức ăn dư thừa, cắt tảo độc, giảm khí độc NH3/H2S và bảo vệ đường ruột tôm cá suốt vụ nuôi.",
            Badge = "Trọn gói"
        },
        new()
        {
            Code = "AQ-MIN-KHOANG-10",
            Name = "Khoáng Tạt Đa Vi Lượng Hỗ Trợ Lột Xác Nhanh",
            Category = "Chế phẩm Sinh học",
            Highlight = "Hòa tan 100% • Bao 10kg tiện dụng",
            Summary = "Bổ sung Ca, Mg, K giúp tôm cứng vỏ nhanh sau lột xác, hạn chế cong thân đục cơ ở ao nuôi mật độ cao.",
            Badge = "Mới"
        }
    ];

    private readonly List<NewsPostDto> _news =
    [
        new()
        {
            Slug = "bi-quyet-toi-uu-fcr-vu-tom-2026",
            Title = "5 nguyên tắc quản lý cho ăn giúp hạ hệ số FCR xuống dưới 1.15",
            Category = "Kỹ thuật nuôi",
            PublishedDate = DateTime.Today.AddDays(-5),
            Excerpt = "Cách điều chỉnh khẩu phần theo nhiệt độ nước, chu kỳ lột xác và cỡ viên cám để tiết kiệm 10–15% chi phí thức ăn mỗi vụ."
        },
        new()
        {
            Slug = "chinh-sach-dai-ly-thuy-san-mua-vu-moi",
            Title = "Chính sách đồng hành cùng Đại lý & Trang trại nuôi thủy sản vụ mới",
            Category = "Tin phân phối",
            PublishedDate = DateTime.Today.AddDays(-14),
            Excerpt = "Hỗ trợ giao hàng nhanh tận ao/trại, tư vấn chuyển đổi cỡ viên kịp thời và kiểm soát chất lượng lô hàng mới xuất xưởng."
        },
        new()
        {
            Slug = "kiem-soat-moi-truong-ao-nuoi-mua-mua",
            Title = "Giải pháp giữ ổn định pH và kiềm ao nuôi khi chuyển mùa mưa nắng",
            Category = "Kỹ thuật nuôi",
            PublishedDate = DateTime.Today.AddDays(-26),
            Excerpt = "Kết hợp men vi sinh xử lý đáy và khoáng tạt định kỳ giúp giảm stress cho đàn tôm cá và phòng ngừa phân trắng hiệu quả."
        }
    ];

    private readonly List<ContactInquiryDto> _inquiries = [];

    public Task<CompanyProfileDto> GetProfileAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(_profile);
    }

    public Task<IReadOnlyList<FeaturedProductDto>> GetFeaturedProductsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<FeaturedProductDto>>(_products.ToList());
    }

    public Task<IReadOnlyList<NewsPostDto>> GetNewsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<NewsPostDto>>(_news.ToList());
    }

    public Task<ContactInquiryDto> SubmitInquiryAsync(ContactInquiryDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        dto.SubmittedAt = DateTime.Now;
        lock (_sync)
        {
            _inquiries.Insert(0, dto);
        }

        return Task.FromResult(dto);
    }

    public Task<IReadOnlyList<ContactInquiryDto>> GetInquiriesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            return Task.FromResult<IReadOnlyList<ContactInquiryDto>>(_inquiries.ToList());
        }
    }
}
