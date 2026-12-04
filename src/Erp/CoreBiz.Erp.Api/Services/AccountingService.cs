using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class AccountingService(IAuditLogService auditLog) : IAccountingService
{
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

    public Task<IReadOnlyList<AccountingVoucherDto>> GetAllAsync()
        => Task.FromResult<IReadOnlyList<AccountingVoucherDto>>(_vouchers.ToList());

    public Task<AccountingVoucherDto> CreateAsync(AccountingVoucherDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.VoucherCode))
        {
            var prefix = dto.Type == "Phiếu thu" ? "PT" : dto.Type == "Phiếu chi" ? "PC" : "KT";
            dto.VoucherCode = $"{prefix}-2026-{_vouchers.Count + 1:D3}";
        }

        _vouchers.Insert(0, dto);
        auditLog.Record("Kế toán", "Kế toán", $"Tạo {dto.Type}", $"{dto.VoucherCode}: {dto.Amount:N0} đ - {dto.Description}");
        return Task.FromResult(dto);
    }
}
