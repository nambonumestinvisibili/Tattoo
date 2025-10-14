// 1
using MathExtensions;
using MemoryContainer;

IList<double> numbers = [47, 48, 96, 13, 12, 96.0, 12.3, -2, 0];

Console.WriteLine($"1 | [12, 16] => {numbers.FindKthBiggestNumberOutOfNumbersDivisibleBy([12, 16], 1)}");
Console.WriteLine($"2 | [12, 16] => {numbers.FindKthBiggestNumberOutOfNumbersDivisibleBy([12, 16], 2)}");
Console.WriteLine($"3 | [12, 16] => {numbers.FindKthBiggestNumberOutOfNumbersDivisibleBy([12, 16], 3)}");
Console.WriteLine($"4 | [12, 16] => {numbers.FindKthBiggestNumberOutOfNumbersDivisibleBy([12, 16], 4)}");
try
{
    numbers.FindKthBiggestNumberOutOfNumbersDivisibleBy([12, 16], 5);
} catch (Exception ex)
{
    Console.WriteLine($"5 | [12, 16] => throws (expected)");
}


// 2
ThreadSafeQueue memoryContainer = new();
memoryContainer.Add(["12", "12343", "alek"]);
var producers = Task.Run(() =>
{
    for (int i = 0; i < 5; i++)
    {
        memoryContainer.Add(new[] { $"ProducerItem_{i}" });
        Thread.Sleep(100);
    }
});

var consumers = Task.Run(() =>
{
    for (int i = 0; i < 10; i++)
    {
        Console.WriteLine(memoryContainer.Get());
        Thread.Sleep(150);
    }
});

await Task.WhenAll(producers, consumers);