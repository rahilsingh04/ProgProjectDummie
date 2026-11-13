namespace SmartX.Api.Models;


public class SensorProfile
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");

    public required string MacAddress { get; set; }

    public required string Location { get; set; }

    public required SensorCategory Category { get; set; }

    
    public required string DeploymentPath { get; set; }

    public string Name { get; set; } = "";

    public string DisplayName =>
        !string.IsNullOrWhiteSpace(Name)
            ? Name
            : $"{Category} {(MacAddress.Length >= 5 ? MacAddress[^5..] : MacAddress)}";

    public DateTimeOffset RegisteredAt { get; init; } = DateTimeOffset.UtcNow;

    public List<AttachedFile> Attachments { get; init; } = new();

    public TelemetryRingBuffer<double> RecentValues { get; init; } = new(capacity: 30);

    public bool IsValidated { get; set; }
}

public class AttachedFile
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public required string FileName { get; set; }
    public required string ContentType { get; set; }
    public long SizeBytes { get; set; }

    public required string StoredPath { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    public string PhysicalPath { get; set; } = "";

    public DateTimeOffset UploadedAt { get; init; } = DateTimeOffset.UtcNow;
}


public class DeploymentNode
{
    public required string Name { get; set; }
    public List<DeploymentNode> Children { get; init; } = new();

    public DeploymentNode? FindChild(string name) =>
        Children.FirstOrDefault(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));
}
