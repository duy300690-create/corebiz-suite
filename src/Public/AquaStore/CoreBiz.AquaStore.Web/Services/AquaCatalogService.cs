using CoreBiz.AquaStore.Web.Models;

namespace CoreBiz.AquaStore.Web.Services;

public interface IAquaCatalogService
{
    Task<CatalogViewModel> GetCatalogAsync(
        string? keyword,
        string? category,
        string? species,
        string? stage,
        string? brand,
        string? priceRange,
        string sort = "newest",
        CancellationToken cancellationToken = default);

    Task<ProductDetailViewModel?> GetProductDetailAsync(int id, CancellationToken cancellationToken = default);
}

public class AquaCatalogService(AquaStoreClientService storeApi) : IAquaCatalogService
{
    public async Task<CatalogViewModel> GetCatalogAsync(
        string? keyword,
        string? category,
        string? species,
        string? stage,
        string? brand,
        string? priceRange,
        string sort = "newest",
        CancellationToken cancellationToken = default)
    {
        var all = await storeApi.GetProductsAsync(cancellationToken);
        var query = all.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var q = keyword.Trim();
            query = query.Where(p =>
                p.Code.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.Brand.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.Species.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.ShortDesc.Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(species))
            query = query.Where(p => p.Species.Equals(species, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(stage))
            query = query.Where(p => p.Stage.Equals(stage, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(brand))
            query = query.Where(p => p.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(priceRange))
        {
            query = priceRange switch
            {
                "under400" => query.Where(p => p.RetailPrice < 400_000m),
                "400to600" => query.Where(p => p.RetailPrice >= 400_000m && p.RetailPrice <= 600_000m),
                "over600" => query.Where(p => p.RetailPrice > 600_000m),
                _ => query
            };
        }

        query = sort switch
        {
            "price_asc" => query.OrderBy(p => p.RetailPrice),
            "price_desc" => query.OrderByDescending(p => p.RetailPrice),
            "protein_desc" => query.OrderByDescending(p => p.ProteinPercent),
            _ => query.OrderBy(p => p.Id)
        };

        return new CatalogViewModel
        {
            Products = query.ToList(),
            AllSpecies = all.Select(p => p.Species).Distinct().OrderBy(x => x).ToList(),
            AllStages = all.Select(p => p.Stage).Distinct().ToList(),
            AllBrands = all.Select(p => p.Brand).Distinct().OrderBy(x => x).ToList(),
            Keyword = keyword,
            Category = category,
            Species = species,
            Stage = stage,
            Brand = brand,
            PriceRange = priceRange,
            Sort = sort
        };
    }

    public async Task<ProductDetailViewModel?> GetProductDetailAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await storeApi.GetProductByIdAsync(id, cancellationToken);
        if (product is null) return null;

        var all = await storeApi.GetProductsAsync(cancellationToken);
        var related = all
            .Where(p => p.Id != id && (p.Category == product.Category || p.Species == product.Species))
            .Take(4)
            .ToList();

        return new ProductDetailViewModel
        {
            Product = product,
            RelatedProducts = related
        };
    }
}
