using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class PurchasingService(IAuditLogService auditLog, ITradeDossierService tradeDossierService) : IPurchasingService
{
    private readonly object _sync = new();
    private readonly List<SupplierDto> _suppliers =
    [
        new()
        {
            SupplierCode = "NCC-001",
            Name = "Công ty Kim loại Nhôm Việt",
            Category = "Phôi nhôm & Hợp kim",
            Phone = "02743888999",
            Email = "sales@nhomviet.vn",
            Rating = "A+"
        },
        new()
        {
            SupplierCode = "NCC-002",
            Name = "Tập đoàn Thép Đông Á",
            Category = "Thép tấm & Inox",
            Phone = "02837776666",
            Email = "b2b@thepdonga.vn",
            Rating = "A"
        }
    ];

    private readonly List<PurchaseOrderDto> _orders =
    [
        new()
        {
            PoCode = "PO-2026-001",
            SupplierName = "Công ty Kim loại Nhôm Việt",
            MaterialSummary = "Phôi nhôm 6061 (100 thanh 3m)",
            OrderDate = DateTime.Today.AddDays(-2),
            ExpectedDate = DateTime.Today.AddDays(3),
            TotalAmount = 42_000_000,
            Status = "Đã duyệt"
        },
        new()
        {
            PoCode = "PO-2026-002",
            SupplierName = "Tập đoàn Thép Đông Á",
            MaterialSummary = "Tấm Inox 304 dày 2mm (50 tấm)",
            OrderDate = DateTime.Today,
            ExpectedDate = DateTime.Today.AddDays(5),
            TotalAmount = 64_500_000,
            Status = "Chờ duyệt"
        }
    ];

    private int _nextSupplierNumber = 3;
    private int _nextPoNumber = 3;

    public Task<IReadOnlyList<SupplierDto>> GetSuppliersAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            return Task.FromResult<IReadOnlyList<SupplierDto>>(_suppliers.ToList());
        }
    }

    public Task<SupplierDto> CreateSupplierAsync(SupplierDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(dto.SupplierCode))
            {
                dto.SupplierCode = $"NCC-{_nextSupplierNumber++:D3}";
            }

            _suppliers.Insert(0, dto);
        }

        auditLog.Record("Mua hàng", "Nhà cung cấp", "Thêm NCC", $"{dto.SupplierCode} - {dto.Name}");
        return Task.FromResult(dto);
    }

    public Task<SupplierDto?> UpdateSupplierAsync(string supplierCode, SupplierDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        SupplierDto? existing;
        lock (_sync)
        {
            existing = _suppliers.FirstOrDefault(s => s.SupplierCode.Equals(supplierCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<SupplierDto?>(null);

            existing.Name = dto.Name;
            existing.Category = dto.Category;
            existing.Phone = dto.Phone;
            existing.Email = dto.Email;
            existing.Rating = dto.Rating;
        }

        auditLog.Record("Mua hàng", "Nhà cung cấp", "Sửa NCC", $"{existing.SupplierCode} - {existing.Name}");
        return Task.FromResult<SupplierDto?>(existing);
    }

    public async Task<bool> DeleteSupplierAsync(string supplierCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        SupplierDto? existing;
        int removedOrders;
        lock (_sync)
        {
            existing = _suppliers.FirstOrDefault(s => s.SupplierCode.Equals(supplierCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return false;

            _suppliers.Remove(existing);
            removedOrders = _orders.RemoveAll(o => o.SupplierName.Equals(existing.Name, StringComparison.OrdinalIgnoreCase));
        }

        await tradeDossierService.DeleteByPartnerAsync(existing.SupplierCode, existing.Name, cancellationToken);
        auditLog.Record("Mua hàng", "Nhà cung cấp", "Xóa NCC", $"{existing.SupplierCode} - {existing.Name} (đã xóa đồng bộ {removedOrders} PO)");
        return true;
    }

    public Task<IReadOnlyList<PurchaseOrderDto>> GetOrdersAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            return Task.FromResult<IReadOnlyList<PurchaseOrderDto>>(_orders.ToList());
        }
    }

    public Task<PurchaseOrderDto> CreateOrderAsync(PurchaseOrderDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(dto.PoCode))
            {
                dto.PoCode = $"PO-2026-{_nextPoNumber++:D3}";
            }

            _orders.Insert(0, dto);
        }

        auditLog.Record("Mua hàng", "Mua hàng", "Tạo đơn mua hàng", $"{dto.PoCode}: {dto.SupplierName} - {dto.TotalAmount:N0} đ");
        return Task.FromResult(dto);
    }

    public Task<PurchaseOrderDto?> UpdateOrderAsync(string poCode, PurchaseOrderDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        PurchaseOrderDto? existing;
        lock (_sync)
        {
            existing = _orders.FirstOrDefault(o => o.PoCode.Equals(poCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<PurchaseOrderDto?>(null);

            existing.SupplierName = dto.SupplierName;
            existing.MaterialSummary = dto.MaterialSummary;
            existing.OrderDate = dto.OrderDate;
            existing.ExpectedDate = dto.ExpectedDate;
            existing.TotalAmount = dto.TotalAmount;
            existing.Status = dto.Status;
        }

        auditLog.Record("Mua hàng", "Mua hàng", "Sửa đơn mua hàng", $"{existing.PoCode}: {existing.SupplierName} ({existing.Status})");
        return Task.FromResult<PurchaseOrderDto?>(existing);
    }

    public Task<bool> DeleteOrderAsync(string poCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        PurchaseOrderDto? existing;
        lock (_sync)
        {
            existing = _orders.FirstOrDefault(o => o.PoCode.Equals(poCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult(false);

            _orders.Remove(existing);
        }

        auditLog.Record("Mua hàng", "Mua hàng", "Xóa đơn mua hàng", $"{existing.PoCode}: {existing.SupplierName}");
        return Task.FromResult(true);
    }
}

