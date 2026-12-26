using System.IO;
using System.Text.Json;

namespace DataKanaEwa.Services;

/// <summary>Stores one user-configured mobile data package and its measured traffic usage.</summary>
public sealed class PackageTracker
{
    private readonly string _path;
    private PackagePlan? _current;
    private bool _dirty;

    public PackageTracker()
    {
        var directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "DataKanaEwa");
        Directory.CreateDirectory(directory);
        _path = Path.Combine(directory, "package.json");
        Load();
    }

    public PackagePlan? Current => _current;

    public void Start(decimal allowanceGb, int validityDays)
    {
        if (allowanceGb <= 0) throw new ArgumentOutOfRangeException(nameof(allowanceGb));
        if (validityDays is < 1 or > 365) throw new ArgumentOutOfRangeException(nameof(validityDays));

        var bytes = allowanceGb * 1024m * 1024m * 1024m;
        if (bytes > long.MaxValue) throw new ArgumentOutOfRangeException(nameof(allowanceGb));

        var now = DateTimeOffset.Now;
        _current = new PackagePlan
        {
            AllowanceGb = allowanceGb,
            AllowanceBytes = decimal.ToInt64(decimal.Round(bytes, 0, MidpointRounding.AwayFromZero)),
            UsedBytes = 0,
            ValidityDays = validityDays,
            StartedAt = now,
            ExpiresAt = now.AddDays(validityDays)
        };
        _dirty = true;
        Save();
    }

    public void AddUsage(long bytes)
    {
        if (bytes <= 0 || _current is null || DateTimeOffset.Now >= _current.ExpiresAt)
            return;

        _current.UsedBytes = _current.UsedBytes > long.MaxValue - bytes
            ? long.MaxValue
            : _current.UsedBytes + bytes;
        _dirty = true;
    }

    public void Save()
    {
        if (!_dirty) return;
        try
        {
            var temporaryPath = _path + ".tmp";
            File.WriteAllText(temporaryPath, JsonSerializer.Serialize(_current));
            File.Move(temporaryPath, _path, true);
            _dirty = false;
        }
        catch
        {
            // Retry on the next timer tick or shutdown.
        }
    }

    private void Load()
    {
        try
        {
            if (!File.Exists(_path)) return;
            _current = JsonSerializer.Deserialize<PackagePlan>(File.ReadAllText(_path));
            if (_current is not null &&
                (_current.AllowanceBytes <= 0 || _current.ExpiresAt <= _current.StartedAt))
                _current = null;
        }
        catch
        {
            try { File.Copy(_path, _path + ".bak", true); } catch { }
            _current = null;
        }
    }
}

public sealed class PackagePlan
{
    public decimal AllowanceGb { get; set; }
    public long AllowanceBytes { get; set; }
    public long UsedBytes { get; set; }
    public int ValidityDays { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
}
