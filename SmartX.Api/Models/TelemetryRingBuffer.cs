using System.Collections;

namespace SmartX.Api.Models;


public class TelemetryRingBuffer<T> : IEnumerable<T>
{
    private readonly T[] _buffer;
    private int _start;

    public int Capacity { get; }
    public int Count { get; private set; }

    public TelemetryRingBuffer(int capacity)
    {
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        Capacity = capacity;
        _buffer = new T[capacity];
    }

    public void Add(T item)
    {
        var writeIndex = (_start + Count) % Capacity;
        _buffer[writeIndex] = item;

        if (Count < Capacity)
        {
            Count++;
        }
        else
        {
            // Buffer full: the slot just overwritten was the oldest entry.
            _start = (_start + 1) % Capacity;
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (var i = 0; i < Count; i++)
            yield return _buffer[(_start + i) % Capacity];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
