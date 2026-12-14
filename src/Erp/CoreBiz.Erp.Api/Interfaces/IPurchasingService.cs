using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IPurchasingService
{
    Task<IReadOnlyList<SupplierDto>> GetSuppliersAsync(CancellationToken cancellationToken = default);
    Task<SupplierDto> CreateSupplierAsync(SupplierDto dto, CancellationToken cancellationToken = default);
    Task<SupplierDto?> UpdateSupplierAsync(string supplierCode, SupplierDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteSupplierAsync(string supplierCode, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PurchaseOrderDto>> GetOrdersAsync(CancellationToken cancellationToken = default);
    Task<PurchaseOrderDto> CreateOrderAsync(PurchaseOrderDto dto, CancellationToken cancellationToken = default);
    Task<PurchaseOrderDto?> UpdateOrderAsync(string poCode, PurchaseOrderDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteOrderAsync(string poCode, CancellationToken cancellationToken = default);
}

