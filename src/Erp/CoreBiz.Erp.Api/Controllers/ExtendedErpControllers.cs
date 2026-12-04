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

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create([FromBody] ProductDto dto)
        => Ok(await productService.CreateAsync(dto));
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
}

[ApiController]
[Route("api/[controller]")]
public class PurchasingController(IPurchasingService purchasingService) : ControllerBase
{
    [HttpGet("suppliers")]
    public async Task<ActionResult<IReadOnlyList<SupplierDto>>> GetSuppliers()
        => Ok(await purchasingService.GetSuppliersAsync());

    [HttpGet("orders")]
    public async Task<ActionResult<IReadOnlyList<PurchaseOrderDto>>> GetOrders()
        => Ok(await purchasingService.GetOrdersAsync());

    [HttpPost("orders")]
    public async Task<ActionResult<PurchaseOrderDto>> CreateOrder([FromBody] PurchaseOrderDto dto)
        => Ok(await purchasingService.CreateOrderAsync(dto));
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
