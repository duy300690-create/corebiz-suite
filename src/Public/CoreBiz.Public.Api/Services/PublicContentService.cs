using CoreBiz.Public.Api.Interfaces;
using CoreBiz.Shared.Contracts.Public;

namespace CoreBiz.Public.Api.Services;

public class PublicContentService : IPublicContentService
{
    private readonly CompanyProfileDto _profile = new();

    private readonly List<FeaturedProductDto> _products =
    [
        new()
        {
            Code = "CNC-5AX",
            Name = "Linh kiện Nhôm CNC 5 Trục",
            Category = "Cơ khí chính xác",
            Highlight = "Dung sai ±0.005mm • Chuẩn ISO 9001",
            Summary = "Gia công chi tiết máy độ chính xác cao cho ngành tự động hóa, y tế và robot công nghiệp.",
            Badge = "Bán chạy"
        },
        new()
        {
            Code = "CAB-IP65",
            Name = "Vỏ Tủ Điều Khiển Công Nghiệp",
            Category = "Tủ điện & Vỏ máy",
            Highlight = "Sơn tĩnh điện IP65 • Chống ăn mòn",
            Summary = "Thiết kế và sản xuất hàng loạt vỏ tủ điện, khung máy theo bản vẽ kỹ thuật riêng của nhà máy.",
            Badge = "Chủ lực"
        },
        new()
        {
            Code = "STL-304",
            Name = "Khung Gá & Băng Tải Inox 304",
            Category = "Kết cấu thép",
            Highlight = "Chịu tải cao • Hàn TIG thẩm mỹ",
            Summary = "Hệ khung gá, bàn thao tác và dây chuyền lắp ráp đáp ứng tiêu chuẩn phòng sạch và thực phẩm.",
            Badge = "Mới"
        },
        new()
        {
            Code = "OEM-PRO",
            Name = "Dịch Vụ Gia Công OEM Trọn Gói",
            Category = "Giải pháp sản xuất",
            Highlight = "Từ mẫu thử đến sản xuất hàng loạt",
            Summary = "Tư vấn tối ưu vật liệu, gia công thử nghiệm nhanh và kiểm soát chất lượng 100% trước xuất xưởng.",
            Badge = "Trọn gói"
        }
    ];

    private readonly List<NewsPostDto> _news =
    [
        new()
        {
            Slug = "mo-rong-nha-xuong-cnc-2026",
            Title = "CoreBiz đưa vào vận hành dây chuyền phay CNC 5 trục thế hệ mới",
            Category = "Tin doanh nghiệp",
            PublishedDate = DateTime.Today.AddDays(-10),
            Excerpt = "Nâng công suất gia công chính xác thêm 45%, rút ngắn thời gian giao hàng cho các đối tác FDI."
        },
        new()
        {
            Slug = "chung-nhan-iso-9001-2026",
            Title = "Tái chứng nhận hệ thống quản lý chất lượng ISO 9001:2015 năm 2026",
            Category = "Chất lượng",
            PublishedDate = DateTime.Today.AddDays(-24),
            Excerpt = "Cam kết minh bạch toàn bộ quy trình kiểm soát từ nguyên liệu đầu vào đến thành phẩm."
        },
        new()
        {
            Slug = "chuyen-doi-so-nha-may-corebiz-erp",
            Title = "Ứng dụng CoreBiz ERP giúp rút ngắn 30% thời gian điều độ sản xuất",
            Category = "Công nghệ",
            PublishedDate = DateTime.Today.AddDays(-40),
            Excerpt = "Số hóa đồng bộ từ đơn hàng, kho vận, sản xuất đến kế toán để kiểm soát tiến độ theo thời gian thực."
        }
    ];

    private readonly List<ContactInquiryDto> _inquiries = [];

    public Task<CompanyProfileDto> GetProfileAsync() => Task.FromResult(_profile);

    public Task<IReadOnlyList<FeaturedProductDto>> GetFeaturedProductsAsync()
        => Task.FromResult<IReadOnlyList<FeaturedProductDto>>(_products);

    public Task<IReadOnlyList<NewsPostDto>> GetNewsAsync()
        => Task.FromResult<IReadOnlyList<NewsPostDto>>(_news);

    public Task<ContactInquiryDto> SubmitInquiryAsync(ContactInquiryDto dto)
    {
        dto.SubmittedAt = DateTime.Now;
        _inquiries.Insert(0, dto);
        return Task.FromResult(dto);
    }

    public Task<IReadOnlyList<ContactInquiryDto>> GetInquiriesAsync()
        => Task.FromResult<IReadOnlyList<ContactInquiryDto>>(_inquiries.ToList());
}
