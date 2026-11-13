namespace SmartX.Api.Models;


public readonly struct SensorReading : IEquatable<SensorReading>, IComparable<SensorReading>
{
    public string DeviceId { get; }
    public double Value { get; }
    public string Unit { get; }
    public DateTimeOffset CapturedAt { get; }

    public SensorReading(string deviceId, double value, string unit, DateTimeOffset? capturedAt = null)
    {
        DeviceId = deviceId;
        Value = value;
        Unit = unit;
        CapturedAt = capturedAt ?? DateTimeOffset.UtcNow;
    }

    public static SensorReading operator +(SensorReading a, SensorReading b)
        => new($"{a.DeviceId}+{b.DeviceId}", a.Value + b.Value, a.Unit);

    public static SensorReading operator -(SensorReading a, SensorReading b)
        => new($"{a.DeviceId}-{b.DeviceId}", a.Value - b.Value, a.Unit);

    public static bool operator ==(SensorReading a, SensorReading b) => a.Equals(b);
    public static bool operator !=(SensorReading a, SensorReading b) => !a.Equals(b);

    public static bool operator >(SensorReading a, SensorReading b) => a.Value > b.Value;
    public static bool operator <(SensorReading a, SensorReading b) => a.Value < b.Value;
    public static bool operator >=(SensorReading a, SensorReading b) => a.Value >= b.Value;
    public static bool operator <=(SensorReading a, SensorReading b) => a.Value <= b.Value;

    public bool Equals(SensorReading other) =>
        DeviceId == other.DeviceId && Value.Equals(other.Value) && Unit == other.Unit;

    public override bool Equals(object? obj) => obj is SensorReading other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(DeviceId, Value, Unit);

    public int CompareTo(SensorReading other) => Value.CompareTo(other.Value);

    public override string ToString() => $"{DeviceId}: {Value:F2}{Unit} @ {CapturedAt:HH:mm:ss}";
}
