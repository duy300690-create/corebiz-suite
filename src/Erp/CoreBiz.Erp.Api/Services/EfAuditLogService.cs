using CoreBiz.Erp.Api.Data;
using CoreBiz.Erp.Api.Data.Entities;
using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.EntityFrameworkCore;

namespace CoreBiz.Erp.Api.Services;

public class EfAuditLogService(
    IServiceScopeFactory scopeFactory,
    ILogger<EfAuditLogService> logger) : IAuditLogService
{
    public async Task<IReadOnlyList<AuditLogDto>> GetRecentAsync()
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ErpDbContext>();

        return await db.NhatKyHeThong
            .AsNoTracking()
            .OrderByDescending(x => x.ThoiGian)
            .Take(100)
            .Select(x => new AuditLogDto
            {
                Timestamp = x.ThoiGian.LocalDateTime,
                Actor = x.NguoiThucHien,
                Module = x.PhanHe,
                Action = x.HanhDong,
                Detail = x.ChiTiet
            })
            .ToListAsync();
    }

    public void Record(string actor, string module, string action, string detail)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ErpDbContext>();

            db.NhatKyHeThong.Add(new NhatKyHeThongEntity
            {
                ThoiGian = DateTimeOffset.UtcNow,
                NguoiThucHien = actor,
                PhanHe = module,
                HanhDong = action,
                ChiTiet = detail
            });
            db.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Không thể ghi Nhật ký hệ thống cho {Module} - {Action}.", module, action);
        }
    }

    public void ResetData()
    {
        // Không xóa nhật ký hệ thống trên database thật khi bấm Reset Demo
    }
}
