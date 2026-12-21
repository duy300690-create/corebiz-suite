using CoreBiz.Erp.Api.Data;
using CoreBiz.Erp.Api.Data.Repositories;
using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Erp.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Chưa cấu hình chuỗi kết nối PostgreSQL 'ConnectionStrings:DefaultConnection'. " +
        "Hãy cấu hình bằng lệnh: dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"<chuỗi kết nối Supabase>\" " +
        "hoặc biến môi trường ConnectionStrings__DefaultConnection.");
}

// Chính thức kết nối PostgreSQL (Supabase) cho các nghiệp vụ CRUD ERP
builder.Services.AddDbContext<ErpDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
builder.Services.AddScoped<IErpDataSeeder, ErpDataSeeder>();
builder.Services.AddSingleton<IAuditLogService, EfAuditLogService>();
builder.Services.AddScoped<IFeedDistributionService, EfFeedDistributionService>();
builder.Services.AddScoped<ISmeTradeService, EfSmeTradeService>();
builder.Services.AddScoped<ITienIchHeThongService, EfTienIchHeThongService>();

// Các module ERP Core mở rộng (dùng chung Interface -> Service)
builder.Services.AddSingleton<IAccountingService, AccountingService>();
builder.Services.AddSingleton<IProductionService, ProductionService>();
builder.Services.AddSingleton<IHrService, HrService>();
builder.Services.AddSingleton<IPayrollService, PayrollService>();
builder.Services.AddSingleton<IProductService, ProductService>();
builder.Services.AddSingleton<ISalesOrderService, SalesOrderService>();
builder.Services.AddSingleton<ICustomerService, CustomerService>();
builder.Services.AddSingleton<IPurchasingService, PurchasingService>();
builder.Services.AddSingleton<ITradeDossierService, TradeDossierService>();
builder.Services.AddSingleton<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IGlobalSearchService, GlobalSearchService>();

var app = builder.Build();

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (InvalidOperationException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(new { message = ex.Message });
    }
    catch (KeyNotFoundException ex)
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(new { message = ex.Message });
    }
});

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
