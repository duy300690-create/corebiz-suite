namespace CoreBiz.Shared.Contracts.Public;

public class CompanyProfileDto
{
    public string CompanyName { get; set; } = "CoreBiz AquaFeed";
    public string Slogan { get; set; } = "Dinh Dưỡng Chuẩn Mực — Nâng Tầm Năng Suất Vụ Nuôi Thủy Sản";
    public string SubHeadline { get; set; } = "Chuyên phân phối thức ăn tôm, thức ăn cá công nghệ cao và chế phẩm sinh học giúp tối ưu hệ số FCR, sạch nước ao nuôi và bứt phá lợi nhuận từng mùa vụ.";
    public int YearsExperience { get; set; } = 15;
    public int PartnerCount { get; set; } = 420;
    public double OnTimeRate { get; set; } = 99.6;
    public string Hotline { get; set; } = "1900 0000 (Demo)";
    public string Email { get; set; } = "lienhe@aquafeed-demo.example";
    public string Address { get; set; } = "Khu Công Nghiệp Mẫu, Tỉnh Demo, Việt Nam";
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
    public string ServiceInterest { get; set; } = "Thức ăn Tôm thẻ / Tôm sú";
    public string Message { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; } = DateTime.Now;
}
