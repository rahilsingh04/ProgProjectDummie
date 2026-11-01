using SmartX.Api.Models;

namespace SmartX.Api.Services;


/// In-memory data engine for the ingestion gateway (a real deployment would swap  the backing collections for a database/queue, but the data-structure wor required by the assignment lives here regardless of storage).

public class TelemetryStore
{
    private readonly object _lock = new();
    private readonly List<SensorProfile> _sensors = new();
    private readonly List<SensorReading> _readingLog = new();
    private readonly RecursiveDeploymentValidator _validator;

  
    // Raw telemetry arrives in fixed-size batches per polling cycle (one row per batch, one column per reading in that batch). Because not every device reports every cycle, batches are naturally ragged - hence a *jagged* array (float[][]) rather than a rectangular float[,]. 
    private float[][] _rawHistoricalBatches = Array.Empty<float[]>();

    public TelemetryStore()
    {
        _validator = new RecursiveDeploymentValidator(RecursiveDeploymentValidator.BuildDefaultFacilityTree());
        SeedMockData();
    }

    public DeploymentNode FacilityTree => RecursiveDeploymentValidator.BuildDefaultFacilityTree();

    public IReadOnlyList<SensorProfile> Sensors
    {
        get { lock (_lock) return _sensors.ToList(); }
    }

    public IReadOnlyList<SensorReading> RecentReadings(int take = 50)
    {
        lock (_lock) return _readingLog.TakeLast(take).ToList();
    }

    public (bool ok, string message) RegisterSensor(SensorProfile profile)
    {
        var valid = _validator.IsValidPath(profile.DeploymentPath, out var message);
        profile.IsValidated = valid;

        if (!valid) return (false, message);

        lock (_lock) _sensors.Add(profile);
        return (true, message);
    }

    public SensorProfile? FindSensor(string id)
    {
        lock (_lock) return _sensors.FirstOrDefault(s => s.Id == id);
    }

    public void AttachFile(string sensorId, AttachedFile file)
    {
        lock (_lock)
        {
            var sensor = _sensors.FirstOrDefault(s => s.Id == sensorId);
            sensor?.Attachments.Add(file);
        }
    }

    /// Ingests one generic TelemetryPacket (float, int or bool), converts it into a comparable SensorReading for aggregation/alerting, and appends it to
    
    
    public SensorReading IngestFloat(TelemetryPacket<float> packet)
    {
        var reading = new SensorReading(packet.DeviceId, packet.Value, "unit", packet.Timestamp);
        RecordReading(packet.DeviceId, reading);
        return reading;
    }

    public SensorReading IngestInt(TelemetryPacket<int> packet)
    {
        var reading = new SensorReading(packet.DeviceId, packet.Value, "unit", packet.Timestamp);
        RecordReading(packet.DeviceId, reading);
        return reading;
    }

    public SensorReading IngestBool(TelemetryPacket<bool> packet)
    {
        var reading = new SensorReading(packet.DeviceId, packet.Value ? 1 : 0, "state", packet.Timestamp);
        RecordReading(packet.DeviceId, reading);
        return reading;
    }

    private void RecordReading(string deviceId, SensorReading reading)
    {
        lock (_lock)
        {
            _readingLog.Add(reading);
            var sensor = _sensors.FirstOrDefault(s => s.MacAddress == deviceId || s.Id == deviceId);
            if (sensor is not null)
            {
                sensor.RecentValues.Add(reading.Value);
                if (sensor.RecentValues.Count > 30)
                    sensor.RecentValues.RemoveAt(0);
            }
        }
    }

    /// <summary>
    /// Demonstrates the jagged-array -> List&lt;T&gt; pipeline requirement: builds a
    /// ragged batch of historical readings (rows of varying length, as would arrive
    /// from a real mesh where not every node reports every cycle), then flattens the
    /// batch into the optimised reading log.
    /// </summary>
    public void IngestHistoricalBatch(float[][] jaggedBatch)
    {
        lock (_lock)
        {
            _rawHistoricalBatches = Combine(_rawHistoricalBatches, jaggedBatch);

            for (int row = 0; row < jaggedBatch.Length; row++)
            {
                for (int col = 0; col < jaggedBatch[row].Length; col++)
                {
                    var deviceId = $"BATCH-{row:D2}";
                    _readingLog.Add(new SensorReading(deviceId, jaggedBatch[row][col], "raw"));
                }
            }
        }
    }

    private static float[][] Combine(float[][] existing, float[][] extra)
    {
        var combined = new float[existing.Length + extra.Length][];
        Array.Copy(existing, combined, existing.Length);
        Array.Copy(extra, 0, combined, existing.Length, extra.Length);
        return combined;
    }

   
    /// Seeds the store with mock sensors + a jagged batch of historical telemetry so the ingestion pipeline and dashboard can be demonstrated under load without  physical ESP32 hardware, per the assignment's data-seeding note.
  
    private void SeedMockData()
    {
        var rnd = new Random(42);

        var seedSensors = new[]
        {
            ("AA:BB:CC:00:00:01", "Facility A/Zone 1/Sub-Zone A", SensorCategory.Environmental),
            ("AA:BB:CC:00:00:02", "Facility A/Zone 1/Sub-Zone B", SensorCategory.PowerConsumption),
            ("AA:BB:CC:00:00:03", "Facility A/Zone 1/Sub-Zone B", SensorCategory.Actuator),
            ("AA:BB:CC:00:00:04", "Facility A/Zone 2/Sub-Zone C", SensorCategory.Environmental),
            ("AA:BB:CC:00:00:05", "Facility A/Zone 2/Sub-Zone C", SensorCategory.PowerConsumption),
            ("AA:BB:CC:00:00:06", "Facility A/Zone 1/Sub-Zone A", SensorCategory.Actuator),
        };

        foreach (var (mac, path, category) in seedSensors)
        {
            var profile = new SensorProfile
            {
                MacAddress = mac,
                Location = path.Split('/').Last(),
                Category = category,
                DeploymentPath = path
            };
            RegisterSensor(profile);

            for (int i = 0; i < 20; i++)
            {
                double baseValue = category switch
                {
                    SensorCategory.Environmental => 40 + rnd.NextDouble() * 10,
                    SensorCategory.PowerConsumption => 200 + rnd.NextDouble() * 50,
                    SensorCategory.Actuator => rnd.Next(0, 2),
                    _ => 0
                };
                if (i == 15 && category != SensorCategory.Actuator) baseValue *= 2.4;

                RecordReading(mac, new SensorReading(mac, baseValue, "unit",
                    DateTimeOffset.UtcNow.AddSeconds(-1 * (20 - i) * 5)));
            }
        }

        // Ragged (jagged) historical batch: row lengths intentionally vary, matching nodes that missed some polling cycles.
        var jagged = new float[][]
        {
            new float[] { 21.4f, 21.8f, 22.1f },
            new float[] { 220.5f, 219.9f },
            new float[] { 0f, 1f, 1f, 0f, 1f },
            new float[] { 44.2f }
        };
        IngestHistoricalBatch(jagged);
    }
}
