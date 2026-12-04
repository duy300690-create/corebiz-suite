namespace CoreBiz.Shared.Contracts.Public;

public class CompanyProfileDto
{
    public string CompanyName { get; set; } = "CoreBiz Industrial & Tech";
    public string Slogan { get; set; } = "Giải pháp Sản xuất Chính xác & Vận hành Doanh nghiệp Toàn diện";
    public string SubHeadline { get; set; } = "Đồng hành cùng hơn 350+ doanh nghiệp tối ưu chuỗi cung ứng, sản xuất tự động hóa và kiểm soát chất lượng chuẩn quốc tế.";
    public int YearsExperience { get; set; } = 12;
    public int PartnerCount { get; set; } = 350;
    public double OnTimeRate { get; set; } = 99.4;
    public string Hotline { get; set; } = "1900 6868";
    public string Email { get; set; } = "contact@corebiz.vn";
    public string Address { get; set; } = "KCN VSIP II, TP. Thủ Dầu Một, Bình Dương";
}

public class FeaturedProductDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Highlight { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Badge { get; set; } = "Chủ lực";
}

public class NewsPostDto
{
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; }
    public string Excerpt { get; set; } = string.Empty;
}

public class ContactInquiryDto
{
    public string FullName { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ServiceInterest { get; set; } = "Gia công cơ khí chính xác";
    public string Message { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; } = DateTime.Now;
}
