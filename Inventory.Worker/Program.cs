using System.Collections.Concurrent;



var queue = new BlockingCollection<Order>();
var lockObj = new object();

// simulate queued orders
Parallel.For(0, 100, i =>
{
    queue.Add( new Order (i, 1, 1));
});

queue.CompleteAdding();

await Task.WhenAll(
    Task.Run(() => Consume()),
    Task.Run(() => Consume())
);

void Consume()
{
    foreach (var order in queue.GetConsumingEnumerable())
    {
        lock (lockObj) // Thread-safe section
        {
            Console.WriteLine($"Processing order {order.Id}");
        }
    }
}

record Order(int Id, int ItemId, int Count);
