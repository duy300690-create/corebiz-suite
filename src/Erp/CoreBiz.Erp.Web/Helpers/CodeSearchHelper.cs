namespace CoreBiz.Erp.Web.Helpers;

/// <summary>
/// Hỗ trợ tìm kiếm nhanh theo Mã (ưu tiên khớp chính xác mã -> bắt đầu bằng mã -> chứa mã -> chứa tên/mô tả).
/// </summary>
public static class CodeSearchHelper
{
    public static int GetMatchRank(string? code, string? keyword, params string?[] otherFields)
    {
        if (string.IsNullOrWhiteSpace(keyword)) return 0;

        var query = keyword.Trim();
        var itemCode = code ?? string.Empty;

        // 1. Khớp chính xác mã (nhanh nhất, lên đầu danh sách)
        if (itemCode.Equals(query, StringComparison.OrdinalIgnoreCase)) return 0;

        // 2. Mã bắt đầu bằng từ khóa (gõ vài ký tự đầu là ra ngay)
        if (itemCode.StartsWith(query, StringComparison.OrdinalIgnoreCase)) return 1;

        // 3. Mã chứa từ khóa
        if (itemCode.Contains(query, StringComparison.OrdinalIgnoreCase)) return 2;

        // 4. Các trường thông tin khác (tên, SĐT, ghi chú...)
        foreach (var field in otherFields)
        {
            if (!string.IsNullOrWhiteSpace(field) &&
                field.Contains(query, StringComparison.OrdinalIgnoreCase))
            {
                return 3;
            }
        }

        return int.MaxValue;
    }

    public static List<T> FilterAndRank<T>(
        IEnumerable<T> source,
        string? keyword,
        Func<T, string?> codeSelector,
        params Func<T, string?>[] textSelectors)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return source.ToList();
        }

        var matched = new List<(int Rank, string Code, T Item)>();
        foreach (var item in source)
        {
            var code = codeSelector(item);
            var texts = new string?[textSelectors.Length];
            for (var i = 0; i < textSelectors.Length; i++)
            {
                texts[i] = textSelectors[i](item);
            }

            var rank = GetMatchRank(code, keyword, texts);
            if (rank < int.MaxValue)
            {
                matched.Add((rank, code ?? string.Empty, item));
            }
        }

        return matched
            .OrderBy(x => x.Rank)
            .ThenBy(x => x.Code, StringComparer.OrdinalIgnoreCase)
            .Select(x => x.Item)
            .ToList();
    }
}

