using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IPurchasingService
{
    Task<IReadOnlyList<SupplierDto>> GetSuppliersAsync();
    Task<SupplierDto> CreateSupplierAsync(SupplierDto dto);
    Task<SupplierDto?> UpdateSupplierAsync(string supplierCode, SupplierDto dto);
    Task<bool> DeleteSupplierAsync(string supplierCode);

    Task<IReadOnlyList<PurchaseOrderDto>> GetOrdersAsync();
    Task<PurchaseOrderDto> CreateOrderAsync(PurchaseOrderDto dto);
    Task<PurchaseOrderDto?> UpdateOrderAsync(string poCode, PurchaseOrderDto dto);
    Task<bool> DeleteOrderAsync(string poCode);
}

