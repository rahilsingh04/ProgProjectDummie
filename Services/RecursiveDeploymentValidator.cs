using SmartX.Api.Models;

namespace SmartX.Api.Services;



/// Validates that a sensor's dotted DeploymentPath is a legal, already-configured path through the facility's deployment tree, by recursively descending one path segment per call. This mirrors how the physical
/// mesh is actually structured (a facility contains zones, a zone contains sub-zones, a sub-zone contains nodes) and lets us validate arbitrarily deep nesting without hard-coding a fixed number of tiers.

public class RecursiveDeploymentValidator
{
    private readonly DeploymentNode _root;

    public RecursiveDeploymentValidator(DeploymentNode root)
    {
        _root = root;
    }

    
    public bool IsValidPath(string deploymentPath, out string message)
    {
        if (string.IsNullOrWhiteSpace(deploymentPath))
        {
            message = "Deployment path cannot be empty.";
            return false;
        }

        var segments = deploymentPath
            .Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (segments.Length == 0)
        {
            message = "Deployment path did not contain any valid segments.";
            return false;
        }

        // The first segment must match the tree's root (the facility).
        if (!string.Equals(segments[0], _root.Name, StringComparison.OrdinalIgnoreCase))
        {
            message = $"Unknown facility '{segments[0]}'. Expected root '{_root.Name}'.";
            return false;
        }

        return ValidateRecursive(_root, segments, depth: 1, out message);
    }

    
    private bool ValidateRecursive(DeploymentNode currentNode, string[] segments, int depth, out string message)
    {
        // BASE CASE: every segment has been matched down the tree - success.
        if (depth == segments.Length)
        {
            message = $"Path valid: node safely configured within {string.Join(" -> ", segments.Reverse())}.";
            return true;
        }

        var nextSegment = segments[depth];
        var child = currentNode.FindChild(nextSegment);

        if (child is null)
        {
            message = $"'{nextSegment}' is not a configured child of '{currentNode.Name}'. " +
                      $"Available: [{string.Join(", ", currentNode.Children.Select(c => c.Name))}]";
            return false;
        }

        // RECURSIVE CASE: descend one tier and continue.
        return ValidateRecursive(child, segments, depth + 1, out message);
    }

    
    public static DeploymentNode BuildDefaultFacilityTree() => new()
    {
        Name = "Facility A",
        Children =
        {
            new DeploymentNode
            {
                Name = "Zone 1",
                Children =
                {
                    new DeploymentNode { Name = "Sub-Zone A" },
                    new DeploymentNode { Name = "Sub-Zone B" }
                }
            },
            new DeploymentNode
            {
                Name = "Zone 2",
                Children =
                {
                    new DeploymentNode { Name = "Sub-Zone C" }
                }
            }
        }
    };
}
