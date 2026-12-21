namespace CoreBiz.Erp.Api.Data.Entities;

/// <summary>
/// Lớp cơ sở cho toàn bộ Entity trong CoreBiz ERP.
/// Khóa chính là `Key` (kiểu string 32 ký tự sinh từ Guid.NewGuid().ToString("N"), tự động tạo mới không trùng).
/// </summary>
public abstract class BaseEntity
{
    public string Key { get; set; } = GenerateNewKey();

    public static string GenerateNewKey() => Guid.NewGuid().ToString("N");

    public void EnsureKey()
    {
        if (string.IsNullOrWhiteSpace(Key))
        {
            Key = GenerateNewKey();
        }
    }
}
