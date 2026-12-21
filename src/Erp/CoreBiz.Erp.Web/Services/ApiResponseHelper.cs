using System.Text.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public static class ApiResponseHelper
{
    /// <summary>
    /// Đọc kết quả thao tác từ API mà không throw exception (dùng cho các luồng nghiệp vụ như Xóa / Kiểm tra ràng buộc).
    /// </summary>
    public static async Task<KetQuaThaoTac> ReadResultAsync(HttpResponseMessage response, CancellationToken cancellationToken = default)
    {
        if (response.IsSuccessStatusCode)
            return KetQuaThaoTac.Ok();

        var raw = (await response.Content.ReadAsStringAsync(cancellationToken)).Trim();
        var message = ExtractMessage(raw);
        if (string.IsNullOrWhiteSpace(message))
        {
            message = $"Yêu cầu không thành công (HTTP {(int)response.StatusCode} {response.ReasonPhrase}).";
        }

        return KetQuaThaoTac.Loi(message);
    }

    public static async Task EnsureSuccessOrThrowAsync(HttpResponseMessage response, CancellationToken cancellationToken = default)
    {
        var kq = await ReadResultAsync(response, cancellationToken);
        if (!kq.ThanhCong)
            throw new InvalidOperationException(kq.ThongBao);
    }

    private static string ExtractMessage(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;

        if (raw.StartsWith('{'))
        {
            try
            {
                using var doc = JsonDocument.Parse(raw);
                var root = doc.RootElement;
                if (root.TryGetProperty("message", out var msg) && msg.ValueKind == JsonValueKind.String)
                    return msg.GetString() ?? string.Empty;
                if (root.TryGetProperty("thongBao", out var tb) && tb.ValueKind == JsonValueKind.String)
                    return tb.GetString() ?? string.Empty;
                if (root.TryGetProperty("detail", out var detail) && detail.ValueKind == JsonValueKind.String)
                    return detail.GetString() ?? string.Empty;
                if (root.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String)
                    return title.GetString() ?? string.Empty;
            }
            catch (JsonException)
            {
                // Giữ nguyên nội dung gốc nếu không phải JSON hợp lệ
            }
        }

        return raw.Trim('"');
    }
}
