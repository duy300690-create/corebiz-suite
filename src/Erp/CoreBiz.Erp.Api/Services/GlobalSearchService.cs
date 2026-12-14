using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class GlobalSearchService(
    IProductService productService,
    ISalesOrderService salesOrderService,
    ICustomerService customerService,
    IProductionService productionService,
    IPurchasingService purchasingService,
    IAccountingService accountingService,
    IHrService hrService,
    IPayrollService payrollService,
    ITradeDossierService tradeDossierService,
    IInvoiceService invoiceService) : IGlobalSearchService
{
    public async Task<IReadOnlyList<GlobalCodeSearchResultDto>> SearchByCodeAsync(string keyword, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(keyword)) return [];

        var q = keyword.Trim();
        var results = new List<(int Rank, GlobalCodeSearchResultDto Item)>();

        void AddIfMatch(string code, string module, string title, string subtitle, string route)
        {
            var rank = GetMatchRank(code, title, q);
            if (rank < int.MaxValue)
            {
                results.Add((rank, new GlobalCodeSearchResultDto
                {
                    Code = code,
                    ModuleName = module,
                    Title = title,
                    Subtitle = subtitle,
                    Route = route
                }));
            }
        }

        foreach (var p in await productService.GetAllAsync(cancellationToken))
            AddIfMatch(p.Sku, "Sản phẩm", p.Name, $"{p.Category} • {p.SalePrice:N0} đ", $"/Products?code={Uri.EscapeDataString(p.Sku)}");

        foreach (var o in await salesOrderService.GetAllAsync(cancellationToken))
            AddIfMatch(o.OrderCode, "Đơn bán hàng", o.CustomerName, $"{o.TotalAmount:N0} đ • {o.Status}", $"/SalesOrders?code={Uri.EscapeDataString(o.OrderCode)}");

        foreach (var c in await customerService.GetAllAsync(cancellationToken))
            AddIfMatch(c.CustomerCode, "Khách hàng", c.CompanyName, $"{c.ContactPerson} • {c.Phone}", $"/Customers?code={Uri.EscapeDataString(c.CustomerCode)}");

        foreach (var prod in await productionService.GetAllAsync(cancellationToken))
            AddIfMatch(prod.OrderCode, "Sản xuất", prod.ProductName, $"{prod.Workshop} • {prod.Status}", $"/Production?code={Uri.EscapeDataString(prod.OrderCode)}");

        foreach (var po in await purchasingService.GetOrdersAsync(cancellationToken))
            AddIfMatch(po.PoCode, "Mua hàng (PO)", po.SupplierName, $"{po.TotalAmount:N0} đ • {po.Status}", $"/Purchasing?code={Uri.EscapeDataString(po.PoCode)}");

        foreach (var v in await accountingService.GetAllAsync(cancellationToken))
            AddIfMatch(v.VoucherCode, "Kế toán", $"{v.Type}: {v.Description}", $"{v.Amount:N0} đ • {v.Status}", $"/Accounting?code={Uri.EscapeDataString(v.VoucherCode)}");

        foreach (var e in await hrService.GetAllAsync(cancellationToken))
            AddIfMatch(e.EmployeeCode, "Nhân sự", e.FullName, $"{e.Department} • {e.Position}", $"/Hr?code={Uri.EscapeDataString(e.EmployeeCode)}");

        foreach (var pay in await payrollService.GetAllAsync(cancellationToken))
            AddIfMatch(pay.PayrollCode, "Tiền lương", pay.EmployeeName, $"Kỳ {pay.Period} • {pay.NetSalary:N0} đ", $"/Payroll?code={Uri.EscapeDataString(pay.PayrollCode)}");

        foreach (var d in await tradeDossierService.GetAllAsync(cancellationToken))
            AddIfMatch(d.DossierCode, "Hồ sơ mua bán", d.Title, $"{d.PartnerName} • {d.GrandTotal:N0} đ", $"/TradeDossiers?code={Uri.EscapeDataString(d.DossierCode)}");

        foreach (var inv in await invoiceService.GetAllAsync(cancellationToken: cancellationToken))
            AddIfMatch(inv.InvoiceCode, "Hóa đơn", inv.CustomerName, $"{inv.InvoiceDate:dd/MM/yyyy} • {inv.TotalAmount:N0} đ", $"/Invoices?code={Uri.EscapeDataString(inv.InvoiceCode)}");

        return results
            .OrderBy(r => r.Rank)
            .ThenBy(r => r.Item.Code, StringComparer.OrdinalIgnoreCase)
            .Take(20)
            .Select(r => r.Item)
            .ToList();
    }

    private static int GetMatchRank(string code, string title, string query)
    {
        if (code.Equals(query, StringComparison.OrdinalIgnoreCase)) return 0;
        if (code.StartsWith(query, StringComparison.OrdinalIgnoreCase)) return 1;
        if (code.Contains(query, StringComparison.OrdinalIgnoreCase)) return 2;
        if (title.Contains(query, StringComparison.OrdinalIgnoreCase)) return 3;
        return int.MaxValue;
    }
}

