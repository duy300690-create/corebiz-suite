using CoreBiz.Erp.Web.Helpers;
using CoreBiz.Erp.Web.Services;
using Microsoft.AspNetCore.Localization;
using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.Configure<Microsoft.Extensions.WebEncoders.WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});
builder.Services.AddSingleton<AppLocalizer>();

var erpApiBaseUrl = builder.Configuration["ErpApi:BaseUrl"] ?? "http://localhost:5101";
var apiUri = new Uri(erpApiBaseUrl);

// Đăng ký từng API Service rõ ràng để dev dễ đọc và dễ kiểm tra
builder.Services.AddHttpClient<ProductApiService>(client => client.BaseAddress = apiUri);
builder.Services.AddHttpClient<ProductionApiService>(client => client.BaseAddress = apiUri);
builder.Services.AddHttpClient<SalesOrderApiService>(client => client.BaseAddress = apiUri);
builder.Services.AddHttpClient<CustomerApiService>(client => client.BaseAddress = apiUri);
builder.Services.AddHttpClient<PurchasingApiService>(client => client.BaseAddress = apiUri);
builder.Services.AddHttpClient<AccountingApiService>(client => client.BaseAddress = apiUri);
builder.Services.AddHttpClient<HrApiService>(client => client.BaseAddress = apiUri);
builder.Services.AddHttpClient<PayrollApiService>(client => client.BaseAddress = apiUri);
builder.Services.AddHttpClient<TradeDossierApiService>(client => client.BaseAddress = apiUri);
builder.Services.AddHttpClient<InvoiceApiService>(client => client.BaseAddress = apiUri);
builder.Services.AddHttpClient<GlobalSearchApiService>(client => client.BaseAddress = apiUri);
builder.Services.AddHttpClient<FeedErpApiService>(client => client.BaseAddress = apiUri);
builder.Services.AddHttpClient<SmeTradeApiService>(client => client.BaseAddress = apiUri);
builder.Services.AddHttpClient<TienIchHeThongApiService>(client => client.BaseAddress = apiUri);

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
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync(ex.Message);
    }
    catch (KeyNotFoundException ex)
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync(ex.Message);
    }
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

var supportedCultures = new[] { new CultureInfo("vi") };
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("vi"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

app.MapRazorPages();

app.Run();
