using System.IO;
using System.Text.Json;

namespace ConnAnalysis;

public static class SettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private static string SettingsFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ConnAnalysis",
        "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsFilePath))
            {
                var json = File.ReadAllText(SettingsFilePath);
                var stored = JsonSerializer.Deserialize<AppSettingsDto>(json);
                var loaded = ToSettings(stored);
                if (loaded is not null)
                {
                    return loaded;
                }
            }
        }
        catch
        {
        }

        var defaults = CreateDefaultSettings();
        Save(defaults);
        return defaults;
    }

    public static void Save(AppSettings settings)
    {
        var folder = Path.GetDirectoryName(SettingsFilePath);
        if (!string.IsNullOrWhiteSpace(folder))
        {
            Directory.CreateDirectory(folder);
        }

        var dto = new AppSettingsDto
        {
            DefaultWireSpec = settings.DefaultWireSpec,
            MatchRules = settings.MatchRules
                .Select(x => new MatchRuleDto
                {
                    Keyword = x.Keyword,
                    Note = x.Note,
                    WireSpec = x.WireSpec
                })
                .ToList()
        };

        var json = JsonSerializer.Serialize(dto, JsonOptions);
        File.WriteAllText(SettingsFilePath, json);
    }

    private static AppSettings CreateDefaultSettings()
    {
        var defaults = new AppSettings();
        defaults.MatchRules.Add(new MatchRule { Keyword = "U", Note = "电压", WireSpec = "1.5" });
        defaults.MatchRules.Add(new MatchRule { Keyword = "I", Note = "电流", WireSpec = "2.5" });
        defaults.MatchRules.Add(new MatchRule { Keyword = "TD", Note = "通讯", WireSpec = "四芯屏蔽双绞线" });
        defaults.MatchRules.Add(new MatchRule { Keyword = "TXD", Note = "通讯", WireSpec = "四芯屏蔽双绞线" });
        defaults.MatchRules.Add(new MatchRule { Keyword = "QD", Note = "强电", WireSpec = "1.5" });

        return defaults;
    }

    private static AppSettings? ToSettings(AppSettingsDto? dto)
    {
        if (dto is null)
        {
            return null;
        }

        var settings = new AppSettings
        {
            DefaultWireSpec = string.IsNullOrWhiteSpace(dto.DefaultWireSpec) ? "1.5" : dto.DefaultWireSpec
        };

        if (dto.MatchRules is null)
        {
            return settings;
        }

        foreach (var item in dto.MatchRules)
        {
            if (item is null)
            {
                continue;
            }

            settings.MatchRules.Add(new MatchRule
            {
                Keyword = item.Keyword ?? string.Empty,
                Note = item.Note ?? string.Empty,
                WireSpec = item.WireSpec ?? string.Empty
            });
        }

        return settings;
    }

    private sealed class AppSettingsDto
    {
        public string? DefaultWireSpec { get; set; }

        public List<MatchRuleDto>? MatchRules { get; set; }
    }

    private sealed class MatchRuleDto
    {
        public string? Keyword { get; set; }

        public string? Note { get; set; }

        public string? WireSpec { get; set; }
    }
}
