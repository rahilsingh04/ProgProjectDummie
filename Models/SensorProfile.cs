namespace SmartX.Api.Models;


/// A registered Smart-X sensor / device record, as created via the dashboard's

public class SensorProfile
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");

    public required string MacAddress { get; set; }

    public required string Location { get; set; }

    public required SensorCategory Category { get; set; }

   
    /// <see cref="Services.RecursiveDeploymentValidator"/> against the configured
    /// <see cref="DeploymentNode"/> tree before the sensor is accepted.
    public required string DeploymentPath { get; set; }

    public DateTimeOffset RegisteredAt { get; init; } = DateTimeOffset.UtcNow;

    public List<AttachedFile> Attachments { get; init; } = new();

    public List<double> RecentValues { get; init; } = new();

    public bool IsValidated { get; set; }
}

public class AttachedFile
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public required string FileName { get; set; }
    public required string ContentType { get; set; }
    public long SizeBytes { get; set; }
    public required string StoredPath { get; set; }
    public DateTimeOffset UploadedAt { get; init; } = DateTimeOffset.UtcNow;
}


/// One node of the multi-tier deployment configuration tree. Facility A > Zone 1 > Sub-Zone B > Node. Each node may have any number of child nodes, which is exactly the shape a naive iterative loop struggles with but a recursive walk handles cleanly 
public class DeploymentNode
{
    public required string Name { get; set; }
    public List<DeploymentNode> Children { get; init; } = new();

    public DeploymentNode? FindChild(string name) =>
        Children.FirstOrDefault(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));
}
