using System.Collections.Concurrent;

namespace MemoryContainer;

public class ThreadSafeQueue
{
    private readonly ConcurrentQueue<string> _queue = new();

    // im not a fan of reinveing the weel that's why i use ConcurrentQueue
    // if I should show here the knowledge on how to use locks, I would use blocking Queue implementation
    // as below:

    // private readonly Queue<string> _blockingQueue = new();
    // private readonly object _lock = new();

    // lock (_lock) {
    //    _blockingQueue.Add(...)
    // }

    public void Add(IEnumerable<string> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        foreach (var item in items)
        {
            _queue.Enqueue(item);
        }
    }

    public string? Get()
    {
        if (_queue.TryDequeue(out var result))
        {
            return result;
        }
        return null;
    }
}

/*
items - n
Add: O(n) - iterates over items and puts on the queue which is O(1)
Get: O(1) - takes first one from the queue
*/