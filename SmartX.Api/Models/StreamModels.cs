namespace SmartX.Api.Models;

public enum DeviceStatus
{
    Unknown = 0,
    Normal = 1,
    Warning = 2,
    Critical = 3,
    Disconnected = 4
}


public readonly record struct TelemetryEnvelope(
    long Sequence,
    string DeviceId,
    double Value,
    ReadingType Type,
    DateTimeOffset ReceivedAt,
    bool IsCritical,
    int Priority);

public record SubmitResult(long Sequence, bool Critical, int FifoDepth, int PriorityDepth);

public class DeviceLiveState
{
    public required string Mac { get; init; }
    public required SensorProfile Sensor { get; init; }
    public double LastValue { get; set; }
    public DateTimeOffset LastSeen { get; set; }
    public DeviceStatus Status { get; set; } = DeviceStatus.Unknown;
    public string StatusMessage { get; set; } = "Awaiting first packet";

    public bool HasLivePacket { get; set; }

    public long PacketCount { get; set; }
}

public class DeviceView
{
    public string Mac { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Location { get; set; } = "";
    public string DeploymentPath { get; set; } = "";
    public double Value { get; set; }
    public string Unit { get; set; } = "";
    public string Status { get; set; } = "";
    public string Message { get; set; } = "";
    public DateTimeOffset LastSeen { get; set; }
    public int SecondsSinceSeen { get; set; }
    public bool IsActuator { get; set; }
    public bool IsOn { get; set; }
    public long PacketCount { get; set; }
    public List<double> Spark { get; set; } = new();
}

public class HistoryPoint
{
    public DateTimeOffset Timestamp { get; set; }
    public double Value { get; set; }
}

public class AlertRecord
{
    public long Id { get; set; }
    public string Mac { get; set; } = "";
    public string DeviceName { get; set; } = "";
    public string Kind { get; set; } = "";
    public string Message { get; set; } = "";
    public double Value { get; set; }
    public DateTimeOffset RaisedAt { get; set; }

    public string Lane { get; set; } = "";

    public int BypassedQueueDepth { get; set; }
}

public class ProcessedEntry
{
    public long Sequence { get; set; }
    public string DeviceName { get; set; } = "";
    public double Value { get; set; }
    public string Lane { get; set; } = "";
    public DateTimeOffset ProcessedAt { get; set; }
}

public class ErrorStateView
{
    public string Key { get; set; } = "";
    public string Mac { get; set; } = "";
    public string DeviceName { get; set; } = "";
    public string Level { get; set; } = "";
}

public class DisconnectedView
{
    public string Mac { get; set; } = "";
    public string DeviceName { get; set; } = "";
}

public class AlertsView
{
    public List<ErrorStateView> ActiveErrors { get; set; } = new();
    public List<DisconnectedView> Disconnected { get; set; } = new();
    public List<AlertRecord> Log { get; set; } = new();
    public long DuplicatesSuppressed { get; set; }
}

public class StreamStats
{
    public int FifoDepth { get; set; }
    public int PriorityDepth { get; set; }
    public long Received { get; set; }
    public long Processed { get; set; }
    public long CriticalProcessed { get; set; }
    public long DuplicatesSuppressed { get; set; }
    public int ActiveErrorCount { get; set; }
    public int DisconnectedCount { get; set; }
    public int RegisteredDevices { get; set; }
    public int CommandStackDepth { get; set; }
    public int ReadingLogCount { get; set; }
    public int ReadingLogCapacity { get; set; }
    public List<ProcessedEntry> RecentProcessed { get; set; } = new();
}

public class CommandChange
{
    public string Mac { get; set; } = "";
    public string DeviceName { get; set; } = "";
    public double Before { get; set; }
    public double After { get; set; }
}

public class CommandRecord
{
    public long Id { get; set; }
    public string Target { get; set; } = "";
    public string TargetLabel { get; set; } = "";
    public string Action { get; set; } = "";
    public DateTimeOffset IssuedAt { get; set; }
    public List<CommandChange> Changes { get; set; } = new();
}

public class Insight
{
    public string Kind { get; set; } = "";
    public string Title { get; set; } = "";
    public string Detail { get; set; } = "";
    public double Confidence { get; set; }
    public string Severity { get; set; } = "Info";
    public string? TargetMac { get; set; }

    public string? Action { get; set; }

    public string? SearchText { get; set; }
}

public class InsightsView
{
    public List<Insight> Insights { get; set; } = new();
    public List<string> RecentEvents { get; set; } = new();
    public int EventsRecorded { get; set; }
}

public record Prediction(string Token, string Because, double Confidence, int Count);
