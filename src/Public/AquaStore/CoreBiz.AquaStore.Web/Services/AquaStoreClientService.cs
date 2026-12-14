using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.AquaStore;

namespace CoreBiz.AquaStore.Web.Services;

/// <summary>
/// Kết nối CoreBiz.AquaStore.Api (kèm dữ liệu mẫu dự phòng trong RAM để bấm F5 là chạy được ngay).
/// </summary>
public class AquaStoreClientService(HttpClient httpClient, ILogger<AquaStoreClientService> logger)
{
    private static readonly object _fallbackLock = new();
    private static readonly List<AquaOrderDto> _localOrders = [];
    private static readonly List<WholesaleQuoteRequestDto> _localQuotes = [];

    public async Task<List<AquaProductDto>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await httpClient.GetFromJsonAsync<List<AquaProductDto>>("api/aquastore/products", cancellationToken)
                ?? FallbackProducts();
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "AquaStore API không phản hồi khi tải danh sách sản phẩm, dùng dữ liệu dự phòng.");
            return FallbackProducts();
        }
    }

    public async Task<AquaProductDto?> GetProductByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var res = await httpClient.GetAsync($"api/aquastore/products/{id}", cancellationToken);
            if (res.IsSuccessStatusCode)
                return await res.Content.ReadFromJsonAsync<AquaProductDto>(cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "AquaStore API không phản hồi khi tải sản phẩm #{ProductId}, dùng dữ liệu dự phòng.", id);
        }

        return FallbackProducts().FirstOrDefault(p => p.Id == id);
    }

    public async Task<List<AquaArticleDto>> GetArticlesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await httpClient.GetFromJsonAsync<List<AquaArticleDto>>("api/aquastore/articles", cancellationToken)
                ?? FallbackArticles();
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "AquaStore API không phản hồi khi tải bài viết, dùng dữ liệu dự phòng.");
            return FallbackArticles();
        }
    }

    public async Task<AquaOrderDto> CreateOrderAsync(AquaOrderDto order, CancellationToken cancellationToken = default)
    {
        try
        {
            var res = await httpClient.PostAsJsonAsync("api/aquastore/orders", order, cancellationToken);
            if (res.IsSuccessStatusCode)
            {
                var created = await res.Content.ReadFromJsonAsync<AquaOrderDto>(cancellationToken);
                if (created is not null) return created;
            }
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "AquaStore API không phản hồi khi tạo đơn hàng, lưu tạm vào bộ nhớ cục bộ.");
        }

        lock (_fallbackLock)
        {
            order.OrderCode = $"ORD-2026-{_localOrders.Count + 101:D3}";
            order.CreatedAt = DateTime.Now;
            order.Status = "Đã tiếp nhận đơn hàng";
            _localOrders.Insert(0, order);
            return order;
        }
    }

    public async Task<List<AquaOrderDto>> SearchOrdersAsync(string? keyword, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = string.IsNullOrWhiteSpace(keyword)
                ? "api/aquastore/orders"
                : $"api/aquastore/orders?q={Uri.EscapeDataString(keyword.Trim())}";
            var list = await httpClient.GetFromJsonAsync<List<AquaOrderDto>>(url, cancellationToken);
            if (list is not null) return list;
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "AquaStore API không phản hồi khi tra cứu đơn hàng, tìm trong bộ nhớ cục bộ.");
        }

        lock (_fallbackLock)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return _localOrders.ToList();
            var q = keyword.Trim();
            return _localOrders.Where(o =>
                o.OrderCode.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                o.Phone.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                o.CustomerName.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }

    public async Task<WholesaleQuoteRequestDto> CreateQuoteAsync(WholesaleQuoteRequestDto quote, CancellationToken cancellationToken = default)
    {
        try
        {
            var res = await httpClient.PostAsJsonAsync("api/aquastore/quotes", quote, cancellationToken);
            if (res.IsSuccessStatusCode)
            {
                var created = await res.Content.ReadFromJsonAsync<WholesaleQuoteRequestDto>(cancellationToken);
                if (created is not null) return created;
            }
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "AquaStore API không phản hồi khi gửi yêu cầu báo giá, lưu tạm cục bộ.");
        }

        lock (_fallbackLock)
        {
            quote.QuoteCode = $"BG-2026-{_localQuotes.Count + 1:D3}";
            quote.CreatedAt = DateTime.Now;
            _localQuotes.Insert(0, quote);
            return quote;
        }
    }

    private static List<AquaProductDto> FallbackProducts() =>
    [
        new() { Id = 1, Code = "CP-9001-0", Name = "Thức Ăn Tôm Thẻ CP Blanca Số 0 (Ương Giống)", Category = "Thức ăn Tôm", Species = "Tôm thẻ", Stage = "Số 0 / Ương giống", Brand = "CP", ProteinPercent = 43, PelletSizeMm = "0.3 – 0.5 mm", PackSpec = "Bao 25kg", WeightKgPerPack = 25m, RetailPrice = 695_000m, WholesalePrice = 660_000m, DealerPrice = 625_000m, Badge = "Bán chạy", IsBestSeller = true, ImageUrl = "/images/prod-01-shrimp-post.jpg", ShortDesc = "Dạng mảnh siêu mịn giàu đạm thủy phân giúp tôm post bắt mồi nhanh." },
        new() { Id = 2, Code = "CP-9002-25", Name = "Thức Ăn Tôm Thẻ CP Blanca Số 2 Tăng Trọng", Category = "Thức ăn Tôm", Species = "Tôm thẻ", Stage = "Tăng trưởng", Brand = "CP", ProteinPercent = 42, PelletSizeMm = "1.2 – 1.5 mm", PackSpec = "Bao 25kg", WeightKgPerPack = 25m, RetailPrice = 645_000m, WholesalePrice = 612_000m, DealerPrice = 580_000m, Badge = "42% Đạm", IsBestSeller = true, ImageUrl = "/images/prod-02-shrimp-42.jpg", ShortDesc = "Bổ sung acid amin thiết yếu giúp tôm lột xác đồng đều, giảm FCR." },
        new() { Id = 3, Code = "GRO-VAN-40", Name = "Thức Ăn Tôm Sú Grobest Vannamei Pro 40%", Category = "Thức ăn Tôm", Species = "Tôm sú", Stage = "Vỗ béo", Brand = "Grobest", ProteinPercent = 40, PelletSizeMm = "1.8 – 2.2 mm", PackSpec = "Bao 25kg", WeightKgPerPack = 25m, RetailPrice = 630_000m, WholesalePrice = 598_000m, DealerPrice = 568_000m, Badge = "Chắc thịt", IsBestSeller = true, ImageUrl = "/images/prod-03-black-tiger.jpg", ShortDesc = "Độ bền viên trong nước > 3 giờ giúp tôm sú nặng ký và bóng vỏ." },
        new() { Id = 5, Code = "CAR-TRA-28", Name = "Thức Ăn Cá Tra Nổi Cargill AquaPlus 28% Đạm", Category = "Thức ăn Cá", Species = "Cá tra/basa", Stage = "Tăng trưởng", Brand = "Cargill", ProteinPercent = 28, PelletSizeMm = "3.0 – 5.0 mm", PackSpec = "Bao 25kg", WeightKgPerPack = 25m, RetailPrice = 345_000m, WholesalePrice = 328_000m, DealerPrice = 312_000m, Badge = "Bán chạy", IsBestSeller = true, ImageUrl = "/images/prod-05-pangasius.jpg", ShortDesc = "Viên nổi đều giúp cá tra tăng trọng nhanh, tỷ lệ thịt fillet trắng cao." },
        new() { Id = 7, Code = "CAR-RO-32", Name = "Thức Ăn Cá Rô Phi Đơn Tính Cargill 32% Đạm", Category = "Thức ăn Cá", Species = "Cá rô phi", Stage = "Tăng trưởng", Brand = "Cargill", ProteinPercent = 32, PelletSizeMm = "2.5 – 4.0 mm", PackSpec = "Bao 25kg", WeightKgPerPack = 25m, RetailPrice = 385_000m, WholesalePrice = 365_000m, DealerPrice = 348_000m, Badge = "32% Đạm", IsBestSeller = true, ImageUrl = "/images/prod-07-tilapia.jpg", ShortDesc = "Tối ưu cho cá rô phi nuôi lồng bè và ao đất mật độ cao." },
        new() { Id = 11, Code = "CP-MIN-20", Name = "Khoáng Tạt Đa Vi Lượng CP Aqua-Mineral", Category = "Khoáng & Dinh dưỡng bổ sung", Species = "Tôm thẻ", Stage = "Bổ sung", Brand = "CP", ProteinPercent = 0, PelletSizeMm = "Bột hòa tan", PackSpec = "Bao 20kg", WeightKgPerPack = 20m, RetailPrice = 320_000m, WholesalePrice = 300_000m, DealerPrice = 285_000m, Badge = "Khoáng tạt", IsBestSeller = true, ImageUrl = "/images/prod-11-mineral-pond.jpg", ShortDesc = "Bổ sung Ca, Mg, K giúp tôm cứng vỏ nhanh sau lột xác." }
    ];

    private static List<AquaArticleDto> FallbackArticles() =>
    [
        new() { Id = 1, Title = "5 nguyên tắc quản lý cho ăn giúp hạ FCR xuống dưới 1.15", Category = "Kỹ thuật nuôi Tôm", ReadTime = "4 phút đọc", ImageUrl = "/images/art-01-shrimp-pond.jpg", Summary = "Cách canh nhá/vó và điều chỉnh khẩu phần giúp tiết kiệm 12% tiền cám mỗi vụ.", Content = "Chia 4–5 cữ đều trong ngày, giảm cám khi trời mưa lớn và kiểm tra nhá sau 1.5 giờ." },
        new() { Id = 2, Title = "Quy trình chuyển cỡ viên cám Cá Tra từ ương giống đến về đích", Category = "Kỹ thuật nuôi Cá", ReadTime = "3 phút đọc", ImageUrl = "/images/art-02-fish-cage.jpg", Summary = "Hướng dẫn phối hợp viên nổi 0.8mm → 3mm → 6mm giúp cá đồng đều kích cỡ.", Content = "Giai đoạn cá hương dùng đạm 40%, giai đoạn tăng trưởng dùng đạm 28–30%." },
        new() { Id = 3, Title = "Cách bảo quản bao cám thủy sản giữ trọn mùi dẫn dụ & ngừa ẩm mốc", Category = "Quản lý Kho & Ao", ReadTime = "3 phút đọc", ImageUrl = "/images/art-03-feed-pellets.jpg", Summary = "Nguyên tắc xếp pallet cách tường 30cm và xuất kho theo hạn dùng FEFO.", Content = "Xếp pallet cao 15cm, không quá 10 bao/chồng và xuất lô sản xuất trước." }
    ];
}

