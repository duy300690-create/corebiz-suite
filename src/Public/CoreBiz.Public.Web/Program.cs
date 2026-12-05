using CoreBiz.Public.Web.Helpers;
using CoreBiz.Public.Web.Services;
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

var apiBaseUrl = builder.Configuration["PublicApi:BaseUrl"] ?? "http://localhost:5102";
builder.Services.AddHttpClient<PublicApiService>(client =>
    client.BaseAddress = new Uri(apiBaseUrl));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

var supportedCultures = new[]
{
    new CultureInfo("vi"),
    new CultureInfo("en"),
    new CultureInfo("zh")
};
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("vi"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

app.MapRazorPages();

app.Run();
