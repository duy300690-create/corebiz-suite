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

// Tự động bổ sung cột & Partial Unique Index phục vụ lưu phiên bản lịch sử giá / ĐVT (chạy an toàn nhiều lần)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ErpDbContext>();
    var startupLogger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSchemaUpgrade");
    try
    {
        const string sqlCapNhatPhienBan = """
            ALTER TABLE public.don_vi_tinh
                ADD COLUMN IF NOT EXISTS la_ban_lich_su boolean NOT NULL DEFAULT false,
                ADD COLUMN IF NOT EXISTS ngay_hieu_luc timestamptz NOT NULL DEFAULT now();

            ALTER TABLE public.san_pham_thuc_an
                ADD COLUMN IF NOT EXISTS la_ban_lich_su boolean NOT NULL DEFAULT false,
                ADD COLUMN IF NOT EXISTS ngay_hieu_luc timestamptz NOT NULL DEFAULT now();

            DO $$
            DECLARE r RECORD;
            BEGIN
                FOR r IN SELECT conname FROM pg_constraint WHERE conrelid = 'public.don_vi_tinh'::regclass AND contype = 'u' AND pg_get_constraintdef(oid) ILIKE '%(ma_dvt)%'
                LOOP EXECUTE format('ALTER TABLE public.don_vi_tinh DROP CONSTRAINT IF EXISTS %I', r.conname); END LOOP;

                FOR r IN SELECT indexname FROM pg_indexes WHERE schemaname = 'public' AND tablename = 'don_vi_tinh' AND indexdef ILIKE 'CREATE UNIQUE INDEX%' AND indexdef ILIKE '%(ma_dvt)%' AND indexdef NOT ILIKE '%WHERE%'
                LOOP EXECUTE format('DROP INDEX IF EXISTS public.%I', r.indexname); END LOOP;

                FOR r IN SELECT conname FROM pg_constraint WHERE conrelid = 'public.san_pham_thuc_an'::regclass AND contype = 'u' AND pg_get_constraintdef(oid) ILIKE '%(ma_san_pham)%'
                LOOP EXECUTE format('ALTER TABLE public.san_pham_thuc_an DROP CONSTRAINT IF EXISTS %I', r.conname); END LOOP;

                FOR r IN SELECT indexname FROM pg_indexes WHERE schemaname = 'public' AND tablename = 'san_pham_thuc_an' AND indexdef ILIKE 'CREATE UNIQUE INDEX%' AND indexdef ILIKE '%(ma_san_pham)%' AND indexdef NOT ILIKE '%WHERE%'
                LOOP EXECUTE format('DROP INDEX IF EXISTS public.%I', r.indexname); END LOOP;
            END $$;

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_don_vi_tinh_ma_dvt_hieu_luc"
                ON public.don_vi_tinh (ma_dvt) WHERE dang_hoat_dong = true;

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_san_pham_thuc_an_ma_san_pham_hieu_luc"
                ON public.san_pham_thuc_an (ma_san_pham) WHERE dang_hoat_dong = true;
            """;
        await db.Database.ExecuteSqlRawAsync(sqlCapNhatPhienBan);
    }
    catch (Exception ex)
    {
        startupLogger.LogWarning(ex, "Không thể tự động cập nhật schema lưu phiên bản (có thể chạy thủ công file Data/Scripts/LuuPhienBanGiaVaDvt.sql).");
    }
}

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
