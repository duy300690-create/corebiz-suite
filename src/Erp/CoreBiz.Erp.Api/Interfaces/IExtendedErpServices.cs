using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync();
}

public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> GetAllAsync();
    Task<ProductDto?> GetBySkuAsync(string sku);
    Task<ProductDto> CreateAsync(ProductDto dto);
    Task<ProductDto?> UpdateAsync(string sku, ProductDto dto);
    Task<bool> DeleteAsync(string sku);
    Task<int> ImportAsync(IReadOnlyList<ProductDto> items);
}

public interface IInventoryService
{
    Task<IReadOnlyList<WarehouseStockDto>> GetStocksAsync();
    Task<IReadOnlyList<StockTransactionDto>> GetTransactionsAsync();
    Task<StockTransactionDto> CreateTransactionAsync(StockTransactionDto dto);
    Task<StockTransactionDto?> UpdateTransactionAsync(string transactionCode, StockTransactionDto dto);
    Task<bool> DeleteTransactionAsync(string transactionCode);
}

public interface ISalesOrderService
{
    Task<IReadOnlyList<SalesOrderDto>> GetAllAsync();
    Task<SalesOrderDto> CreateAsync(SalesOrderDto dto);
    Task<SalesOrderDto?> UpdateAsync(string orderCode, SalesOrderDto dto);
    Task<bool> DeleteAsync(string orderCode);
}

public interface ICustomerService
{
    Task<IReadOnlyList<CustomerDto>> GetAllAsync();
    Task<CustomerDto> CreateAsync(CustomerDto dto);
    Task<CustomerDto?> UpdateAsync(string customerCode, CustomerDto dto);
    Task<bool> DeleteAsync(string customerCode);
    Task<int> ImportAsync(IReadOnlyList<CustomerDto> items);
}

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

public interface IUserAccessService
{
    Task<IReadOnlyList<UserAccountDto>> GetUsersAsync();
    Task<UserAccountDto> CreateUserAsync(UserAccountDto dto);
    Task<UserAccountDto?> UpdateUserAsync(string userId, UserAccountDto dto);
    Task<bool> DeleteUserAsync(string userId);
    Task<UserAccountDto?> ToggleUserActiveAsync(string userId);
    Task<IReadOnlyList<RolePermissionDto>> GetRolesAsync();
    Task<RolePermissionDto> UpdateRolePermissionsAsync(RolePermissionDto dto);
}

public interface IAuditLogService
{
    Task<IReadOnlyList<AuditLogDto>> GetRecentAsync();
    void Record(string actor, string module, string action, string detail);
}

public interface ITradeDossierService
{
    Task<IReadOnlyList<TradeDossierDto>> GetAllAsync();
    Task<TradeDossierDto> CreateAsync(TradeDossierDto dto);
    Task<TradeDossierDto?> UpdateAsync(string dossierCode, TradeDossierDto dto);
    Task<bool> DeleteAsync(string dossierCode);
}

public interface IInvoiceService
{
    Task<IReadOnlyList<InvoiceDto>> GetAllAsync(DateTime? fromDate = null, DateTime? toDate = null);
    Task<InvoiceDto> CreateAsync(InvoiceDto dto);
    Task<InvoiceDto?> UpdateAsync(string invoiceCode, InvoiceDto dto);
    Task<bool> DeleteAsync(string invoiceCode);
}

public interface IGlobalSearchService
{
    Task<IReadOnlyList<GlobalCodeSearchResultDto>> SearchByCodeAsync(string keyword);
}
