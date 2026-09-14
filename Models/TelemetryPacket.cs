namespace SmartX.Api.Models;


/// The sensor categories a Smart-X node can report. Kept as an enum (not a string) so the ingestion pipeline never pays a parsing/boxing cost to classify a packet.

public enum SensorCategory
{
    Environmental,
    PowerConsumption,
    Actuator
}

/// The physical/logical value kind carried by a packet. Recorded explicitly so the  API can tell callers what <see cref="TelemetryPacket{T}.Value"/> actually holds  without runtime type inspection (reflection) on the hot ingestion path.
public enum ReadingType
{
    Float,
    Integer,
    Boolean
}


/// <typeparam name="T">A value-type reading  float, int or bool.</typeparam>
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

/// Non-generic helper so the API layer can build/describe a packet of the right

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
