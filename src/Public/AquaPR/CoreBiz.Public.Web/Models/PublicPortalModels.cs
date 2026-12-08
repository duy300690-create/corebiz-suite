using CoreBiz.Shared.Contracts.Public;

namespace CoreBiz.Public.Web.Models;

/// <summary>
/// Mô hình chi tiết sản phẩm mở rộng từ FeaturedProductDto để phục vụ trang danh mục, chi tiết và thông số kỹ thuật.
/// </summary>
public class ProductDetailViewModel
{
    public FeaturedProductDto Product { get; set; } = new();
    public string ImageUrl { get; set; } = "/images/prod-cnc-5ax.jpg";
    public string MaterialKey { get; set; } = string.Empty;
    public string ToleranceKey { get; set; } = string.Empty;
    public string LeadTimeKey { get; set; } = string.Empty;
    public string MoqKey { get; set; } = string.Empty;
    public string StandardKey { get; set; } = string.Empty;
    public List<ProductSpecRow> Specs { get; set; } = [];
    public List<string> ApplicationKeys { get; set; } = [];
}

public class ProductSpecRow
{
    public string LabelKey { get; set; } = string.Empty;
    public string ValueKey { get; set; } = string.Empty;
}

/// <summary>
/// Mô hình bài viết tin tức mở rộng phục vụ trang Tin tức & Đọc chi tiết.
/// </summary>
public class NewsArticleViewModel
{
    public NewsPostDto Post { get; set; } = new();
    public string ImageUrl { get; set; } = "/images/hero-factory.jpg";
    public int ReadMinutes { get; set; } = 3;
    public string BodyKey { get; set; } = string.Empty;
}

public class MilestoneItem
{
    public string Year { get; set; } = string.Empty;
    public string TitleKey { get; set; } = string.Empty;
    public string DescKey { get; set; } = string.Empty;
    public string TagKey { get; set; } = string.Empty;
}

public class EquipmentItem
{
    public string Code { get; set; } = string.Empty;
    public string NameKey { get; set; } = string.Empty;
    public string OriginKey { get; set; } = string.Empty;
    public string CapacityKey { get; set; } = string.Empty;
    public string PrecisionKey { get; set; } = string.Empty;
    public string StatusKey { get; set; } = string.Empty;
}

public class FaqItem
{
    public string Id { get; set; } = string.Empty;
    public string QuestionKey { get; set; } = string.Empty;
    public string AnswerKey { get; set; } = string.Empty;
}
