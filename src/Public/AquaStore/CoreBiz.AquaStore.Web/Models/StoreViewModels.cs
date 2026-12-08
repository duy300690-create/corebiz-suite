using CoreBiz.Shared.Contracts.AquaStore;

namespace CoreBiz.AquaStore.Web.Models;

public class HomeViewModel
{
    public List<AquaProductDto> BestSellers { get; set; } = [];
    public List<AquaProductDto> AllProducts { get; set; } = [];
    public List<AquaArticleDto> Articles { get; set; } = [];
}

public class CatalogViewModel
{
    public List<AquaProductDto> Products { get; set; } = [];
    public List<string> AllSpecies { get; set; } = [];
    public List<string> AllStages { get; set; } = [];
    public List<string> AllBrands { get; set; } = [];

    public string? Keyword { get; set; }
    public string? Category { get; set; }
    public string? Species { get; set; }
    public string? Stage { get; set; }
    public string? Brand { get; set; }
    public string? PriceRange { get; set; }
    public string Sort { get; set; } = "newest";
}

public class ProductDetailViewModel
{
    public AquaProductDto Product { get; set; } = new();
    public List<AquaProductDto> RelatedProducts { get; set; } = [];
}

public class CartCheckoutViewModel
{
    public List<CartItemDto> Items { get; set; } = [];
    public int TotalPacks => Items.Sum(x => x.Quantity);
    public decimal TotalKg => Items.Sum(x => x.TotalKg);
    public decimal TotalTons => Math.Round(TotalKg / 1000m, 3);
    public decimal TotalSavings => Items.Sum(x => x.Savings);
    public decimal GrandTotal => Items.Sum(x => x.LineTotal);
    public AquaOrderDto? CompletedOrder { get; set; }
}

public class LookupQuoteViewModel
{
    public string? SearchKeyword { get; set; }
    public List<AquaOrderDto> Orders { get; set; } = [];
    public WholesaleQuoteRequestDto QuoteForm { get; set; } = new();
    public WholesaleQuoteRequestDto? SubmittedQuote { get; set; }
}

