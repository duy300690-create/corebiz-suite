namespace CoreBiz.Shared.Contracts.Erp;

public class DashboardSummaryDto
{
    public decimal MonthlyRevenue { get; set; }
    public decimal MonthlyExpense { get; set; }
    public decimal EstimatedProfit => MonthlyRevenue - MonthlyExpense;
    public int ActiveProductionOrders { get; set; }
    public int PendingSalesOrders { get; set; }
    public int LowStockCount { get; set; }
    public int TotalEmployees { get; set; }
    public List<MonthlyRevenuePointDto> RevenueSeries { get; set; } = [];
    public List<CategoryRevenueDto> RevenueByCategory { get; set; } = [];
}

public class MonthlyRevenuePointDto
{
    public string MonthLabel { get; set; } = string.Empty;
    public double RevenueMillions { get; set; }
    public double ExpenseMillions { get; set; }
}

public class CategoryRevenueDto
{
    public string CategoryName { get; set; } = string.Empty;
    public double SharePercent { get; set; }
}
