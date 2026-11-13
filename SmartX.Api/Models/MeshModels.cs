namespace SmartX.Api.Models;


public class HistoryRangeResult
{
    public string Mac { get; set; } = "";
    public string DeviceName { get; set; } = "";
    public DateTimeOffset From { get; set; }
    public DateTimeOffset To { get; set; }

    public int Total { get; set; }

    public List<HistoryPoint> Points { get; set; } = new();
    public bool Truncated { get; set; }

    public double Min { get; set; }
    public double Max { get; set; }
    public double Average { get; set; }

    public int TreeSize { get; set; }
    public int TreeHeight { get; set; }
    public int NodesVisited { get; set; }
    public double ElapsedMicroseconds { get; set; }
}

public class BenchmarkResult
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

public class MeshEdge
{
    public string A { get; set; } = "";
    public string B { get; set; } = "";
    public double Cost { get; set; }
}

public class MeshNodeView
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Zone { get; set; } = "";

    public string Status { get; set; } = "";
    public bool IsGateway { get; set; }

    public int Hops { get; set; } = -1;
}

public class MeshEdgeView
{
    public string From { get; set; } = "";
    public string To { get; set; } = "";
    public double Cost { get; set; }

    public bool Active { get; set; }

    public bool InMst { get; set; }
}

public class HopSuggestion
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public double LinkCost { get; set; }
    public double CostToGateway { get; set; }
    public List<string> PathNames { get; set; } = new();
}

public class DownNodeInfo
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public List<HopSuggestion> SuggestedHops { get; set; } = new();
}

/// <summary>A node whose normal route used a failed node, with its old and new path.</summary>
public class ReroutedNode
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public List<string> OldPath { get; set; } = new();
    public List<string> NewPath { get; set; } = new();
    public bool Isolated { get; set; }
}

public class MeshTopology
{
    public string Algorithm { get; set; } = "Prim";
    public List<MeshNodeView> Nodes { get; set; } = new();
    public List<MeshEdgeView> Edges { get; set; } = new();

    public double MstTotalCost { get; set; }
    public double PrimTotalCost { get; set; }
    public double KruskalTotalCost { get; set; }

    /// <summary>Total cost if every active link were used (flooding the whole mesh).</summary>
    public double FullMeshCost { get; set; }
    public double SavingsPercent { get; set; }

    public int UpCount { get; set; }
    public int DownCount { get; set; }
    public int IsolatedCount { get; set; }

    public List<DownNodeInfo> DownNodes { get; set; } = new();
    public List<ReroutedNode> Rerouted { get; set; } = new();
}

public class RouteHop
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public double CostFromPrevious { get; set; }
}

public class RouteResult
{
    public bool Found { get; set; }
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Message { get; set; } = "";
    public bool NodeIsDown { get; set; }

    public List<RouteHop> MstPath { get; set; } = new();
    public double MstCost { get; set; }

    public List<string> ShortestPathNames { get; set; } = new();
    public double ShortestCost { get; set; }

    public List<HopSuggestion> SuggestedHops { get; set; } = new();
}

public class ReachableNode
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Zone { get; set; } = "";
    public int Hops { get; set; }
}

public class ReachabilityResult
{
    public string Subnet { get; set; } = "";
    public int TotalInScope { get; set; }
    public List<ReachableNode> Connected { get; set; } = new();
    public List<ReachableNode> Down { get; set; } = new();
    public List<ReachableNode> Isolated { get; set; } = new();
    public List<DownNodeInfo> Suggestions { get; set; } = new();
}
