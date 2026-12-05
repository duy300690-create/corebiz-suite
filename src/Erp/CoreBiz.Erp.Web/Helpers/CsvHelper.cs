using System.Text;

namespace CoreBiz.Erp.Web.Helpers;

/// <summary>
/// Hỗ trợ xuất và nhập file CSV (mở trực tiếp bằng Excel không lỗi tiếng Việt).
/// </summary>
public static class CsvHelper
{
    public static string BuildCsv(IEnumerable<string> headers, IEnumerable<string[]> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", headers.Select(EscapeCell)));

        foreach (var row in rows)
        {
            sb.AppendLine(string.Join(",", row.Select(EscapeCell)));
        }

        return sb.ToString();
    }

    public static byte[] BuildCsvBytes(IEnumerable<string> headers, IEnumerable<string[]> rows)
    {
        var csv = BuildCsv(headers, rows);
        var preamble = Encoding.UTF8.GetPreamble();
        var body = Encoding.UTF8.GetBytes(csv);
        var result = new byte[preamble.Length + body.Length];
        Buffer.BlockCopy(preamble, 0, result, 0, preamble.Length);
        Buffer.BlockCopy(body, 0, result, preamble.Length, body.Length);
        return result;
    }

    public static List<string[]> ParseCsv(string content)
    {
        var rows = new List<string[]>();
        if (string.IsNullOrWhiteSpace(content)) return rows;

        var lines = content.Replace("\r\n", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        foreach (var line in lines)
        {
            rows.Add(ParseLine(line));
        }

        return rows;
    }

    private static string EscapeCell(string? value)
    {
        var text = value ?? string.Empty;
        if (text.Contains(',') || text.Contains('"') || text.Contains('\n'))
        {
            return $"\"{text.Replace("\"", "\"\"")}\"";
        }
        return text;
    }

    private static string[] ParseLine(string line)
    {
        var cells = new List<string>();
        var current = new StringBuilder();
        var inQuotes = false;

        for (var i = 0; i < line.Length; i++)
        {
            var ch = line[i];
            if (ch == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (ch == ',' && !inQuotes)
            {
                cells.Add(current.ToString().Trim());
                current.Clear();
            }
            else
            {
                current.Append(ch);
            }
        }

        cells.Add(current.ToString().Trim());
        return cells.ToArray();
    }
}

