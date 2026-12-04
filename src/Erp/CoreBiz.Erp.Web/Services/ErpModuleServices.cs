using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class DashboardApiService(HttpClient httpClient)
{
    public Task<DashboardSummaryDto?> GetSummaryAsync()
        => httpClient.GetFromJsonAsync<DashboardSummaryDto>("api/dashboard");
}

public class ProductApiService(HttpClient httpClient)
    : ErpApiServiceBase<ProductDto>(httpClient, "api/products");

public class InventoryApiService(HttpClient httpClient)
{
    public async Task<IReadOnlyList<WarehouseStockDto>> GetStocksAsync()
        => await httpClient.GetFromJsonAsync<List<WarehouseStockDto>>("api/inventory/stocks") ?? [];

    public async Task<IReadOnlyList<StockTransactionDto>> GetTransactionsAsync()
        => await httpClient.GetFromJsonAsync<List<StockTransactionDto>>("api/inventory/transactions") ?? [];

    public async Task<StockTransactionDto?> CreateTransactionAsync(StockTransactionDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/inventory/transactions", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<StockTransactionDto>();
    }
}

public class ProductionApiService(HttpClient httpClient)
    : ErpApiServiceBase<ProductionOrderDto>(httpClient, "api/production");

public class SalesOrderApiService(HttpClient httpClient)
    : ErpApiServiceBase<SalesOrderDto>(httpClient, "api/salesorders");

public class CustomerApiService(HttpClient httpClient)
    : ErpApiServiceBase<CustomerDto>(httpClient, "api/customers");

public class PurchasingApiService(HttpClient httpClient)
{
    public async Task<IReadOnlyList<SupplierDto>> GetSuppliersAsync()
        => await httpClient.GetFromJsonAsync<List<SupplierDto>>("api/purchasing/suppliers") ?? [];

    public async Task<IReadOnlyList<PurchaseOrderDto>> GetOrdersAsync()
        => await httpClient.GetFromJsonAsync<List<PurchaseOrderDto>>("api/purchasing/orders") ?? [];

    public async Task<PurchaseOrderDto?> CreateOrderAsync(PurchaseOrderDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/purchasing/orders", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PurchaseOrderDto>();
    }
}

public class AccountingApiService(HttpClient httpClient)
    : ErpApiServiceBase<AccountingVoucherDto>(httpClient, "api/accounting");

public class HrApiService(HttpClient httpClient)
    : ErpApiServiceBase<EmployeeDto>(httpClient, "api/hr");

public class PayrollApiService(HttpClient httpClient)
    : ErpApiServiceBase<PayrollEntryDto>(httpClient, "api/payroll");

public class AccessControlApiService(HttpClient httpClient)
{
    public async Task<IReadOnlyList<UserAccountDto>> GetUsersAsync()
        => await httpClient.GetFromJsonAsync<List<UserAccountDto>>("api/accesscontrol/users") ?? [];

    public async Task<UserAccountDto?> CreateUserAsync(UserAccountDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/accesscontrol/users", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserAccountDto>();
    }

    public async Task<UserAccountDto?> ToggleUserActiveAsync(string userId)
    {
        var response = await httpClient.PostAsync($"api/accesscontrol/users/{userId}/toggle", null);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserAccountDto>();
    }

    public async Task<IReadOnlyList<RolePermissionDto>> GetRolesAsync()
        => await httpClient.GetFromJsonAsync<List<RolePermissionDto>>("api/accesscontrol/roles") ?? [];

    public async Task<RolePermissionDto?> UpdateRoleAsync(RolePermissionDto dto)
    {
        var response = await httpClient.PutAsJsonAsync("api/accesscontrol/roles", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<RolePermissionDto>();
    }
}

public class AuditLogApiService(HttpClient httpClient)
{
    public async Task<IReadOnlyList<AuditLogDto>> GetRecentAsync()
        => await httpClient.GetFromJsonAsync<List<AuditLogDto>>("api/auditlogs") ?? [];
}
