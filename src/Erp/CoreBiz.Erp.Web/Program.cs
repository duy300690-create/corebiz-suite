using CoreBiz.Erp.Web.Components;
using CoreBiz.Erp.Web.Services;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices();

var erpApiBaseUrl = builder.Configuration["ErpApi:BaseUrl"] ?? "http://localhost:5101";

void AddErpClient<TClient>() where TClient : class =>
    builder.Services.AddHttpClient<TClient>(client => client.BaseAddress = new Uri(erpApiBaseUrl));

AddErpClient<DashboardApiService>();
AddErpClient<ProductApiService>();
AddErpClient<InventoryApiService>();
AddErpClient<ProductionApiService>();
AddErpClient<SalesOrderApiService>();
AddErpClient<CustomerApiService>();
AddErpClient<PurchasingApiService>();
AddErpClient<AccountingApiService>();
AddErpClient<HrApiService>();
AddErpClient<PayrollApiService>();
AddErpClient<AccessControlApiService>();
AddErpClient<AuditLogApiService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
