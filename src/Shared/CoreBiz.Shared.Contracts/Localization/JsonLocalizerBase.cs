using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;

namespace CoreBiz.Shared.Contracts.Localization;

/// <summary>
/// Lõi đa ngôn ngữ dùng chung cho toàn bộ các ứng dụng Web (đọc Resources/{vi,en,zh}.json, tự động cache và nạp lại khi file thay đổi).
/// </summary>
public abstract class JsonLocalizerBase(string contentRootPath, IReadOnlyDictionary<string, string>? valueKeyMap = null)
{
    private readonly ConcurrentDictionary<string, (DateTime LastWriteUtc, Dictionary<string, string> Data)> _cache = new();
    private readonly IReadOnlyDictionary<string, string> _valueKeyMap = valueKeyMap ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    public string CurrentCulture
    {
        get
        {
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
            return lang is "en" or "zh" ? lang : "vi";
        }
    }

    public string this[string key] => GetString(key);

    public string MapValue(string? rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue)) return string.Empty;
        return _valueKeyMap.TryGetValue(rawValue.Trim(), out var key)
            ? GetString(key)
            : rawValue;
    }

    public string GetString(string key)
    {
        var lang = CurrentCulture;
        var dict = LoadDictionary(lang);
        if (dict.TryGetValue(key, out var value) && !string.IsNullOrEmpty(value))
            return value;

        if (lang != "vi")
        {
            var fallback = LoadDictionary("vi");
            if (fallback.TryGetValue(key, out var viValue) && !string.IsNullOrEmpty(viValue))
                return viValue;
        }

        return key;
    }

    private Dictionary<string, string> LoadDictionary(string lang)
    {
        var filePath = Path.Combine(contentRootPath, "Resources", $"{lang}.json");
        if (!File.Exists(filePath)) return [];

        var lastWrite = File.GetLastWriteTimeUtc(filePath);
        if (_cache.TryGetValue(lang, out var cached) && cached.LastWriteUtc == lastWrite)
            return cached.Data;

        var json = File.ReadAllText(filePath);
        var data = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? [];
        _cache[lang] = (lastWrite, data);
        return data;
    }
}

