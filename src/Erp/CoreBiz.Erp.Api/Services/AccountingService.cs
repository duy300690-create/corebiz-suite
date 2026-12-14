using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class AccountingService(IAuditLogService auditLog) : IAccountingService
{
    private readonly object _sync = new();
    private readonly List<AccountingVoucherDto> _vouchers =
    [
        new()
        {
            VoucherCode = "PT-2026-001",
            VoucherDate = DateTime.Today.AddDays(-3),
            Type = "Phiếu thu",
            Category = "Thu tiền bán hàng",
            Description = "Thu tiền hợp đồng gia công #DH-2026-001",
            Amount = 125_000_000,
            Status = "Đã duyệt"
        },
        new()
        {
            VoucherCode = "PT-2026-002",
            VoucherDate = DateTime.Today.AddDays(-1),
            Type = "Phiếu thu",
            Category = "Thu tiền bán hàng",
            Description = "Tạm ứng 50% đơn hàng Vỏ tủ điều khiển",
            Amount = 68_000_000,
            Status = "Đã duyệt"
        },
        new()
        {
            VoucherCode = "PC-2026-003",
            VoucherDate = DateTime.Today,
            Type = "Phiếu chi",
            Category = "Mua nguyên vật liệu",
            Description = "Thanh toán phôi nhôm hợp kim 6061",
            Amount = 42_500_000,
            Status = "Chờ duyệt"
        }
    ];

    private int _nextVoucherNumber = 4;

    public Task<IReadOnlyList<AccountingVoucherDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync) { return Task.FromResult<IReadOnlyList<AccountingVoucherDto>>(_vouchers.ToList()); }
    }

    public Task<AccountingVoucherDto> CreateAsync(AccountingVoucherDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(dto.VoucherCode))
            {
                var prefix = dto.Type == "Phiếu thu" ? "PT" : dto.Type == "Phiếu chi" ? "PC" : "KT";
                dto.VoucherCode = $"{prefix}-2026-{_nextVoucherNumber++:D3}";
            }

            _vouchers.Insert(0, dto);
        }

        auditLog.Record("Kế toán", "Kế toán", $"Tạo {dto.Type}", $"{dto.VoucherCode}: {dto.Amount:N0} đ - {dto.Description}");
        return Task.FromResult(dto);
    }

    public Task<AccountingVoucherDto?> UpdateAsync(string voucherCode, AccountingVoucherDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        AccountingVoucherDto? existing;
        lock (_sync)
        {
            existing = _vouchers.FirstOrDefault(v => v.VoucherCode.Equals(voucherCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<AccountingVoucherDto?>(null);

            existing.VoucherDate = dto.VoucherDate;
            existing.Type = dto.Type;
            existing.Category = dto.Category;
            existing.Description = dto.Description;
            existing.Amount = dto.Amount;
            existing.Status = dto.Status;
        }

        auditLog.Record("Kế toán", "Kế toán", "Sửa chứng từ", $"{existing.VoucherCode}: {existing.Amount:N0} đ ({existing.Status})");
        return Task.FromResult<AccountingVoucherDto?>(existing);
    }

    public Task<bool> DeleteAsync(string voucherCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        AccountingVoucherDto? existing;
        lock (_sync)
        {
            existing = _vouchers.FirstOrDefault(v => v.VoucherCode.Equals(voucherCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult(false);

            _vouchers.Remove(existing);
        }

        auditLog.Record("Kế toán", "Kế toán", "Xóa chứng từ", $"{existing.VoucherCode} - {existing.Description}");
        return Task.FromResult(true);
    }

    public Task<int> ImportAsync(IReadOnlyList<AccountingVoucherDto> items, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var importedCount = 0;
        lock (_sync)
        {
            foreach (var item in items)
            {
                if (item.Amount <= 0 && string.IsNullOrWhiteSpace(item.Description)) continue;

                if (string.IsNullOrWhiteSpace(item.VoucherCode))
                {
                    var prefix = item.Type == "Phiếu thu" ? "PT" : item.Type == "Phiếu chi" ? "PC" : "KT";
                    item.VoucherCode = $"{prefix}-2026-{_nextVoucherNumber++:D3}";
                }

                var existing = _vouchers.FirstOrDefault(v => v.VoucherCode.Equals(item.VoucherCode, StringComparison.OrdinalIgnoreCase));
                if (existing is not null)
                {
                    existing.VoucherDate = item.VoucherDate;
                    existing.Type = item.Type;
                    existing.Category = item.Category;
                    existing.Description = item.Description;
                    existing.Amount = item.Amount;
                    existing.Status = item.Status;
                }
                else
                {
                    _vouchers.Insert(0, item);
                }

                importedCount++;
            }
        }

        if (importedCount > 0)
        {
            auditLog.Record("Kế toán", "Kế toán", "Import CSV", $"Đã nhập/cập nhật {importedCount} chứng từ thu chi.");
        }

        return Task.FromResult(importedCount);
    }
}
