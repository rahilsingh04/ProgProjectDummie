using SmartX.Api.Models;

namespace SmartX.Api.Collections;

public class MstResult
{
    public string Algorithm { get; set; } = "";
    public List<MeshEdge> Edges { get; } = new();
    public double TotalCost { get; set; }

    public Dictionary<string, string> Parent { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public HashSet<string> Spanned { get; } = new(StringComparer.OrdinalIgnoreCase);
}


public class MeshGraph
{
    private readonly Dictionary<string, List<(string To, double Cost)>> _adj = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<string> Nodes => _adj.Keys;

    public int NodeCount => _adj.Count;

    public bool HasNode(string id) => _adj.ContainsKey(id);

    public void AddNode(string id)
    {
        if (!_adj.ContainsKey(id))
            _adj[id] = new List<(string To, double Cost)>();
    }

    public void AddEdge(string a, string b, double cost)
    {
        if (string.Equals(a, b, StringComparison.OrdinalIgnoreCase)) return;

        AddNode(a);
        AddNode(b);
        SetDirected(a, b, cost);
        SetDirected(b, a, cost);
    }

    private void SetDirected(string from, string to, double cost)
    {
        var list = _adj[from];
        var index = list.FindIndex(x => string.Equals(x.To, to, StringComparison.OrdinalIgnoreCase));
        if (index >= 0)
            list[index] = (to, cost);
        else
            list.Add((to, cost));
    }

    public IReadOnlyList<(string To, double Cost)> Neighbours(string id) =>
        _adj.TryGetValue(id, out var list)
            ? list
            : (IReadOnlyList<(string To, double Cost)>)Array.Empty<(string To, double Cost)>();

    public double EdgeCost(string a, string b)
    {
        foreach (var (to, cost) in Neighbours(a))
        {
            if (string.Equals(to, b, StringComparison.OrdinalIgnoreCase))
                return cost;
        }

        return double.NaN;
    }

    public List<MeshEdge> Edges()
    {
        var edges = new List<MeshEdge>();
        foreach (var (node, list) in _adj)
        {
            foreach (var (to, cost) in list)
            {
                if (string.Compare(node, to, StringComparison.OrdinalIgnoreCase) < 0)
                    edges.Add(new MeshEdge { A = node, B = to, Cost = cost });
            }
        }

        return edges;
    }

    
    public Dictionary<string, int> Bfs(string start, Func<string, bool> isUp)
    {
        var level = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        if (!HasNode(start) || !isUp(start)) return level;

        level[start] = 0;
        var queue = new Queue<string>();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            foreach (var (to, _) in Neighbours(current))
            {
                if (level.ContainsKey(to) || !isUp(to)) continue;

                level[to] = level[current] + 1;
                queue.Enqueue(to);
            }
        }

        return level;
    }

    
    public MstResult Prim(string root, Func<string, bool> isUp)
    {
        var result = new MstResult { Algorithm = "Prim" };
        if (!HasNode(root) || !isUp(root)) return result;

        var parent = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var inTree = result.Spanned;
        inTree.Add(root);

        var heap = new PriorityQueue<(string From, string To, double Cost), double>();
        foreach (var (to, cost) in Neighbours(root))
        {
            if (isUp(to)) heap.Enqueue((root, to, cost), cost);
        }

        while (heap.TryDequeue(out var edge, out _))
        {
            if (inTree.Contains(edge.To)) continue; // would create a cycle

            inTree.Add(edge.To);
            parent[edge.To] = edge.From;
            result.Edges.Add(new MeshEdge { A = edge.From, B = edge.To, Cost = edge.Cost });
            result.TotalCost += edge.Cost;

            foreach (var (to, cost) in Neighbours(edge.To))
            {
                if (!inTree.Contains(to) && isUp(to))
                    heap.Enqueue((edge.To, to, cost), cost);
            }
        }

        result.Parent = parent;
        return result;
    }

    
    public MstResult Kruskal(string root, Func<string, bool> isUp)
    {
        var result = new MstResult { Algorithm = "Kruskal" };
        var reach = Bfs(root, isUp);
        if (reach.Count == 0) return result;

        foreach (var id in reach.Keys)
            result.Spanned.Add(id);

        var candidates = Edges()
            .Where(e => reach.ContainsKey(e.A) && reach.ContainsKey(e.B))
            .OrderBy(e => e.Cost)
            .ThenBy(e => e.A, StringComparer.OrdinalIgnoreCase)
            .ThenBy(e => e.B, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var sets = new UnionFind(reach.Keys);
        foreach (var edge in candidates)
        {
            if (sets.Union(edge.A, edge.B))
            {
                result.Edges.Add(edge);
                result.TotalCost += edge.Cost;
            }
        }

        result.Parent = BuildParents(root, result.Edges);
        return result;
    }

    private static Dictionary<string, string> BuildParents(string root, List<MeshEdge> edges)
    {
        var adjacency = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var e in edges)
        {
            if (!adjacency.TryGetValue(e.A, out var listA)) adjacency[e.A] = listA = new List<string>();
            if (!adjacency.TryGetValue(e.B, out var listB)) adjacency[e.B] = listB = new List<string>();
            listA.Add(e.B);
            listB.Add(e.A);
        }

        var parent = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { root };
        var queue = new Queue<string>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (!adjacency.TryGetValue(current, out var neighbours)) continue;

            foreach (var next in neighbours)
            {
                if (seen.Add(next))
                {
                    parent[next] = current;
                    queue.Enqueue(next);
                }
            }
        }

        return parent;
    }

    private sealed class UnionFind
    {
        private readonly Dictionary<string, string> _parent = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, int> _rank = new(StringComparer.OrdinalIgnoreCase);

        public UnionFind(IEnumerable<string> items)
        {
            foreach (var item in items)
            {
                _parent[item] = item;
                _rank[item] = 0;
            }
        }

        private string Find(string item)
        {
            var root = item;
            while (!string.Equals(_parent[root], root, StringComparison.OrdinalIgnoreCase))
                root = _parent[root];

            while (!string.Equals(_parent[item], root, StringComparison.OrdinalIgnoreCase))
            {
                var next = _parent[item];
                _parent[item] = root;
                item = next;
            }

            return root;
        }

        public bool Union(string a, string b)
        {
            var rootA = Find(a);
            var rootB = Find(b);
            if (string.Equals(rootA, rootB, StringComparison.OrdinalIgnoreCase)) return false;

            if (_rank[rootA] < _rank[rootB])
            {
                _parent[rootA] = rootB;
            }
            else if (_rank[rootA] > _rank[rootB])
            {
                _parent[rootB] = rootA;
            }
            else
            {
                _parent[rootB] = rootA;
                _rank[rootA]++;
            }

            return true;
        }
    }


    public (Dictionary<string, double> Dist, Dictionary<string, string> Prev) ShortestPaths(string root, Func<string, bool> isUp)
    {
        var dist = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        var prev = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (!HasNode(root) || !isUp(root)) return (dist, prev);

        dist[root] = 0;
        var heap = new PriorityQueue<string, double>();
        heap.Enqueue(root, 0);

        while (heap.TryDequeue(out var node, out var d))
        {
            if (d > dist[node]) continue; // stale heap entry

            foreach (var (to, cost) in Neighbours(node))
            {
                if (!isUp(to)) continue;

                var candidate = d + cost;
                if (!dist.TryGetValue(to, out var known) || candidate < known)
                {
                    dist[to] = candidate;
                    prev[to] = node;
                    heap.Enqueue(to, candidate);
                }
            }
        }

        return (dist, prev);
    }
}
