using System.Text.Json;
using Microsoft.Maui.Storage;

namespace ShopMobileMaui.Services;

/// <summary>
/// Lightweight first-party analytics. Every conversion step is counted so the
/// admin dashboard can show a real funnel (not a mock screenshot).
/// Counts are persisted locally so the dashboard survives app restarts.
/// </summary>
public class AnalyticsService
{
    private const string StoreKey = "clicktn_analytics_v1";
    private static readonly JsonSerializerOptions Opt = new(JsonSerializerDefaults.Web);

    private readonly List<(string Event, string Data, DateTime At)> _events = new();
    private readonly Dictionary<string, int> _counts = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _gate = new();

    public AnalyticsService()
    {
        try
        {
            var json = Preferences.Get(StoreKey, "");
            if (string.IsNullOrWhiteSpace(json)) return;
            var saved = JsonSerializer.Deserialize<StoredAnalytics>(json, Opt);
            if (saved is null) return;
            foreach (var e in saved.Events.TakeLast(200))
                _events.Add((e.Event, e.Data, e.At));
            foreach (var pair in saved.Counts)
                _counts[pair.Key] = pair.Value;
        }
        catch
        {
            // Corrupt/old analytics must never block app startup.
        }
    }

    public IReadOnlyList<(string Event, string Data, DateTime At)> Events
    {
        get { lock (_gate) return _events.ToList(); }
    }

    public IReadOnlyDictionary<string, int> Counts
    {
        get { lock (_gate) return new Dictionary<string, int>(_counts); }
    }

    public int Count(string name)
    {
        lock (_gate) return _counts.TryGetValue(name, out var n) ? n : 0;
    }

    public void Track(string name, string data = "")
    {
        lock (_gate)
        {
            _events.Add((name, data, DateTime.Now));
            _counts[name] = _counts.TryGetValue(name, out var n) ? n + 1 : 1;
            if (_events.Count > 200) _events.RemoveAt(0);
        }
        Persist();
        System.Diagnostics.Debug.WriteLine($"[analytics] {name}: {data}");
    }

    public void Reset()
    {
        lock (_gate)
        {
            _events.Clear();
            _counts.Clear();
        }
        Persist();
    }

    private void Persist()
    {
        try
        {
            StoredAnalytics stored;
            lock (_gate)
            {
                stored = new StoredAnalytics
                {
                    Events = _events.Select(e => new StoredEvent { Event = e.Event, Data = e.Data, At = e.At }).ToList(),
                    Counts = new Dictionary<string, int>(_counts)
                };
            }
            Preferences.Set(StoreKey, JsonSerializer.Serialize(stored, Opt));
        }
        catch
        {
            // Analytics persistence is best-effort.
        }
    }

    public void TrackPage(string page) => Track("page_view", page);

    public static readonly string[] FunnelSteps =
    {
        "home_view", "product_view", "add_to_cart", "cart_view", "checkout_start", "purchase"
    };

    public IReadOnlyList<(string Step, int Count, double PercentFromTop, double StepRate)> Funnel()
    {
        var counts = Counts;
        var top = Math.Max(1, Count(FunnelSteps[0]));
        var result = new List<(string, int, double, double)>();
        int previous = 0;
        foreach (var step in FunnelSteps)
        {
            var n = counts.TryGetValue(step, out var v) ? v : 0;
            var fromTop = n * 100.0 / top;
            var stepRate = previous == 0 ? (n > 0 ? 100.0 : 0.0) : n * 100.0 / previous;
            result.Add((step, n, Math.Min(100, fromTop), Math.Min(100, stepRate)));
            previous = n;
        }
        return result;
    }

    public double ConversionRate
    {
        get
        {
            var entries = Math.Max(1, Count(FunnelSteps[0]));
            return Count("purchase") * 100.0 / entries;
        }
    }

    private sealed class StoredAnalytics
    {
        public List<StoredEvent> Events { get; set; } = new();
        public Dictionary<string, int> Counts { get; set; } = new();
    }

    private sealed class StoredEvent
    {
        public string Event { get; set; } = "";
        public string Data { get; set; } = "";
        public DateTime At { get; set; }
    }
}
