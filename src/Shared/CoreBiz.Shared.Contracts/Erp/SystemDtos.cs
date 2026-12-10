namespace CoreBiz.Shared.Contracts.Erp;

public class AuditLogDto
{
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string Actor { get; set; } = "Admin";
    public string Module { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
}

public class GlobalCodeSearchResultDto
{
    public string Code { get; set; } = string.Empty;
    public string ModuleName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
}
