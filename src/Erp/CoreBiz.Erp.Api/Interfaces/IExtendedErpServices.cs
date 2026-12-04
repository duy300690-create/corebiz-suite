using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync();
}

public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> GetAllAsync();
    Task<ProductDto> CreateAsync(ProductDto dto);
}

public interface IInventoryService
{
    Task<IReadOnlyList<WarehouseStockDto>> GetStocksAsync();
    Task<IReadOnlyList<StockTransactionDto>> GetTransactionsAsync();
    Task<StockTransactionDto> CreateTransactionAsync(StockTransactionDto dto);
}

public interface ISalesOrderService
{
    Task<IReadOnlyList<SalesOrderDto>> GetAllAsync();
    Task<SalesOrderDto> CreateAsync(SalesOrderDto dto);
}

public interface ICustomerService
{
    Task<IReadOnlyList<CustomerDto>> GetAllAsync();
    Task<CustomerDto> CreateAsync(CustomerDto dto);
}

public interface IPurchasingService
{
    Task<IReadOnlyList<SupplierDto>> GetSuppliersAsync();
    Task<IReadOnlyList<PurchaseOrderDto>> GetOrdersAsync();
    Task<PurchaseOrderDto> CreateOrderAsync(PurchaseOrderDto dto);
}

public interface IUserAccessService
{
    Task<IReadOnlyList<UserAccountDto>> GetUsersAsync();
    Task<UserAccountDto> CreateUserAsync(UserAccountDto dto);
    Task<UserAccountDto?> ToggleUserActiveAsync(string userId);
    Task<IReadOnlyList<RolePermissionDto>> GetRolesAsync();
    Task<RolePermissionDto> UpdateRolePermissionsAsync(RolePermissionDto dto);
}

public interface IAuditLogService
{
    Task<IReadOnlyList<AuditLogDto>> GetRecentAsync();
    void Record(string actor, string module, string action, string detail);
}
