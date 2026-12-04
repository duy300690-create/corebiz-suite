using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class ProductService(IAuditLogService auditLog) : IProductService
{
    private readonly List<ProductDto> _products =
    [
        new()
        {
            Sku = "SP-CNC-001",
            Name = "Linh kiện nhôm CNC A1",
            Category = "Cơ khí chính xác",
            Unit = "Cái",
            CostPrice = 185_000,
            SalePrice = 290_000,
            MinStockLevel = 50,
            IsActive = true,
            Description = "Gia công phay 5 trục hợp kim nhôm 6061-T6"
        },
        new()
        {
            Sku = "SP-ELC-002",
            Name = "Vỏ tủ điều khiển công nghiệp B2",
            Category = "Tủ điện & Vỏ máy",
            Unit = "Bộ",
            CostPrice = 1_250_000,
            SalePrice = 1_950_000,
            MinStockLevel = 20,
            IsActive = true,
            Description = "Thép sơn tĩnh điện IP65, kích thước 600x800x250mm"
        },
        new()
        {
            Sku = "SP-RAW-003",
            Name = "Phôi nhôm hợp kim 6061 (Thanh 3m)",
            Category = "Nguyên vật liệu",
            Unit = "Thanh",
            CostPrice = 420_000,
            SalePrice = 520_000,
            MinStockLevel = 40,
            IsActive = true,
            Description = "Nguyên liệu đầu vào xưởng CNC"
        },
        new()
        {
            Sku = "SP-STL-004",
            Name = "Khung gá thép không gỉ C5",
            Category = "Kết cấu thép",
            Unit = "Cái",
            CostPrice = 740_000,
            SalePrice = 1_150_000,
            MinStockLevel = 15,
            IsActive = true,
            Description = "Inox 304 hàn TIG, đánh bóng công nghiệp"
        }
    ];

    public Task<IReadOnlyList<ProductDto>> GetAllAsync()
        => Task.FromResult<IReadOnlyList<ProductDto>>(_products.ToList());

    public Task<ProductDto> CreateAsync(ProductDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Sku))
        {
            dto.Sku = $"SP-{_products.Count + 1:D3}";
        }

        _products.Insert(0, dto);
        auditLog.Record("Admin", "Sản phẩm", "Thêm sản phẩm", $"{dto.Sku} - {dto.Name} (Giá bán: {dto.SalePrice:N0} đ)");
        return Task.FromResult(dto);
    }
}
