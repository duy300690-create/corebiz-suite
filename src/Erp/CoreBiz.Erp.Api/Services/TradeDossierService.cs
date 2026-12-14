using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class TradeDossierService(IAuditLogService auditLog) : ITradeDossierService
{
    private readonly object _sync = new();
    private readonly List<TradeDossierDto> _dossiers =
    [
        new()
        {
            DossierCode = "HSMB-2026-001",
            DossierType = "Hồ sơ Bán hàng",
            Title = "Hợp đồng cung cấp linh kiện CNC quý IV",
            PartnerCode = "KH-001",
            PartnerName = "Công ty Cơ điện Miền Nam",
            TaxCode = "0301234567",
            CreatedDate = DateTime.Today.AddDays(-3),
            DeliveryDate = DateTime.Today.AddDays(4),
            PaymentTerm = "Thanh toán 50% khi ký, 50% khi bàn giao CO/CQ",
            VatPercent = 10,
            Status = "Đã duyệt",
            Note = "Đính kèm bản vẽ kỹ thuật Rev.03 và chứng chỉ ISO",
            Items =
            [
                new() { Sku = "SP-CNC-001", ProductName = "Linh kiện nhôm CNC A1", Unit = "Cái", Quantity = 200, UnitPrice = 290_000 },
                new() { Sku = "SP-ELC-002", ProductName = "Vỏ tủ điều khiển công nghiệp B2", Unit = "Bộ", Quantity = 20, UnitPrice = 1_950_000 }
            ]
        },
        new()
        {
            DossierCode = "HSMB-2026-002",
            DossierType = "Hồ sơ Mua hàng",
            Title = "Hồ sơ nhập phôi nhôm 6061 & Inox 304 đợt 2",
            PartnerCode = "NCC-001",
            PartnerName = "Công ty Kim loại Nhôm Việt",
            TaxCode = "3700889911",
            CreatedDate = DateTime.Today.AddDays(-1),
            DeliveryDate = DateTime.Today.AddDays(3),
            PaymentTerm = "Chuyển khoản trong vòng 15 ngày sau nghiệm thu",
            VatPercent = 8,
            Status = "Chờ duyệt",
            Note = "Yêu cầu nhà cung cấp gửi kèm chứng nhận xuất xứ CO/CQ",
            Items =
            [
                new() { Sku = "SP-RAW-003", ProductName = "Phôi nhôm hợp kim 6061 (Thanh 3m)", Unit = "Thanh", Quantity = 100, UnitPrice = 420_000 }
            ]
        }
    ];

    private int _nextNumber = 3;

    public Task<IReadOnlyList<TradeDossierDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync) { return Task.FromResult<IReadOnlyList<TradeDossierDto>>(_dossiers.ToList()); }
    }

    public Task<TradeDossierDto> CreateAsync(TradeDossierDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(dto.DossierCode))
            {
                dto.DossierCode = $"HSMB-2026-{_nextNumber++:D3}";
            }

            _dossiers.Insert(0, dto);
        }

        auditLog.Record("Kinh doanh", "Hồ sơ mua bán", "Lập hồ sơ", $"{dto.DossierCode} ({dto.DossierType}) - {dto.PartnerName}: {dto.GrandTotal:N0} đ");
        return Task.FromResult(dto);
    }

    public Task<TradeDossierDto?> UpdateAsync(string dossierCode, TradeDossierDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        TradeDossierDto? existing;
        lock (_sync)
        {
            existing = _dossiers.FirstOrDefault(x => x.DossierCode.Equals(dossierCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<TradeDossierDto?>(null);

            existing.DossierType = dto.DossierType;
            existing.Title = dto.Title;
            existing.PartnerCode = dto.PartnerCode;
            existing.PartnerName = dto.PartnerName;
            existing.TaxCode = dto.TaxCode;
            existing.CreatedDate = dto.CreatedDate;
            existing.DeliveryDate = dto.DeliveryDate;
            existing.PaymentTerm = dto.PaymentTerm;
            existing.VatPercent = dto.VatPercent;
            existing.Status = dto.Status;
            existing.Note = dto.Note;
            existing.Items = dto.Items;
        }

        auditLog.Record("Kinh doanh", "Hồ sơ mua bán", "Cập nhật hồ sơ", $"{existing.DossierCode} - {existing.Status}");
        return Task.FromResult<TradeDossierDto?>(existing);
    }

    public Task<bool> DeleteAsync(string dossierCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        TradeDossierDto? existing;
        lock (_sync)
        {
            existing = _dossiers.FirstOrDefault(x => x.DossierCode.Equals(dossierCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult(false);

            _dossiers.Remove(existing);
        }

        auditLog.Record("Kinh doanh", "Hồ sơ mua bán", "Xóa hồ sơ", $"{existing.DossierCode} - {existing.Title}");
        return Task.FromResult(true);
    }

    public Task<int> DeleteByPartnerAsync(string partnerCode, string partnerName, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        int removed;
        lock (_sync)
        {
            removed = _dossiers.RemoveAll(x =>
                (!string.IsNullOrWhiteSpace(partnerCode) && x.PartnerCode.Equals(partnerCode, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(partnerName) && x.PartnerName.Equals(partnerName, StringComparison.OrdinalIgnoreCase)));
        }

        if (removed > 0)
        {
            auditLog.Record("Kinh doanh", "Hồ sơ mua bán", "Xóa đồng bộ theo đối tác", $"Đã xóa {removed} hồ sơ của {partnerCode} - {partnerName}");
        }

        return Task.FromResult(removed);
    }

    public Task<int> RemoveItemsBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(sku)) return Task.FromResult(0);

        var removedLines = 0;
        var removedDossiers = 0;
        lock (_sync)
        {
            foreach (var dossier in _dossiers)
            {
                removedLines += dossier.Items.RemoveAll(i => i.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase));
            }

            removedDossiers = _dossiers.RemoveAll(d => d.Items.Count == 0);
        }

        if (removedLines > 0 || removedDossiers > 0)
        {
            auditLog.Record("Kinh doanh", "Hồ sơ mua bán", "Xóa đồng bộ theo sản phẩm", $"SKU {sku}: đã gỡ {removedLines} dòng hàng và xóa {removedDossiers} hồ sơ trống");
        }

        return Task.FromResult(removedLines);
    }
}

