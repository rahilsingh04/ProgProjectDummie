namespace SmartX.Client.Models;



public enum SensorCategory
{
    Environmental,
    PowerConsumption,
    Actuator
}

public class SensorProfileDto
{
    public string Id { get; set; } = "";
    public string MacAddress { get; set; } = "";
    public string Name { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string Location { get; set; } = "";
    public SensorCategory Category { get; set; }
    public string DeploymentPath { get; set; } = "";
    public DateTimeOffset RegisteredAt { get; set; }
    public List<AttachedFileDto> Attachments { get; set; } = new();
    public List<double> RecentValues { get; set; } = new();
    public bool IsValidated { get; set; }
}

public class AttachedFileDto
{
    public string Id { get; set; } = "";
    public string FileName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public long SizeBytes { get; set; }
    public string StoredPath { get; set; } = "";
    public DateTimeOffset UploadedAt { get; set; }
}

public class SensorReadingDto
{
    public string DeviceId { get; set; } = "";
    public double Value { get; set; }
    public string Unit { get; set; } = "";
    public DateTimeOffset CapturedAt { get; set; }
}

public class DeploymentNodeDto
{
    public string Name { get; set; } = "";
    public List<DeploymentNodeDto> Children { get; set; } = new();
}

public record SensorRegistrationRequest(string MacAddress, string Location, SensorCategory Category, string DeploymentPath, string? Name = null);

public record TelemetryIngestRequest<T>(string DeviceId, T Value);


public record BatchItemDto(string DeviceId, double Value, string Type);

public class DeviceViewDto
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

public class HistoryPointDto
{
    public DateTimeOffset Timestamp { get; set; }
    public double Value { get; set; }
}

public class ProcessedEntryDto
{
    public long Sequence { get; set; }
    public string DeviceName { get; set; } = "";
    public double Value { get; set; }
    public string Lane { get; set; } = "";
    public DateTimeOffset ProcessedAt { get; set; }
}

public class StreamStatsDto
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
    public List<ProcessedEntryDto> RecentProcessed { get; set; } = new();
}

public class ErrorStateDto
{
    public string Key { get; set; } = "";
    public string Mac { get; set; } = "";
    public string DeviceName { get; set; } = "";
    public string Level { get; set; } = "";
}

public class DisconnectedDto
{
    public string Mac { get; set; } = "";
    public string DeviceName { get; set; } = "";
}

public class AlertRecordDto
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

public class AlertsViewDto
{
    public List<ErrorStateDto> ActiveErrors { get; set; } = new();
    public List<DisconnectedDto> Disconnected { get; set; } = new();
    public List<AlertRecordDto> Log { get; set; } = new();
    public long DuplicatesSuppressed { get; set; }
}

public class CommandChangeDto
{
    public string Mac { get; set; } = "";
    public string DeviceName { get; set; } = "";
    public double Before { get; set; }
    public double After { get; set; }
}

public class CommandRecordDto
{
    public long Id { get; set; }
    public string Target { get; set; } = "";
    public string TargetLabel { get; set; } = "";
    public string Action { get; set; } = "";
    public DateTimeOffset IssuedAt { get; set; }
    public List<CommandChangeDto> Changes { get; set; } = new();
}

public class InsightDto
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

public class InsightsViewDto
{
    public List<InsightDto> Insights { get; set; } = new();
    public List<string> RecentEvents { get; set; } = new();
    public int EventsRecorded { get; set; }
}

public class DisconnectResultDto
{
    public bool Raised { get; set; }
    public long DuplicatesSuppressedTotal { get; set; }
    public string Message { get; set; } = "";
}


public class HistoryRangeDto
{
    public string Mac { get; set; } = "";
    public string DeviceName { get; set; } = "";
    public DateTimeOffset From { get; set; }
    public DateTimeOffset To { get; set; }
    public int Total { get; set; }
    public List<HistoryPointDto> Points { get; set; } = new();
    public bool Truncated { get; set; }
    public double Min { get; set; }
    public double Max { get; set; }
    public double Average { get; set; }
    public int TreeSize { get; set; }
    public int TreeHeight { get; set; }
    public int NodesVisited { get; set; }
    public double ElapsedMicroseconds { get; set; }
}

public class BenchmarkDto
{
    public int N { get; set; }
    public int WindowMatches { get; set; }
    public int TreeHeight { get; set; }
    public long Rotations { get; set; }
    public double Log2N { get; set; }
    public int AvlNodesVisited { get; set; }
    public int LinearItemsScanned { get; set; }
    public double AvlMicroseconds { get; set; }
    public double LinearMicroseconds { get; set; }
    public double SpeedUp { get; set; }
    public double BuildMilliseconds { get; set; }
}

public class MeshNodeDto
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Zone { get; set; } = "";
    public string Status { get; set; } = "";
    public bool IsGateway { get; set; }
    public int Hops { get; set; } = -1;
}

public class MeshEdgeDto
{
    public string From { get; set; } = "";
    public string To { get; set; } = "";
    public double Cost { get; set; }
    public bool Active { get; set; }
    public bool InMst { get; set; }
}

public class HopSuggestionDto
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public double LinkCost { get; set; }
    public double CostToGateway { get; set; }
    public List<string> PathNames { get; set; } = new();
}

public class DownNodeDto
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public List<HopSuggestionDto> SuggestedHops { get; set; } = new();
}

public class ReroutedNodeDto
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public List<string> OldPath { get; set; } = new();
    public List<string> NewPath { get; set; } = new();
    public bool Isolated { get; set; }
}

public class MeshTopologyDto
{
    public string Algorithm { get; set; } = "Prim";
    public List<MeshNodeDto> Nodes { get; set; } = new();
    public List<MeshEdgeDto> Edges { get; set; } = new();
    public double MstTotalCost { get; set; }
    public double PrimTotalCost { get; set; }
    public double KruskalTotalCost { get; set; }
    public double FullMeshCost { get; set; }
    public double SavingsPercent { get; set; }
    public int UpCount { get; set; }
    public int DownCount { get; set; }
    public int IsolatedCount { get; set; }
    public List<DownNodeDto> DownNodes { get; set; } = new();
    public List<ReroutedNodeDto> Rerouted { get; set; } = new();
}

public class RouteHopDto
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public double CostFromPrevious { get; set; }
}

public class RouteResultDto
{
    public bool Found { get; set; }
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Message { get; set; } = "";
    public bool NodeIsDown { get; set; }
    public List<RouteHopDto> MstPath { get; set; } = new();
    public double MstCost { get; set; }
    public List<string> ShortestPathNames { get; set; } = new();
    public double ShortestCost { get; set; }
    public List<HopSuggestionDto> SuggestedHops { get; set; } = new();
}

public class ReachableNodeDto
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Zone { get; set; } = "";
    public int Hops { get; set; }
}

public class ReachabilityDto
{
    public string Subnet { get; set; } = "";
    public int TotalInScope { get; set; }
    public List<ReachableNodeDto> Connected { get; set; } = new();
    public List<ReachableNodeDto> Down { get; set; } = new();
    public List<ReachableNodeDto> Isolated { get; set; } = new();
    public List<DownNodeDto> Suggestions { get; set; } = new();
}
