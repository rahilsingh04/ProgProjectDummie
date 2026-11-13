using SmartX.Api.Collections;
using SmartX.Api.Models;

namespace SmartX.Api.Services;


public class MeshService
{
    public const string GatewayId = "GATEWAY";

    private readonly object _gate = new();
    private readonly MeshGraph _graph = new();
    private readonly TelemetryStore _store;
    private readonly StreamEngine _engine;

    private static readonly (string A, string B, double Cost)[] SeedLinks =
    {
        (GatewayId, "AA:BB:CC:00:00:01", 4),   
        (GatewayId, "AA:BB:CC:00:00:02", 6),   
        (GatewayId, "AA:BB:CC:00:00:05", 5),   
        ("AA:BB:CC:00:00:01", "AA:BB:CC:00:00:06", 2),   // Moisture A - Valve V1
        ("AA:BB:CC:00:00:01", "AA:BB:CC:00:00:03", 3),   // Moisture A - Pump A
        ("AA:BB:CC:00:00:01", "AA:BB:CC:00:00:02", 5),   // Moisture A - Meter 1
        ("AA:BB:CC:00:00:02", "AA:BB:CC:00:00:03", 3),   // Meter 1 - Pump A
        ("AA:BB:CC:00:00:02", "AA:BB:CC:00:00:08", 2),   // Meter 1 - Relay R1
        ("AA:BB:CC:00:00:03", "AA:BB:CC:00:00:08", 4),   // Pump A - Relay R1
        ("AA:BB:CC:00:00:03", "AA:BB:CC:00:00:06", 3),   // Pump A - Valve V1
        ("AA:BB:CC:00:00:03", "AA:BB:CC:00:00:04", 5),   // Pump A - Moisture B
        ("AA:BB:CC:00:00:04", "AA:BB:CC:00:00:07", 2),   // Moisture B - Valve V2
        ("AA:BB:CC:00:00:04", "AA:BB:CC:00:00:05", 4),   // Moisture B - Meter 2
        ("AA:BB:CC:00:00:05", "AA:BB:CC:00:00:07", 3),   // Meter 2 - Valve V2
    };

    public MeshService(TelemetryStore store, StreamEngine engine)
    {
        _store = store;
        _engine = engine;

        _graph.AddNode(GatewayId);
        foreach (var (a, b, cost) in SeedLinks)
            _graph.AddEdge(a, b, cost);
    }

    

    private sealed class MeshState
    {
        public HashSet<string> Down { get; init; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, SensorProfile> Sensors { get; init; } = new(StringComparer.OrdinalIgnoreCase);
        public MstResult Prim { get; set; } = new();
        public MstResult Kruskal { get; set; } = new();
        public Dictionary<string, int> Levels { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        public bool IsUp(string id) =>
            string.Equals(id, GatewayId, StringComparison.OrdinalIgnoreCase) || !Down.Contains(id);
    }

    private MeshState TakeSnapshot()
    {
        SyncNodes();

        var state = new MeshState
        {
            Down = _engine.DisconnectedSnapshot(),
            Sensors = _store.Sensors.ToDictionary(s => s.MacAddress, StringComparer.OrdinalIgnoreCase)
        };

        state.Prim = _graph.Prim(GatewayId, state.IsUp);
        state.Kruskal = _graph.Kruskal(GatewayId, state.IsUp);
        state.Levels = _graph.Bfs(GatewayId, state.IsUp);
        return state;
    }

   
    private void SyncNodes()
    {
        var sensors = _store.Sensors;

        foreach (var sensor in sensors)
        {
            if (_graph.HasNode(sensor.MacAddress)) continue;

            var peers = sensors
                .Where(s => !s.MacAddress.Equals(sensor.MacAddress, StringComparison.OrdinalIgnoreCase)
                            && _graph.HasNode(s.MacAddress)
                            && SameArea(s, sensor))
                .OrderBy(s => s.DisplayName, StringComparer.OrdinalIgnoreCase)
                .Take(2)
                .ToList();

            _graph.AddNode(sensor.MacAddress);

            if (peers.Count == 0)
            {
                _graph.AddEdge(GatewayId, sensor.MacAddress, 6);
            }
            else
            {
                for (var i = 0; i < peers.Count; i++)
                    _graph.AddEdge(peers[i].MacAddress, sensor.MacAddress, 3 + 1.5 * i);
            }
        }
    }

    private static bool SameArea(SensorProfile a, SensorProfile b) =>
        string.Equals(a.Location, b.Location, StringComparison.OrdinalIgnoreCase)
        || string.Equals(ZoneOf(a.DeploymentPath), ZoneOf(b.DeploymentPath), StringComparison.OrdinalIgnoreCase);

    private static string ZoneOf(string path) => string.Join('/', path.Split('/').Take(2));

    
    private static string NameOf(MeshState state, string id) =>
        string.Equals(id, GatewayId, StringComparison.OrdinalIgnoreCase)
            ? "Central Gateway"
            : state.Sensors.TryGetValue(id, out var sensor) ? sensor.DisplayName : id;

    private static List<string> PathToRoot(Dictionary<string, string> parent, string root, string node)
    {
        var path = new List<string>();
        var current = node;

        for (var guard = 0; guard < 10000; guard++)
        {
            path.Add(current);
            if (string.Equals(current, root, StringComparison.OrdinalIgnoreCase))
                return path;

            if (!parent.TryGetValue(current, out var next))
                return new List<string>();

            current = next;
        }

        return new List<string>();
    }

    private double PathCost(List<string> path)
    {
        double total = 0;
        for (var i = 0; i + 1 < path.Count; i++)
            total += _graph.EdgeCost(path[i], path[i + 1]);
        return total;
    }

    private static string EdgeKey(string a, string b) =>
        string.Compare(a, b, StringComparison.OrdinalIgnoreCase) < 0
            ? (a + "|" + b).ToLowerInvariant()
            : (b + "|" + a).ToLowerInvariant();

    public string? Resolve(string? query)
    {
        if (string.IsNullOrWhiteSpace(query)) return null;
        var text = query.Trim();

        if (text.Equals(GatewayId, StringComparison.OrdinalIgnoreCase) || text.Equals("gateway", StringComparison.OrdinalIgnoreCase))
            return GatewayId;

        var byMac = _store.FindByMac(text);
        if (byMac is not null) return byMac.MacAddress;

        var sensors = _store.Sensors;
        var exact = sensors.FirstOrDefault(s => s.DisplayName.Equals(text, StringComparison.OrdinalIgnoreCase));
        if (exact is not null) return exact.MacAddress;

        var partial = sensors.FirstOrDefault(s =>
            s.DisplayName.Contains(text, StringComparison.OrdinalIgnoreCase)
            || s.Location.Contains(text, StringComparison.OrdinalIgnoreCase)
            || s.MacAddress.Contains(text, StringComparison.OrdinalIgnoreCase));
        return partial?.MacAddress;
    }

        private List<HopSuggestion> SuggestHops(MeshState state, MstResult mst, string downId)
    {
        var suggestions = new List<HopSuggestion>();

        foreach (var (to, linkCost) in _graph.Neighbours(downId))
        {
            if (!state.IsUp(to) || !state.Levels.ContainsKey(to)) continue;

            var path = PathToRoot(mst.Parent, GatewayId, to);
            if (path.Count == 0) continue;

            suggestions.Add(new HopSuggestion
            {
                Id = to,
                Name = NameOf(state, to),
                LinkCost = linkCost,
                CostToGateway = PathCost(path),
                PathNames = path.Select(p => NameOf(state, p)).ToList()
            });
        }

        return suggestions
            .OrderBy(s => s.LinkCost + s.CostToGateway)
            .ToList();
    }

    
    public MeshTopology GetTopology(string? algorithm)
    {
        var useKruskal = string.Equals(algorithm, "kruskal", StringComparison.OrdinalIgnoreCase);

        lock (_gate)
        {
            var state = TakeSnapshot();
            var mst = useKruskal ? state.Kruskal : state.Prim;
            var baseline = _graph.Prim(GatewayId, _ => true); // the routing tree when nothing has failed

            var topology = new MeshTopology
            {
                Algorithm = mst.Algorithm,
                MstTotalCost = mst.TotalCost,
                PrimTotalCost = state.Prim.TotalCost,
                KruskalTotalCost = state.Kruskal.TotalCost
            };

            // Nodes
            foreach (var id in _graph.Nodes.OrderBy(n => n, StringComparer.OrdinalIgnoreCase))
            {
                var isGateway = id.Equals(GatewayId, StringComparison.OrdinalIgnoreCase);
                state.Sensors.TryGetValue(id, out var sensor);

                string status;
                if (isGateway) status = "Gateway";
                else if (state.Down.Contains(id)) status = "Down";
                else if (state.Levels.ContainsKey(id)) status = "Up";
                else status = "Isolated";

                topology.Nodes.Add(new MeshNodeView
                {
                    Id = id,
                    Name = NameOf(state, id),
                    Category = sensor?.Category.ToString() ?? "Gateway",
                    Zone = sensor?.DeploymentPath ?? "Facility A",
                    Status = status,
                    IsGateway = isGateway,
                    Hops = state.Levels.TryGetValue(id, out var hops) ? hops : -1
                });

                if (status == "Up") topology.UpCount++;
                else if (status == "Down") topology.DownCount++;
                else if (status == "Isolated") topology.IsolatedCount++;
            }

            // Edges
            var mstKeys = new HashSet<string>(mst.Edges.Select(e => EdgeKey(e.A, e.B)));
            foreach (var edge in _graph.Edges())
            {
                var active = state.IsUp(edge.A) && state.IsUp(edge.B);
                if (active) topology.FullMeshCost += edge.Cost;

                topology.Edges.Add(new MeshEdgeView
                {
                    From = edge.A,
                    To = edge.B,
                    Cost = edge.Cost,
                    Active = active,
                    InMst = mstKeys.Contains(EdgeKey(edge.A, edge.B))
                });
            }

            topology.SavingsPercent = topology.FullMeshCost > 0
                ? Math.Round((1 - mst.TotalCost / topology.FullMeshCost) * 100, 1)
                : 0;

            foreach (var downId in state.Down.OrderBy(d => d, StringComparer.OrdinalIgnoreCase))
            {
                if (!_graph.HasNode(downId)) continue;

                topology.DownNodes.Add(new DownNodeInfo
                {
                    Id = downId,
                    Name = NameOf(state, downId),
                    SuggestedHops = SuggestHops(state, mst, downId)
                });
            }

            // Nodes whose normal route went through a down node (self-healing)
            if (state.Down.Count > 0)
            {
                foreach (var id in _graph.Nodes.OrderBy(n => n, StringComparer.OrdinalIgnoreCase))
                {
                    if (id.Equals(GatewayId, StringComparison.OrdinalIgnoreCase) || state.Down.Contains(id)) continue;

                    var oldPath = PathToRoot(baseline.Parent, GatewayId, id);
                    if (!oldPath.Any(p => state.Down.Contains(p))) continue;

                    var newPath = state.Levels.ContainsKey(id)
                        ? PathToRoot(mst.Parent, GatewayId, id)
                        : new List<string>();

                    topology.Rerouted.Add(new ReroutedNode
                    {
                        Id = id,
                        Name = NameOf(state, id),
                        OldPath = oldPath.Select(p => NameOf(state, p)).ToList(),
                        NewPath = newPath.Select(p => NameOf(state, p)).ToList(),
                        Isolated = newPath.Count == 0
                    });
                }
            }

            return topology;
        }
    }

    /// <summary>The routing path of one node (by MAC or name), with a comparison to its cheapest path.</summary>
    public RouteResult Route(string? query, string? algorithm)
    {
        var useKruskal = string.Equals(algorithm, "kruskal", StringComparison.OrdinalIgnoreCase);

        lock (_gate)
        {
            var state = TakeSnapshot();
            var id = Resolve(query);

            if (id is null || !_graph.HasNode(id))
            {
                return new RouteResult { Found = false, Message = $"No device matches '{query}'." };
            }

            var mst = useKruskal ? state.Kruskal : state.Prim;
            var result = new RouteResult { Id = id, Name = NameOf(state, id) };

            if (state.Down.Contains(id))
            {
                result.NodeIsDown = true;
                result.Message = $"{result.Name} is DOWN. Its neighbours that are still connected can carry its traffic:";
                result.SuggestedHops = SuggestHops(state, mst, id);
                return result;
            }

            var path = PathToRoot(mst.Parent, GatewayId, id);
            if (path.Count == 0)
            {
                result.Message = $"{result.Name} is up but isolated: every route to the gateway goes through a failed node.";
                return result;
            }

            result.Found = true;
            result.MstCost = PathCost(path);

            for (var i = 0; i < path.Count; i++)
            {
                result.MstPath.Add(new RouteHop
                {
                    Id = path[i],
                    Name = NameOf(state, path[i]),
                    CostFromPrevious = i == 0 ? 0 : _graph.EdgeCost(path[i - 1], path[i])
                });
            }

            var (dist, prev) = _graph.ShortestPaths(GatewayId, state.IsUp);
            var cheapest = PathToRoot(prev, GatewayId, id);
            result.ShortestPathNames = cheapest.Select(p => NameOf(state, p)).ToList();
            result.ShortestCost = dist.TryGetValue(id, out var best) ? best : 0;

            result.Message = result.Id.Equals(GatewayId, StringComparison.OrdinalIgnoreCase)
                ? "This is the central gateway."
                : $"Route found in {path.Count - 1} hop(s) using the {mst.Algorithm} spanning tree.";
            return result;
        }
    }

    public ReachabilityResult Reachability(string? subnet)
    {
        lock (_gate)
        {
            var state = TakeSnapshot();
            var filter = (subnet ?? "").Trim();
            var result = new ReachabilityResult { Subnet = filter };

            foreach (var sensor in state.Sensors.Values.OrderBy(s => s.DisplayName, StringComparer.OrdinalIgnoreCase))
            {
                var inScope = filter.Length == 0
                              || sensor.DeploymentPath.Contains(filter, StringComparison.OrdinalIgnoreCase)
                              || sensor.Location.Contains(filter, StringComparison.OrdinalIgnoreCase);
                if (!inScope) continue;

                result.TotalInScope++;

                var item = new ReachableNode
                {
                    Id = sensor.MacAddress,
                    Name = sensor.DisplayName,
                    Zone = sensor.DeploymentPath,
                    Hops = state.Levels.TryGetValue(sensor.MacAddress, out var hops) ? hops : -1
                };

                if (state.Down.Contains(sensor.MacAddress))
                {
                    result.Down.Add(item);
                    result.Suggestions.Add(new DownNodeInfo
                    {
                        Id = item.Id,
                        Name = item.Name,
                        SuggestedHops = SuggestHops(state, state.Prim, item.Id)
                    });
                }
                else if (item.Hops >= 0)
                {
                    result.Connected.Add(item);
                }
                else
                {
                    result.Isolated.Add(item);
                }
            }

            result.Connected = result.Connected.OrderBy(c => c.Hops).ThenBy(c => c.Name, StringComparer.OrdinalIgnoreCase).ToList();
            return result;
        }
    }

    /// <summary>Takes a node offline or brings it back.</summary>
    public (bool Ok, string Message) SetNodeDown(string? query, bool down)
    {
        var id = Resolve(query);
        if (id is null || id.Equals(GatewayId, StringComparison.OrdinalIgnoreCase))
            return (false, "Pick a sensor node. The gateway cannot be taken offline.");

        var name = _store.FindByMac(id)?.DisplayName ?? id;

        if (down)
        {
            var (found, raised) = _engine.FailNode(id);
            if (!found) return (false, $"Unknown device '{query}'.");
            return (true, raised ? $"{name} is now DOWN. The mesh has been recalculated." : $"{name} was already down.");
        }

        return _engine.ClearDisconnect(id)
            ? (true, $"{name} is back ONLINE. The mesh has been recalculated.")
            : (false, $"{name} was not down.");
    }
}
