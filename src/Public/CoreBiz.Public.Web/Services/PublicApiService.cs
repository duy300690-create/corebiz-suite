using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Public;

namespace CoreBiz.Public.Web.Services;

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
        try
        {
            return await httpClient.GetFromJsonAsync<List<FeaturedProductDto>>("api/public/products")
                ?? FallbackProducts();
        }
        catch
        {
            return FallbackProducts();
        }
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

    private static List<FeaturedProductDto> FallbackProducts() =>
    [
        new() { Code = "CNC-5AX", Name = "Linh kiện Nhôm CNC 5 Trục", Category = "Cơ khí chính xác", Highlight = "Dung sai ±0.005mm • Chuẩn ISO 9001", Summary = "Gia công chi tiết máy độ chính xác cao cho ngành tự động hóa và robot công nghiệp.", Badge = "Bán chạy" },
        new() { Code = "CAB-IP65", Name = "Vỏ Tủ Điều Khiển Công Nghiệp", Category = "Tủ điện & Vỏ máy", Highlight = "Sơn tĩnh điện IP65 • Chống ăn mòn", Summary = "Thiết kế và sản xuất hàng loạt vỏ tủ điện theo bản vẽ kỹ thuật riêng của nhà máy.", Badge = "Chủ lực" },
        new() { Code = "STL-304", Name = "Khung Gá & Băng Tải Inox 304", Category = "Kết cấu thép", Highlight = "Chịu tải cao • Hàn TIG thẩm mỹ", Summary = "Hệ khung gá, bàn thao tác và dây chuyền lắp ráp đáp ứng tiêu chuẩn phòng sạch.", Badge = "Mới" },
        new() { Code = "OEM-PRO", Name = "Dịch Vụ Gia Công OEM Trọn Gói", Category = "Giải pháp sản xuất", Highlight = "Từ mẫu thử đến sản xuất hàng loạt", Summary = "Tư vấn tối ưu vật liệu và kiểm soát chất lượng 100% trước xuất xưởng.", Badge = "Trọn gói" }
    ];

    private static List<NewsPostDto> FallbackNews() =>
    [
        new() { Title = "CoreBiz đưa vào vận hành dây chuyền phay CNC 5 trục thế hệ mới", Category = "Tin doanh nghiệp", PublishedDate = DateTime.Today.AddDays(-10), Excerpt = "Nâng công suất gia công chính xác thêm 45%, rút ngắn thời gian giao hàng." },
        new() { Title = "Tái chứng nhận hệ thống quản lý chất lượng ISO 9001:2015", Category = "Chất lượng", PublishedDate = DateTime.Today.AddDays(-24), Excerpt = "Cam kết minh bạch toàn bộ quy trình kiểm soát từ đầu vào đến thành phẩm." },
        new() { Title = "Ứng dụng CoreBiz ERP giúp rút ngắn 30% thời gian điều độ sản xuất", Category = "Công nghệ", PublishedDate = DateTime.Today.AddDays(-40), Excerpt = "Số hóa đồng bộ từ đơn hàng, kho vận, sản xuất đến kế toán." }
    ];
}
