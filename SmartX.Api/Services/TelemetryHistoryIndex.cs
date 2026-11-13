using System.Diagnostics;
using SmartX.Api.Collections;
using SmartX.Api.Models;

namespace SmartX.Api.Services;

public class TelemetryHistoryIndex
{
    private const int MaxPerDevice = 20000;

    private readonly object _gate = new();
    private readonly Dictionary<string, AvlTree<long, SensorReading>> _trees =
        new(StringComparer.OrdinalIgnoreCase);

    public void Add(string mac, SensorReading reading)
    {
        lock (_gate)
            AddUnlocked(mac, reading);
    }

    private void AddUnlocked(string mac, SensorReading reading)
    {
        if (!_trees.TryGetValue(mac, out var tree))
        {
            tree = new AvlTree<long, SensorReading>();
            _trees[mac] = tree;
        }

        var key = reading.CapturedAt.UtcTicks;
        while (tree.ContainsKey(key))
            key++;

        tree.Insert(key, reading);

        while (tree.Count > MaxPerDevice && tree.TryGetMin(out var oldest, out _))
            tree.Remove(oldest);
    }

    public int Size(string mac)
    {
        lock (_gate)
            return _trees.TryGetValue(mac, out var tree) ? tree.Count : 0;
    }

    public HistoryRangeResult Query(string mac, DateTimeOffset from, DateTimeOffset to, int take)
    {
        var result = new HistoryRangeResult { Mac = mac, From = from, To = to };

        lock (_gate)
        {
            if (!_trees.TryGetValue(mac, out var tree))
                return result;

            var timer = Stopwatch.StartNew();
            var hits = tree.RangeQuery(from.UtcTicks, to.UtcTicks, out var visited);
            timer.Stop();

            result.TreeSize = tree.Count;
            result.TreeHeight = tree.Height;
            result.NodesVisited = visited;
            result.ElapsedMicroseconds = Math.Round(timer.Elapsed.TotalMilliseconds * 1000, 1);
            result.Total = hits.Count;

            if (hits.Count > 0)
            {
                result.Min = hits.Min(h => h.Value.Value);
                result.Max = hits.Max(h => h.Value.Value);
                result.Average = Math.Round(hits.Average(h => h.Value.Value), 2);
            }

            IEnumerable<KeyValuePair<long, SensorReading>> page = hits;
            if (take > 0 && hits.Count > take)
                page = hits.Skip(hits.Count - take); // keep the newest 'take' readings

            result.Points = page
                .Select(h => new HistoryPoint { Timestamp = h.Value.CapturedAt, Value = h.Value.Value })
                .ToList();
            result.Truncated = result.Points.Count < hits.Count;
        }

        return result;
    }

    
    public void SeedHistorical(string mac, SensorCategory category, DateTimeOffset end, int hours)
    {
        var stableSeed = 17;
        foreach (var ch in mac)
            stableSeed = unchecked(stableSeed * 31 + ch);

        var rnd = new Random(stableSeed);
        var count = hours * 120;

        lock (_gate)
        {
            for (var i = count; i >= 1; i--)
            {
                var time = end.AddSeconds(-30.0 * i);
                double value;
                string unit;

                switch (category)
                {
                    case SensorCategory.Environmental:
                        value = 42 + 6 * Math.Sin(i / 40.0) + (rnd.NextDouble() - 0.5) * 3;
                        if (i % 211 == 0) value = 17.5;       // one dry spell
                        else if (i % 173 == 0) value = 88;    // one wet spike
                        unit = "unit";
                        break;

                    case SensorCategory.PowerConsumption:
                        value = 220 + 40 * Math.Sin(i / 25.0) + (rnd.NextDouble() - 0.5) * 20;
                        if (i % 197 == 0) value = 540;        // one power spike
                        unit = "unit";
                        break;

                    default:
                        value = (i / 90) % 2 == 0 ? 1 : 0;
                        unit = "state";
                        break;
                }

                AddUnlocked(mac, new SensorReading(mac, Math.Round(value, 1), unit, time));
            }
        }
    }

    
    public BenchmarkResult Benchmark(int n)
    {
        n = Math.Clamp(n, 1000, 500_000);
        const int repeats = 100;

        var build = Stopwatch.StartNew();
        var tree = new AvlTree<long, double>();
        var list = new List<(long Ticks, double Value)>(n);
        var rnd = new Random(7);
        var start = DateTimeOffset.UtcNow.AddSeconds(-n).UtcTicks;

        for (var i = 0; i < n; i++)
        {
            var ticks = start + i * TimeSpan.TicksPerSecond;
            var value = 40 + rnd.NextDouble() * 10;
            tree.Insert(ticks, value);
            list.Add((ticks, value));
        }

        build.Stop();

        var from = start + (long)(n * 0.49) * TimeSpan.TicksPerSecond;
        var to = start + (long)(n * 0.51) * TimeSpan.TicksPerSecond;

        var avlHits = 0;
        var visited = 0;
        var avlTimer = Stopwatch.StartNew();
        for (var r = 0; r < repeats; r++)
        {
            var hits = tree.RangeQuery(from, to, out visited);
            avlHits = hits.Count;
        }

        avlTimer.Stop();

        var linearHits = 0;
        var linearTimer = Stopwatch.StartNew();
        for (var r = 0; r < repeats; r++)
        {
            linearHits = 0;
            foreach (var item in list)
            {
                if (item.Ticks >= from && item.Ticks <= to)
                    linearHits++;
            }
        }

        linearTimer.Stop();

        var avlMicro = avlTimer.Elapsed.TotalMilliseconds * 1000 / repeats;
        var linearMicro = linearTimer.Elapsed.TotalMilliseconds * 1000 / repeats;

        return new BenchmarkResult
        {
            N = n,
            WindowMatches = avlHits == linearHits ? avlHits : -1,
            TreeHeight = tree.Height,
            Rotations = tree.Rotations,
            Log2N = Math.Round(Math.Log2(n), 1),
            AvlNodesVisited = visited,
            LinearItemsScanned = n,
            AvlMicroseconds = Math.Round(avlMicro, 1),
            LinearMicroseconds = Math.Round(linearMicro, 1),
            SpeedUp = avlMicro > 0 ? Math.Round(linearMicro / avlMicro, 1) : 0,
            BuildMilliseconds = Math.Round(build.Elapsed.TotalMilliseconds, 1)
        };
    }
}
