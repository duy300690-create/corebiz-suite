using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary()
        => Ok(await dashboardService.GetSummaryAsync());
}

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAll()
        => Ok(await productService.GetAllAsync());

    [HttpGet("{sku}")]
    public async Task<ActionResult<ProductDto>> GetBySku(string sku)
    {
        var item = await productService.GetBySkuAsync(sku);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create([FromBody] ProductDto dto)
        => Ok(await productService.CreateAsync(dto));

    [HttpPut("{sku}")]
    public async Task<ActionResult<ProductDto>> Update(string sku, [FromBody] ProductDto dto)
    {
        var updated = await productService.UpdateAsync(sku, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{sku}")]
    public async Task<IActionResult> Delete(string sku)
        => await productService.DeleteAsync(sku) ? NoContent() : NotFound();

    [HttpPost("import")]
    public async Task<ActionResult<int>> Import([FromBody] List<ProductDto> items)
        => Ok(await productService.ImportAsync(items));
}

[ApiController]
[Route("api/[controller]")]
public class InventoryController(IInventoryService inventoryService) : ControllerBase
{
    [HttpGet("stocks")]
    public async Task<ActionResult<IReadOnlyList<WarehouseStockDto>>> GetStocks()
        => Ok(await inventoryService.GetStocksAsync());

    [HttpGet("transactions")]
    public async Task<ActionResult<IReadOnlyList<StockTransactionDto>>> GetTransactions()
        => Ok(await inventoryService.GetTransactionsAsync());

    [HttpPost("transactions")]
    public async Task<ActionResult<StockTransactionDto>> CreateTransaction([FromBody] StockTransactionDto dto)
        => Ok(await inventoryService.CreateTransactionAsync(dto));

    [HttpPut("transactions/{transactionCode}")]
    public async Task<ActionResult<StockTransactionDto>> UpdateTransaction(string transactionCode, [FromBody] StockTransactionDto dto)
    {
        var updated = await inventoryService.UpdateTransactionAsync(transactionCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("transactions/{transactionCode}")]
    public async Task<IActionResult> DeleteTransaction(string transactionCode)
        => await inventoryService.DeleteTransactionAsync(transactionCode) ? NoContent() : NotFound();
}

[ApiController]
[Route("api/[controller]")]
public class SalesOrdersController(ISalesOrderService salesOrderService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SalesOrderDto>>> GetAll()
        => Ok(await salesOrderService.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<SalesOrderDto>> Create([FromBody] SalesOrderDto dto)
        => Ok(await salesOrderService.CreateAsync(dto));

    [HttpPut("{orderCode}")]
    public async Task<ActionResult<SalesOrderDto>> Update(string orderCode, [FromBody] SalesOrderDto dto)
    {
        var updated = await salesOrderService.UpdateAsync(orderCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{orderCode}")]
    public async Task<IActionResult> Delete(string orderCode)
        => await salesOrderService.DeleteAsync(orderCode) ? NoContent() : NotFound();
}

[ApiController]
[Route("api/[controller]")]
public class CustomersController(ICustomerService customerService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetAll()
        => Ok(await customerService.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create([FromBody] CustomerDto dto)
        => Ok(await customerService.CreateAsync(dto));

    [HttpPut("{customerCode}")]
    public async Task<ActionResult<CustomerDto>> Update(string customerCode, [FromBody] CustomerDto dto)
    {
        var updated = await customerService.UpdateAsync(customerCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{customerCode}")]
    public async Task<IActionResult> Delete(string customerCode)
        => await customerService.DeleteAsync(customerCode) ? NoContent() : NotFound();

    [HttpPost("import")]
    public async Task<ActionResult<int>> Import([FromBody] List<CustomerDto> items)
        => Ok(await customerService.ImportAsync(items));
}

[ApiController]
[Route("api/[controller]")]
public class PurchasingController(IPurchasingService purchasingService) : ControllerBase
{
    [HttpGet("suppliers")]
    public async Task<ActionResult<IReadOnlyList<SupplierDto>>> GetSuppliers()
        => Ok(await purchasingService.GetSuppliersAsync());

    [HttpPost("suppliers")]
    public async Task<ActionResult<SupplierDto>> CreateSupplier([FromBody] SupplierDto dto)
        => Ok(await purchasingService.CreateSupplierAsync(dto));

    [HttpPut("suppliers/{supplierCode}")]
    public async Task<ActionResult<SupplierDto>> UpdateSupplier(string supplierCode, [FromBody] SupplierDto dto)
    {
        var updated = await purchasingService.UpdateSupplierAsync(supplierCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("suppliers/{supplierCode}")]
    public async Task<IActionResult> DeleteSupplier(string supplierCode)
        => await purchasingService.DeleteSupplierAsync(supplierCode) ? NoContent() : NotFound();

    [HttpGet("orders")]
    public async Task<ActionResult<IReadOnlyList<PurchaseOrderDto>>> GetOrders()
        => Ok(await purchasingService.GetOrdersAsync());

    [HttpPost("orders")]
    public async Task<ActionResult<PurchaseOrderDto>> CreateOrder([FromBody] PurchaseOrderDto dto)
        => Ok(await purchasingService.CreateOrderAsync(dto));

    [HttpPut("orders/{poCode}")]
    public async Task<ActionResult<PurchaseOrderDto>> UpdateOrder(string poCode, [FromBody] PurchaseOrderDto dto)
    {
        var updated = await purchasingService.UpdateOrderAsync(poCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("orders/{poCode}")]
    public async Task<IActionResult> DeleteOrder(string poCode)
        => await purchasingService.DeleteOrderAsync(poCode) ? NoContent() : NotFound();
}

[ApiController]
[Route("api/[controller]")]
public class AccessControlController(IUserAccessService userAccessService) : ControllerBase
{
    [HttpGet("users")]
    public async Task<ActionResult<IReadOnlyList<UserAccountDto>>> GetUsers()
        => Ok(await userAccessService.GetUsersAsync());

    [HttpPost("users")]
    public async Task<ActionResult<UserAccountDto>> CreateUser([FromBody] UserAccountDto dto)
        => Ok(await userAccessService.CreateUserAsync(dto));

    [HttpPut("users/{userId}")]
    public async Task<ActionResult<UserAccountDto>> UpdateUser(string userId, [FromBody] UserAccountDto dto)
    {
        var updated = await userAccessService.UpdateUserAsync(userId, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("users/{userId}")]
    public async Task<IActionResult> DeleteUser(string userId)
        => await userAccessService.DeleteUserAsync(userId) ? NoContent() : NotFound();

    [HttpPost("users/{userId}/toggle")]
    public async Task<ActionResult<UserAccountDto>> ToggleUser(string userId)
    {
        var user = await userAccessService.ToggleUserActiveAsync(userId);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpGet("roles")]
    public async Task<ActionResult<IReadOnlyList<RolePermissionDto>>> GetRoles()
        => Ok(await userAccessService.GetRolesAsync());

    [HttpPut("roles")]
    public async Task<ActionResult<RolePermissionDto>> UpdateRole([FromBody] RolePermissionDto dto)
        => Ok(await userAccessService.UpdateRolePermissionsAsync(dto));
}

[ApiController]
[Route("api/[controller]")]
public class AuditLogsController(IAuditLogService auditLogService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AuditLogDto>>> GetRecent()
        => Ok(await auditLogService.GetRecentAsync());
}

[ApiController]
[Route("api/[controller]")]
public class TradeDossiersController(ITradeDossierService dossierService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TradeDossierDto>>> GetAll()
        => Ok(await dossierService.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<TradeDossierDto>> Create([FromBody] TradeDossierDto dto)
        => Ok(await dossierService.CreateAsync(dto));

    [HttpPut("{dossierCode}")]
    public async Task<ActionResult<TradeDossierDto>> Update(string dossierCode, [FromBody] TradeDossierDto dto)
    {
        var updated = await dossierService.UpdateAsync(dossierCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{dossierCode}")]
    public async Task<IActionResult> Delete(string dossierCode)
        => await dossierService.DeleteAsync(dossierCode) ? NoContent() : NotFound();
}

[ApiController]
[Route("api/[controller]")]
public class InvoicesController(IInvoiceService invoiceService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<InvoiceDto>>> GetAll([FromQuery] DateTime? fromDate = null, [FromQuery] DateTime? toDate = null)
        => Ok(await invoiceService.GetAllAsync(fromDate, toDate));

    [HttpPost]
    public async Task<ActionResult<InvoiceDto>> Create([FromBody] InvoiceDto dto)
        => Ok(await invoiceService.CreateAsync(dto));

    [HttpPut("{invoiceCode}")]
    public async Task<ActionResult<InvoiceDto>> Update(string invoiceCode, [FromBody] InvoiceDto dto)
    {
        var updated = await invoiceService.UpdateAsync(invoiceCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{invoiceCode}")]
    public async Task<IActionResult> Delete(string invoiceCode)
        => await invoiceService.DeleteAsync(invoiceCode) ? NoContent() : NotFound();
}

[ApiController]
[Route("api/[controller]")]
public class SearchController(IGlobalSearchService globalSearchService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GlobalCodeSearchResultDto>>> Search([FromQuery] string code)
        => Ok(await globalSearchService.SearchByCodeAsync(code));
}
