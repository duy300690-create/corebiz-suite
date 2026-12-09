using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Erp.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Đăng ký Services theo mô hình Interface -> Service (dữ liệu giả lập trong RAM, chưa nối DB)
builder.Services.AddSingleton<IAuditLogService, AuditLogService>();
builder.Services.AddSingleton<IAccountingService, AccountingService>();
builder.Services.AddSingleton<IProductionService, ProductionService>();
builder.Services.AddSingleton<IHrService, HrService>();
builder.Services.AddSingleton<IPayrollService, PayrollService>();
builder.Services.AddSingleton<IProductService, ProductService>();
builder.Services.AddSingleton<IInventoryService, InventoryService>();
builder.Services.AddSingleton<ISalesOrderService, SalesOrderService>();
builder.Services.AddSingleton<ICustomerService, CustomerService>();
builder.Services.AddSingleton<IPurchasingService, PurchasingService>();
builder.Services.AddSingleton<IUserAccessService, UserAccessService>();
builder.Services.AddSingleton<IDashboardService, DashboardService>();
builder.Services.AddSingleton<ITradeDossierService, TradeDossierService>();
builder.Services.AddSingleton<IInvoiceService, InvoiceService>();
builder.Services.AddSingleton<IGlobalSearchService, GlobalSearchService>();
builder.Services.AddSingleton<IFeedDistributionService, FeedDistributionService>();
builder.Services.AddSingleton<ISmeTradeService, SmeTradeService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
