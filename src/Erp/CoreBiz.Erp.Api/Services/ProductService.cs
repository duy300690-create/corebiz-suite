using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class ProductService(
    IAuditLogService auditLog,
    IProductionService productionService,
    ITradeDossierService tradeDossierService,
    IInvoiceService invoiceService) : IProductService
{
    private readonly object _sync = new();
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

    private int _nextCode = 5;

    public Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            return Task.FromResult<IReadOnlyList<ProductDto>>(_products.ToList());
        }
    }

    public Task<ProductDto?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            var item = _products.FirstOrDefault(p => p.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(item);
        }
    }

    public Task<ProductDto> CreateAsync(ProductDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(dto.Sku))
            {
                dto.Sku = $"SP-{_nextCode++:D3}";
            }

            _products.Insert(0, dto);
        }

        auditLog.Record("Admin", "Sản phẩm", "Thêm sản phẩm", $"{dto.Sku} - {dto.Name} (Giá bán: {dto.SalePrice:N0} đ)");
        return Task.FromResult(dto);
    }

    public Task<ProductDto?> UpdateAsync(string sku, ProductDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ProductDto? existing;
        lock (_sync)
        {
            existing = _products.FirstOrDefault(p => p.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<ProductDto?>(null);

            existing.Name = dto.Name;
            existing.Category = dto.Category;
            existing.Unit = dto.Unit;
            existing.CostPrice = dto.CostPrice;
            existing.SalePrice = dto.SalePrice;
            existing.MinStockLevel = dto.MinStockLevel;
            existing.IsActive = dto.IsActive;
            existing.Description = dto.Description;
        }

        auditLog.Record("Admin", "Sản phẩm", "Cập nhật sản phẩm", $"{existing.Sku} - {existing.Name}");
        return Task.FromResult<ProductDto?>(existing);
    }

    public async Task<bool> DeleteAsync(string sku, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ProductDto? existing;
        lock (_sync)
        {
            existing = _products.FirstOrDefault(p => p.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return false;

            _products.Remove(existing);
        }

        await productionService.DeleteByProductNameAsync(existing.Name, cancellationToken);
        await tradeDossierService.RemoveItemsBySkuAsync(existing.Sku, cancellationToken);
        await invoiceService.RemoveItemsBySkuAsync(existing.Sku, cancellationToken);

        auditLog.Record("Admin", "Sản phẩm", "Xóa sản phẩm", $"{existing.Sku} - {existing.Name}");
        return true;
    }

    public Task<int> ImportAsync(IReadOnlyList<ProductDto> items, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var importedCount = 0;
        lock (_sync)
        {
            foreach (var item in items)
            {
                if (string.IsNullOrWhiteSpace(item.Name)) continue;

                if (string.IsNullOrWhiteSpace(item.Sku))
                {
                    item.Sku = $"SP-{_nextCode++:D3}";
                }

                var existing = _products.FirstOrDefault(p => p.Sku.Equals(item.Sku, StringComparison.OrdinalIgnoreCase));
                if (existing is not null)
                {
                    existing.Name = item.Name;
                    existing.Category = item.Category;
                    existing.Unit = item.Unit;
                    existing.CostPrice = item.CostPrice;
                    existing.SalePrice = item.SalePrice;
                    existing.MinStockLevel = item.MinStockLevel;
                    existing.IsActive = item.IsActive;
                    existing.Description = item.Description;
                }
                else
                {
                    _products.Insert(0, item);
                }

                importedCount++;
            }
        }

        if (importedCount > 0)
        {
            auditLog.Record("Admin", "Sản phẩm", "Import CSV", $"Đã nhập/cập nhật {importedCount} sản phẩm từ file.");
        }

        return Task.FromResult(importedCount);
    }
}
