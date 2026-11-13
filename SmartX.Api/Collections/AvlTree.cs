namespace SmartX.Api.Collections;


public class AvlTree<TKey, TValue> where TKey : IComparable<TKey>
{
    private sealed class Node
    {
        public TKey Key;
        public TValue Value;
        public Node? Left;
        public Node? Right;
        public int Height = 1;

        public Node(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }

    private Node? _root;
    private bool _added;
    private bool _removed;

    public int Count { get; private set; }

    public int Height => HeightOf(_root);

    public long Rotations { get; private set; }

   
    public void Insert(TKey key, TValue value)
    {
        _added = false;
        _root = Insert(_root, key, value);
        if (_added) Count++;
    }

    private Node Insert(Node? node, TKey key, TValue value)
    {
        if (node is null)
        {
            _added = true;
            return new Node(key, value);
        }

        var cmp = key.CompareTo(node.Key);
        if (cmp < 0)
            node.Left = Insert(node.Left, key, value);
        else if (cmp > 0)
            node.Right = Insert(node.Right, key, value);
        else
        {
            node.Value = value;
            return node;
        }

        return Rebalance(node);
    }


    public bool Remove(TKey key)
    {
        _removed = false;
        _root = Remove(_root, key);
        if (_removed) Count--;
        return _removed;
    }

    private Node? Remove(Node? node, TKey key)
    {
        if (node is null) return null;

        var cmp = key.CompareTo(node.Key);
        if (cmp < 0)
        {
            node.Left = Remove(node.Left, key);
        }
        else if (cmp > 0)
        {
            node.Right = Remove(node.Right, key);
        }
        else
        {
            _removed = true;

            if (node.Left is null) return node.Right;
            if (node.Right is null) return node.Left;

            
            var successor = node.Right;
            while (successor.Left is not null)
                successor = successor.Left;

            node.Key = successor.Key;
            node.Value = successor.Value;
            node.Right = Remove(node.Right, successor.Key);
        }

        return Rebalance(node);
    }


    public bool ContainsKey(TKey key) => TryGetValue(key, out _);

    public bool TryGetValue(TKey key, out TValue value)
    {
        var node = _root;
        while (node is not null)
        {
            var cmp = key.CompareTo(node.Key);
            if (cmp == 0)
            {
                value = node.Value;
                return true;
            }

            node = cmp < 0 ? node.Left : node.Right;
        }

        value = default!;
        return false;
    }

    public bool TryGetMin(out TKey key, out TValue value)
    {
        var node = _root;
        if (node is null)
        {
            key = default!;
            value = default!;
            return false;
        }

        while (node.Left is not null)
            node = node.Left;

        key = node.Key;
        value = node.Value;
        return true;
    }

    
    public List<KeyValuePair<TKey, TValue>> RangeQuery(TKey lower, TKey upper, out int nodesVisited)
    {
        var results = new List<KeyValuePair<TKey, TValue>>();
        var visited = 0;

        if (lower.CompareTo(upper) <= 0)
            Collect(_root, lower, upper, results, ref visited);

        nodesVisited = visited;
        return results;
    }

    private static void Collect(Node? node, TKey lower, TKey upper, List<KeyValuePair<TKey, TValue>> results, ref int visited)
    {
        if (node is null) return;

        visited++;
        var cmpFrom = lower.CompareTo(node.Key);
        var cmpTo = upper.CompareTo(node.Key);

        if (cmpFrom < 0)
            Collect(node.Left, lower, upper, results, ref visited);

        if (cmpFrom <= 0 && cmpTo >= 0)
            results.Add(new KeyValuePair<TKey, TValue>(node.Key, node.Value));

        if (cmpTo > 0)
            Collect(node.Right, lower, upper, results, ref visited);
    }

    public IEnumerable<KeyValuePair<TKey, TValue>> InOrder()
    {
        var stack = new Stack<Node>();
        var current = _root;

        while (current is not null || stack.Count > 0)
        {
            while (current is not null)
            {
                stack.Push(current);
                current = current.Left;
            }

            current = stack.Pop();
            yield return new KeyValuePair<TKey, TValue>(current.Key, current.Value);
            current = current.Right;
        }
    }

    public bool IsBalanced() => CheckBalanced(_root);

    private static bool CheckBalanced(Node? node)
    {
        if (node is null) return true;
        return Math.Abs(BalanceOf(node)) <= 1 && CheckBalanced(node.Left) && CheckBalanced(node.Right);
    }


    private static int HeightOf(Node? node) => node?.Height ?? 0;

    private static int BalanceOf(Node node) => HeightOf(node.Left) - HeightOf(node.Right);

    private static void UpdateHeight(Node node) =>
        node.Height = 1 + Math.Max(HeightOf(node.Left), HeightOf(node.Right));

    private Node Rebalance(Node node)
    {
        UpdateHeight(node);
        var balance = BalanceOf(node);

        if (balance > 1)
        {
            if (BalanceOf(node.Left!) < 0)
                node.Left = RotateLeft(node.Left!);

            return RotateRight(node);
        }

        if (balance < -1)
        {
            if (BalanceOf(node.Right!) > 0)
                node.Right = RotateRight(node.Right!);

            return RotateLeft(node);
        }

        return node;
    }

    private Node RotateRight(Node y)
    {
        var x = y.Left!;
        y.Left = x.Right;
        x.Right = y;
        UpdateHeight(y);
        UpdateHeight(x);
        Rotations++;
        return x;
    }

    private Node RotateLeft(Node x)
    {
        var y = x.Right!;
        x.Right = y.Left;
        y.Left = x;
        UpdateHeight(x);
        UpdateHeight(y);
        Rotations++;
        return y;
    }
}
