using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class DashboardService(
    IInventoryService inventoryService,
    IProductionService productionService,
    ISalesOrderService salesOrderService,
    IHrService hrService,
    IAccountingService accountingService) : IDashboardService
{
    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        var stocks = await inventoryService.GetStocksAsync();
        var orders = await productionService.GetAllAsync();
        var sales = await salesOrderService.GetAllAsync();
        var employees = await hrService.GetAllAsync();
        var vouchers = await accountingService.GetAllAsync();

        var extraRevenue = vouchers.Where(v => v.Type == "Phiếu thu").Sum(v => v.Amount);
        var extraExpense = vouchers.Where(v => v.Type == "Phiếu chi").Sum(v => v.Amount);
        var currentMonthRevMillions = Math.Round((double)((450_000_000m + extraRevenue) / 1_000_000m), 1);
        var currentMonthExpMillions = Math.Round((double)((280_000_000m + extraExpense) / 1_000_000m), 1);

        return new DashboardSummaryDto
        {
            MonthlyRevenue = 450_000_000m + extraRevenue,
            MonthlyExpense = 280_000_000m + extraExpense,
            ActiveProductionOrders = orders.Count(o => o.Status != "Hoàn thành"),
            PendingSalesOrders = sales.Count(s => s.Status != "Hoàn tất"),
            LowStockCount = stocks.Count(s => s.QuantityOnHand <= s.MinStockLevel),
            TotalEmployees = employees.Count,
            RevenueSeries =
            [
                new() { MonthLabel = "T7", RevenueMillions = 380, ExpenseMillions = 250 },
                new() { MonthLabel = "T8", RevenueMillions = 425, ExpenseMillions = 270 },
                new() { MonthLabel = "T9", RevenueMillions = 410, ExpenseMillions = 260 },
                new() { MonthLabel = "T10", RevenueMillions = 495, ExpenseMillions = 305 },
                new() { MonthLabel = "T11", RevenueMillions = 560, ExpenseMillions = 335 },
                new() { MonthLabel = "T12", RevenueMillions = currentMonthRevMillions, ExpenseMillions = currentMonthExpMillions }
            ],
            RevenueByCategory =
            [
                new() { CategoryName = "Cơ khí CNC", SharePercent = 44 },
                new() { CategoryName = "Tủ điện & Vỏ máy", SharePercent = 31 },
                new() { CategoryName = "Kết cấu thép", SharePercent = 17 },
                new() { CategoryName = "Dịch vụ gia công", SharePercent = 8 }
            ]
        };
    }
}
