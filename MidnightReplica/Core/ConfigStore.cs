using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using MidnightReplica.Models;

namespace MidnightReplica.Core;

/// <summary>File in the config folder as shown on the Configs page.</summary>
public sealed record StoredConfigInfo(string Name, string FilePath, DateTime SavedUtc, string Modified);

/// <summary>Reads and writes named config snapshots as JSON files in the "config" folder next to the application.</summary>
public sealed class ConfigStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNameCaseInsensitive = true
    };

    public ConfigStore(string? directory = null)
    {
        Directory = directory ?? Path.Combine(AppContext.BaseDirectory, "config");
    }

    public string Directory { get; }

    public IReadOnlyList<StoredConfigInfo> List()
    {
        if (!System.IO.Directory.Exists(Directory))
        {
            return Array.Empty<StoredConfigInfo>();
        }

        var result = new List<StoredConfigInfo>();
        foreach (var file in System.IO.Directory.EnumerateFiles(Directory, "*.json"))
        {
            try
            {
                var snapshot = Load(file);
                if (snapshot is null)
                {
                    continue;
                }

                var written = File.GetLastWriteTimeUtc(file);
                var saved = DateTime.TryParse(snapshot.SavedAt, CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind, out var parsed)
                    ? parsed
                    : written;
                var name = string.IsNullOrWhiteSpace(snapshot.Name)
                    ? Path.GetFileNameWithoutExtension(file)
                    : snapshot.Name;
                var modified = saved.ToLocalTime().ToString("d.M.yyyy", CultureInfo.InvariantCulture);
                result.Add(new StoredConfigInfo(name, file, saved, modified));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                // Unreadable or corrupt file: skip it instead of breaking the whole list.
            }
        }

        return result.OrderByDescending(c => c.SavedUtc).ToList();
    }

    public ConfigSnapshot? Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return null;
        }

        var json = File.ReadAllText(filePath, Encoding.UTF8);
        return JsonSerializer.Deserialize<ConfigSnapshot>(json, JsonOptions);
    }

    public string? ValidateName(string name)
    {
        var trimmed = (name ?? string.Empty).Trim();
        if (trimmed.Length == 0)
        {
            return "Enter a config name.";
        }

        if (trimmed.Length > 48)
        {
            return "The name must be 48 characters or fewer.";
        }

        if (trimmed.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            return "The name contains characters that cannot be used in a file name.";
        }

        if (trimmed.EndsWith('.'))
        {
            return "The name cannot end with a dot.";
        }

        if (NameExists(trimmed))
        {
            return "A config with this name already exists.";
        }

        return null;
    }

    public bool NameExists(string name)
    {
        var trimmed = name.Trim();
        return List().Any(c => string.Equals(c.Name, trimmed, StringComparison.OrdinalIgnoreCase)) ||
               File.Exists(Path.Combine(Directory, trimmed + ".json"));
    }

    public string SaveNew(string name, ConfigSnapshot snapshot)
    {
        var error = ValidateName(name);
        if (error is not null)
        {
            throw new InvalidOperationException(error);
        }

        var trimmed = name.Trim();
        snapshot.Name = trimmed;
        snapshot.SavedAt = DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture);
        System.IO.Directory.CreateDirectory(Directory);
        var path = Path.Combine(Directory, trimmed + ".json");
        File.WriteAllText(path, JsonSerializer.Serialize(snapshot, JsonOptions), new UTF8Encoding(false));
        return path;
    }

    public void Overwrite(string filePath, ConfigSnapshot snapshot)
    {
        snapshot.SavedAt = DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture);
        System.IO.Directory.CreateDirectory(Directory);
        File.WriteAllText(filePath, JsonSerializer.Serialize(snapshot, JsonOptions), new UTF8Encoding(false));
    }

    public void Delete(string filePath)
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}
