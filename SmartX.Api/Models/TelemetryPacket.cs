namespace SmartX.Api.Models;


public enum SensorCategory
{
    Environmental,
    PowerConsumption,
    Actuator
}


public enum ReadingType
{
    Float,
    Integer,
    Boolean
}


/// <typeparam name="T">A value-type reading, e.g. float, int or bool.</typeparam>
public class TelemetryPacket<T> where T : struct
{
    public Guid PacketId { get; init; } = Guid.NewGuid();
    public required string DeviceId { get; init; }
    public required ReadingType Type { get; init; }
    public required T Value { get; set; }
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;

    
    public bool IsValidated { get; set; }

    public override string ToString() =>
        $"[{Timestamp:HH:mm:ss}] {DeviceId} ({Type}) = {Value}";
}


public static class TelemetryPacketFactory
{
    public static object Create(string deviceId, ReadingType type, string rawValue) => type switch
    {
        ReadingType.Float => new TelemetryPacket<float>
        {
            DeviceId = deviceId,
            Type = type,
            Value = float.Parse(rawValue, System.Globalization.CultureInfo.InvariantCulture)
        },
        ReadingType.Integer => new TelemetryPacket<int>
        {
            DeviceId = deviceId,
            Type = type,
            Value = int.Parse(rawValue, System.Globalization.CultureInfo.InvariantCulture)
        },
        ReadingType.Boolean => new TelemetryPacket<bool>
        {
            DeviceId = deviceId,
            Type = type,
            Value = bool.Parse(rawValue)
        },
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}
