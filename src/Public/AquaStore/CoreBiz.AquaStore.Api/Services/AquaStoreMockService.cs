using CoreBiz.AquaStore.Api.Interfaces;
using CoreBiz.Shared.Contracts.AquaStore;

namespace CoreBiz.AquaStore.Api.Services;

/// <summary>
/// Kho dữ liệu mẫu In-Memory gồm 12 sản phẩm thức ăn thủy sản thực tế tại Việt Nam, bài viết kỹ thuật, đơn hàng & báo giá sỉ.
/// </summary>
public class AquaStoreMockService : IAquaStoreService
{
    private readonly object _sync = new();

    private readonly List<AquaProductDto> _products =
    [
        new()
        {
            Id = 1, Code = "CP-9001-0", Name = "Thức Ăn Tôm Thẻ CP Blanca Số 0 (Ương Giống)",
            Category = "Thức ăn Tôm", Species = "Tôm thẻ", Stage = "Số 0 / Ương giống", Brand = "CP",
            ProteinPercent = 43, MoistureMaxPercent = 11m, PelletSizeMm = "0.3 – 0.5 mm (Mảnh mịn)",
            PackSpec = "Bao 25kg", WeightKgPerPack = 25m, ShelfLifeDays = 90,
            RetailPrice = 695_000m, WholesalePrice = 660_000m, DealerPrice = 625_000m,
            Badge = "Bán chạy", IsBestSeller = true, ImageUrl = "/images/prod-01-shrimp-post.jpg",
            ShortDesc = "Dạng mảnh siêu mịn giàu đạm thủy phân & dầu gan mực giúp tôm post bắt mồi nhanh, tỷ lệ sống > 90%.",
            UsageNote = "Cho ăn 5–6 cữ/ngày trong 15 ngày đầu sau thả giống.",
            FeedingGuides =
            [
                new() { WeightRange = "Post 12 – 0.5g", FeedRatePercent = "10% – 12%", MealsPerDay = "5 – 6 cữ", PelletNote = "Mảnh 0.3mm" },
                new() { WeightRange = "0.5g – 1.5g", FeedRatePercent = "8% – 10%", MealsPerDay = "5 cữ", PelletNote = "Mảnh 0.5mm" }
            ]
        },
        new()
        {
            Id = 2, Code = "CP-9002-25", Name = "Thức Ăn Tôm Thẻ CP Blanca Số 2 Tăng Trọng",
            Category = "Thức ăn Tôm", Species = "Tôm thẻ", Stage = "Tăng trưởng", Brand = "CP",
            ProteinPercent = 42, MoistureMaxPercent = 11m, PelletSizeMm = "1.2 – 1.5 mm",
            PackSpec = "Bao 25kg", WeightKgPerPack = 25m, ShelfLifeDays = 90,
            RetailPrice = 645_000m, WholesalePrice = 612_000m, DealerPrice = 580_000m,
            Badge = "42% Đạm", IsBestSeller = true, ImageUrl = "/images/prod-02-shrimp-42.jpg",
            ShortDesc = "Bổ sung acid amin thiết yếu và vitamin C ổn định giúp tôm lột xác đồng đều, FCR chỉ 1.05–1.15.",
            UsageNote = "Kiểm tra nhá/vó sau 1.5 giờ cho ăn để điều chỉnh lượng cám.",
            FeedingGuides =
            [
                new() { WeightRange = "2g – 5g", FeedRatePercent = "5.5% – 7%", MealsPerDay = "4 cữ", PelletNote = "Viên 1.2mm" },
                new() { WeightRange = "5g – 10g", FeedRatePercent = "4.0% – 5.5%", MealsPerDay = "4 cữ", PelletNote = "Viên 1.5mm" }
            ]
        },
        new()
        {
            Id = 3, Code = "GRO-VAN-40", Name = "Thức Ăn Tôm Sú Grobest Vannamei Pro 40%",
            Category = "Thức ăn Tôm", Species = "Tôm sú", Stage = "Vỗ béo", Brand = "Grobest",
            ProteinPercent = 40, MoistureMaxPercent = 11m, PelletSizeMm = "1.8 – 2.2 mm",
            PackSpec = "Bao 25kg", WeightKgPerPack = 25m, ShelfLifeDays = 90,
            RetailPrice = 630_000m, WholesalePrice = 598_000m, DealerPrice = 568_000m,
            Badge = "Chắc thịt", IsBestSeller = true, ImageUrl = "/images/prod-03-black-tiger.jpg",
            ShortDesc = "Độ bền viên trong nước > 3 giờ, hạn chế rã cám gây thối đáy, giúp tôm sú nặng ký và bóng vỏ.",
            UsageNote = "Phù hợp giai đoạn thúc size 30–40 con/kg trước thu hoạch.",
            FeedingGuides =
            [
                new() { WeightRange = "10g – 20g", FeedRatePercent = "3.0% – 3.8%", MealsPerDay = "4 cữ", PelletNote = "Viên 1.8mm" },
                new() { WeightRange = "> 20g", FeedRatePercent = "2.2% – 2.8%", MealsPerDay = "3 – 4 cữ", PelletNote = "Viên 2.2mm" }
            ]
        },
        new()
        {
            Id = 4, Code = "UNI-PRO-41", Name = "Thức Ăn Tôm Sú Uni-President Hi-Protein 41%",
            Category = "Thức ăn Tôm", Species = "Tôm sú", Stage = "Tăng trưởng", Brand = "Uni-President",
            ProteinPercent = 41, MoistureMaxPercent = 11m, PelletSizeMm = "1.4 – 1.8 mm",
            PackSpec = "Bao 25kg", WeightKgPerPack = 25m, ShelfLifeDays = 90,
            RetailPrice = 655_000m, WholesalePrice = 622_000m, DealerPrice = 590_000m,
            Badge = "41% Đạm", IsBestSeller = false, ImageUrl = "/images/prod-04-shrimp-harvest.jpg",
            ShortDesc = "Hàm lượng bột cá biển chọn lọc cao, kích thích tôm sú ăn mạnh kể cả khi thời tiết mưa nắng thất thường.",
            UsageNote = "Kết hợp men tiêu hóa ở cữ sáng để tối ưu hấp thu.",
            FeedingGuides =
            [
                new() { WeightRange = "3g – 8g", FeedRatePercent = "4.5% – 6.0%", MealsPerDay = "4 cữ", PelletNote = "Viên 1.4mm" },
                new() { WeightRange = "8g – 18g", FeedRatePercent = "3.2% – 4.2%", MealsPerDay = "4 cữ", PelletNote = "Viên 1.8mm" }
            ]
        },
        new()
        {
            Id = 5, Code = "CAR-TRA-28", Name = "Thức Ăn Cá Tra Nổi Cargill AquaPlus 28% Đạm",
            Category = "Thức ăn Cá", Species = "Cá tra/basa", Stage = "Tăng trưởng", Brand = "Cargill",
            ProteinPercent = 28, MoistureMaxPercent = 11.5m, PelletSizeMm = "3.0 – 5.0 mm (Viên nổi)",
            PackSpec = "Bao 25kg", WeightKgPerPack = 25m, ShelfLifeDays = 120,
            RetailPrice = 345_000m, WholesalePrice = 328_000m, DealerPrice = 312_000m,
            Badge = "Bán chạy", IsBestSeller = true, ImageUrl = "/images/prod-05-pangasius.jpg",
            ShortDesc = "Viên nổi đều, không bụi, giúp cá tra tăng trọng nhanh, tỷ lệ thịt fillet trắng cao và ít mỡ bụng.",
            UsageNote = "Rải đều mặt ao từ từ để cá ăn hết trong vòng 15–20 phút.",
            FeedingGuides =
            [
                new() { WeightRange = "50g – 250g", FeedRatePercent = "3.5% – 4.5%", MealsPerDay = "2 cữ", PelletNote = "Viên 3mm" },
                new() { WeightRange = "250g – 600g", FeedRatePercent = "2.2% – 3.0%", MealsPerDay = "2 cữ", PelletNote = "Viên 5mm" }
            ]
        },
        new()
        {
            Id = 6, Code = "DEH-TRA-30", Name = "Thức Ăn Cá Tra Về Đích De Heus 30% Đạm",
            Category = "Thức ăn Cá", Species = "Cá tra/basa", Stage = "Vỗ béo", Brand = "De Heus",
            ProteinPercent = 30, MoistureMaxPercent = 11.5m, PelletSizeMm = "6.0 – 8.0 mm (Viên nổi)",
            PackSpec = "Bao 25kg", WeightKgPerPack = 25m, ShelfLifeDays = 120,
            RetailPrice = 360_000m, WholesalePrice = 342_000m, DealerPrice = 325_000m,
            Badge = "30% Đạm", IsBestSeller = false, ImageUrl = "/images/prod-06-pangasius-finisher.jpg",
            ShortDesc = "Cân bằng năng lượng & đạm tiêu hóa cho cá tra giai đoạn 600g–1.2kg, chắc thịt, đạt chuẩn xuất khẩu.",
            UsageNote = "Ngừng cho ăn 24–48 giờ trước khi kéo lưới thu hoạch.",
            FeedingGuides =
            [
                new() { WeightRange = "600g – 1.2kg", FeedRatePercent = "1.5% – 2.2%", MealsPerDay = "1 – 2 cữ", PelletNote = "Viên 6–8mm" }
            ]
        },
        new()
        {
            Id = 7, Code = "CAR-RO-32", Name = "Thức Ăn Cá Rô Phi Đơn Tính Cargill 32% Đạm",
            Category = "Thức ăn Cá", Species = "Cá rô phi", Stage = "Tăng trưởng", Brand = "Cargill",
            ProteinPercent = 32, MoistureMaxPercent = 11m, PelletSizeMm = "2.5 – 4.0 mm (Viên nổi)",
            PackSpec = "Bao 25kg", WeightKgPerPack = 25m, ShelfLifeDays = 120,
            RetailPrice = 385_000m, WholesalePrice = 365_000m, DealerPrice = 348_000m,
            Badge = "32% Đạm", IsBestSeller = true, ImageUrl = "/images/prod-07-tilapia.jpg",
            ShortDesc = "Tối ưu cho cá rô phi nuôi lồng bè và ao đất mật độ cao, tỷ lệ đồng đều cỡ thu hoạch vượt trội.",
            UsageNote = "Cho ăn vào lúc trời mát sáng sớm và chiều tối.",
            FeedingGuides =
            [
                new() { WeightRange = "30g – 150g", FeedRatePercent = "4.0% – 5.0%", MealsPerDay = "3 cữ", PelletNote = "Viên 2.5mm" },
                new() { WeightRange = "150g – 500g", FeedRatePercent = "2.5% – 3.5%", MealsPerDay = "2 cữ", PelletNote = "Viên 4.0mm" }
            ]
        },
        new()
        {
            Id = 8, Code = "UNI-BIEN-42", Name = "Thức Ăn Cá Biển & Cá Chẽm Uni-President 42%",
            Category = "Thức ăn Cá", Species = "Cá biển", Stage = "Tăng trưởng", Brand = "Uni-President",
            ProteinPercent = 42, MoistureMaxPercent = 10.5m, PelletSizeMm = "3.0 – 5.0 mm (Chìm chậm)",
            PackSpec = "Bao 20kg", WeightKgPerPack = 20m, ShelfLifeDays = 120,
            RetailPrice = 670_000m, WholesalePrice = 636_000m, DealerPrice = 602_000m,
            Badge = "Cá Biển", IsBestSeller = false, ImageUrl = "/images/prod-08-seabass.jpg",
            ShortDesc = "Dành cho cá chẽm, cá bớp, cá mú nuôi lồng biển; giàu dầu cá biển tự nhiên giúp cá tăng trưởng vượt trội.",
            UsageNote = "Viên chìm chậm phù hợp tập tính đớp mồi tầng giữa của cá biển.",
            FeedingGuides =
            [
                new() { WeightRange = "100g – 400g", FeedRatePercent = "3.0% – 4.0%", MealsPerDay = "2 cữ", PelletNote = "Viên 3–4mm" },
                new() { WeightRange = "> 400g", FeedRatePercent = "1.8% – 2.5%", MealsPerDay = "1 – 2 cữ", PelletNote = "Viên 5mm" }
            ]
        },
        new()
        {
            Id = 9, Code = "DEH-GIONG-40", Name = "Thức Ăn Cá Hương / Cá Giống De Heus 40% Đạm",
            Category = "Thức ăn Cá", Species = "Cá tra/basa", Stage = "Số 0 / Ương giống", Brand = "De Heus",
            ProteinPercent = 40, MoistureMaxPercent = 11m, PelletSizeMm = "0.8 – 1.5 mm (Viên nổi siêu nhỏ)",
            PackSpec = "Bao 25kg", WeightKgPerPack = 25m, ShelfLifeDays = 120,
            RetailPrice = 490_000m, WholesalePrice = 465_000m, DealerPrice = 440_000m,
            Badge = "Ương giống", IsBestSeller = false, ImageUrl = "/images/prod-09-hatchery.jpg",
            ShortDesc = "Viên nổi siêu nhỏ dễ tiêu hóa giúp cá hương/cá giống phát triển khung xương nhanh, đồng đều đàn.",
            UsageNote = "Áp dụng cho giai đoạn cá từ 5g đến 50g/con.",
            FeedingGuides =
            [
                new() { WeightRange = "5g – 20g", FeedRatePercent = "6% – 8%", MealsPerDay = "3 – 4 cữ", PelletNote = "Viên 0.8mm" },
                new() { WeightRange = "20g – 50g", FeedRatePercent = "4.5% – 6%", MealsPerDay = "3 cữ", PelletNote = "Viên 1.5mm" }
            ]
        },
        new()
        {
            Id = 10, Code = "GRO-CUA-38", Name = "Thức Ăn Cua Biển & Tôm Càng Xanh Grobest 38%",
            Category = "Thức ăn Tôm", Species = "Cua", Stage = "Vỗ béo", Brand = "Grobest",
            ProteinPercent = 38, MoistureMaxPercent = 11m, PelletSizeMm = "2.2 – 2.5 mm (Viên chìm)",
            PackSpec = "Bao 25kg", WeightKgPerPack = 25m, ShelfLifeDays = 90,
            RetailPrice = 575_000m, WholesalePrice = 545_000m, DealerPrice = 518_000m,
            Badge = "Chuyên Cua", IsBestSeller = false, ImageUrl = "/images/prod-10-mudcrab.jpg",
            ShortDesc = "Tăng cường canxi và chất dẫn dụ hải sản giúp cua biển, tôm càng xanh chắc gạch, hạn chế ăn thịt lẫn nhau.",
            UsageNote = "Rải đều quanh bờ ao vào buổi chiều mát.",
            FeedingGuides =
            [
                new() { WeightRange = "30g – 100g", FeedRatePercent = "3.5% – 4.5%", MealsPerDay = "2 cữ", PelletNote = "Viên 2.2mm" },
                new() { WeightRange = "> 100g", FeedRatePercent = "2.0% – 3.0%", MealsPerDay = "2 cữ", PelletNote = "Viên 2.5mm" }
            ]
        },
        new()
        {
            Id = 11, Code = "CP-MIN-20", Name = "Khoáng Tạt Đa Vi Lượng CP Aqua-Mineral",
            Category = "Khoáng & Dinh dưỡng bổ sung", Species = "Tôm thẻ", Stage = "Bổ sung", Brand = "CP",
            ProteinPercent = 0, MoistureMaxPercent = 8m, PelletSizeMm = "Bột hòa tan 100%",
            PackSpec = "Bao 20kg", WeightKgPerPack = 20m, ShelfLifeDays = 365,
            RetailPrice = 320_000m, WholesalePrice = 300_000m, DealerPrice = 285_000m,
            Badge = "Khoáng tạt", IsBestSeller = true, ImageUrl = "/images/prod-11-mineral-pond.jpg",
            ShortDesc = "Bổ sung Ca, Mg, K cân bằng ion nước ao, giúp tôm cứng vỏ nhanh trong 6 giờ sau lột xác, ngừa cong thân đục cơ.",
            UsageNote = "Tạt 1–2 kg / 1.000 m³ nước vào buổi tối khi tôm lột rộ.",
            FeedingGuides =
            [
                new() { WeightRange = "Định kỳ 5–7 ngày", FeedRatePercent = "1.5 kg / 1.000 m³", MealsPerDay = "Buổi tối", PelletNote = "Hòa tan tạt đều" }
            ]
        },
        new()
        {
            Id = 12, Code = "GRO-BIO-10", Name = "Men Vi Sinh Đáy Ao & Tiêu Hóa Grobest Bio-Clean",
            Category = "Khoáng & Dinh dưỡng bổ sung", Species = "Tôm sú", Stage = "Bổ sung", Brand = "Grobest",
            ProteinPercent = 0, MoistureMaxPercent = 8m, PelletSizeMm = "Bột hoạt hóa cao",
            PackSpec = "Xô 10kg", WeightKgPerPack = 10m, ShelfLifeDays = 540,
            RetailPrice = 790_000m, WholesalePrice = 750_000m, DealerPrice = 710_000m,
            Badge = "Vi sinh", IsBestSeller = false, ImageUrl = "/images/prod-12-pellets-bio.jpg",
            ShortDesc = "Chủng Bacillus mật độ ≥ 10⁹ CFU/g phân hủy nhanh bùn bã hữu cơ, cắt tảo độc và giảm khí độc NH3/H2S.",
            UsageNote = "Sục khí với mật rỉ đường 4 giờ trước khi tạt xuống ao vào 9h sáng.",
            FeedingGuides =
            [
                new() { WeightRange = "Xử lý đáy định kỳ", FeedRatePercent = "200g / 1.000 m³", MealsPerDay = "5 ngày/lần", PelletNote = "Tạt 9h sáng" }
            ]
        }
    ];

    private readonly List<AquaArticleDto> _articles =
    [
        new()
        {
            Id = 1, Title = "5 nguyên tắc quản lý cho ăn giúp hạ FCR xuống dưới 1.15",
            Category = "Kỹ thuật nuôi Tôm", ReadTime = "4 phút đọc", ImageUrl = "/images/art-01-shrimp-pond.jpg",
            Summary = "Cách canh nhá/vó, điều chỉnh khẩu phần theo nhiệt độ nước và chu kỳ lột xác để tiết kiệm 12% tiền cám mỗi vụ.",
            Content = "Để hạ hệ số chuyển đổi thức ăn (FCR), trại nuôi cần: (1) Chia 4–5 cữ đều trong ngày; (2) Giảm 20–30% lượng cám khi trời mưa lớn hoặc tôm lột đồng loạt; (3) Chuyển đổi cỡ viên đúng trọng lượng; (4) Kiểm tra nhá sau 1.5 giờ cho ăn; (5) Bổ sung men tiêu hóa giúp hấp thu triệt để."
        },
        new()
        {
            Id = 2, Title = "Quy trình chuyển cỡ viên cám Cá Tra từ ương giống đến về đích",
            Category = "Kỹ thuật nuôi Cá", ReadTime = "3 phút đọc", ImageUrl = "/images/art-02-fish-cage.jpg",
            Summary = "Hướng dẫn phối hợp viên nổi 0.8mm → 3mm → 6mm giúp đàn cá đồng đều kích cỡ, gan khỏe và giảm mỡ bụng.",
            Content = "Giai đoạn cá hương (5–50g) cần đạm cao 38–40% và viên nhỏ 0.8–1.5mm. Khi cá đạt 250g chuyển sang cám tăng trưởng 28–30% đạm (viên 4–5mm) và rải chậm đều mặt ao để cá yếu vẫn ăn kịp."
        },
        new()
        {
            Id = 3, Title = "Cách bảo quản bao cám thủy sản giữ trọn mùi dẫn dụ & ngừa ẩm mốc",
            Category = "Quản lý Kho & Ao", ReadTime = "3 phút đọc", ImageUrl = "/images/art-03-feed-pellets.jpg",
            Summary = "Nguyên tắc xếp pallet cách tường 30cm, xuất kho theo hạn dùng FEFO để đảm bảo cám luôn tươi mới khi tới ao.",
            Content = "Kho chứa thức ăn thủy sản cần đặt trên pallet gỗ/nhựa cao tối thiểu 15cm, xếp tối đa 8–10 bao/chồng, luôn ưu tiên xuất lô sản xuất trước (FEFO) để không bị oxy hóa dầu cá trong cám."
        }
    ];

    private readonly List<AquaOrderDto> _orders =
    [
        new()
        {
            OrderCode = "ORD-2026-001", CreatedAt = DateTime.Now.AddDays(-2),
            CustomerName = "Trang trại Tôm Minh Phát (Demo)", Phone = "0900 111 222",
            DeliveryAddress = "Ấp Tân Hòa, Xã Mỹ An (Khu vực Demo)", PaymentMethod = "Đề nghị công nợ theo vụ cho đại lý/hộ nuôi",
            Status = "Đang giao tận ao",
            Items =
            [
                new() { ProductId = 2, Code = "CP-9002-25", Name = "Thức Ăn Tôm Thẻ CP Blanca Số 2 Tăng Trọng", Brand = "CP", PackSpec = "Bao 25kg", WeightKgPerPack = 25m, Quantity = 60, RetailPrice = 645_000m, WholesalePrice = 612_000m, DealerPrice = 580_000m }
            ]
        },
        new()
        {
            OrderCode = "ORD-2026-002", CreatedAt = DateTime.Now.AddDays(-1),
            CustomerName = "Hộ nuôi Cá Tra Hưng Thịnh (Demo)", Phone = "0900 333 444",
            DeliveryAddress = "Tuyến Sông Tiền (Khu vực Demo)", PaymentMethod = "Chuyển khoản ngân hàng",
            Status = "Hoàn tất giao hàng",
            Items =
            [
                new() { ProductId = 5, Code = "CAR-TRA-28", Name = "Thức Ăn Cá Tra Nổi Cargill AquaPlus 28% Đạm", Brand = "Cargill", PackSpec = "Bao 25kg", WeightKgPerPack = 25m, Quantity = 40, RetailPrice = 345_000m, WholesalePrice = 328_000m, DealerPrice = 312_000m }
            ]
        }
    ];

    private readonly List<WholesaleQuoteRequestDto> _quotes = [];

    public Task<IReadOnlyList<AquaProductDto>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync) { return Task.FromResult<IReadOnlyList<AquaProductDto>>(_products.ToList()); }
    }

    public Task<AquaProductDto?> GetProductByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync) { return Task.FromResult(_products.FirstOrDefault(p => p.Id == id)); }
    }

    public Task<IReadOnlyList<AquaArticleDto>> GetArticlesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync) { return Task.FromResult<IReadOnlyList<AquaArticleDto>>(_articles.ToList()); }
    }

    public Task<AquaOrderDto> CreateOrderAsync(AquaOrderDto order, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (order.Items.Count == 0)
            {
                throw new InvalidOperationException("Đơn hàng phải có ít nhất một sản phẩm.");
            }

            foreach (var item in order.Items)
            {
                if (!_products.Any(p => p.Id == item.ProductId))
                {
                    throw new KeyNotFoundException($"Không tìm thấy sản phẩm có mã #{item.ProductId} trong danh mục.");
                }
            }

            order.OrderCode = $"ORD-2026-{_orders.Count + 1:D3}";
            order.CreatedAt = DateTime.Now;
            order.Status = "Đã tiếp nhận đơn hàng";
            _orders.Insert(0, order);
            return Task.FromResult(order);
        }
    }

    public Task<IReadOnlyList<AquaOrderDto>> SearchOrdersAsync(string? keyword, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return Task.FromResult<IReadOnlyList<AquaOrderDto>>(_orders.ToList());

            var q = keyword.Trim();
            var matched = _orders.Where(o =>
                o.OrderCode.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                o.Phone.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                o.CustomerName.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
            return Task.FromResult<IReadOnlyList<AquaOrderDto>>(matched);
        }
    }

    public Task<WholesaleQuoteRequestDto> CreateQuoteAsync(WholesaleQuoteRequestDto quote, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            quote.QuoteCode = $"BG-2026-{_quotes.Count + 1:D3}";
            quote.CreatedAt = DateTime.Now;
            _quotes.Insert(0, quote);
            return Task.FromResult(quote);
        }
    }

    public Task<IReadOnlyList<WholesaleQuoteRequestDto>> GetQuotesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync) { return Task.FromResult<IReadOnlyList<WholesaleQuoteRequestDto>>(_quotes.ToList()); }
    }
}

