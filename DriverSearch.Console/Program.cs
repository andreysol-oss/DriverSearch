using DriverSearch.Core.Finders;
using DriverSearch.Core.Interfaces;
using DriverSearch.Core.Models;

var random = new Random(42);

var order = new Order(500, 500);
var drivers = Enumerable.Range(1, 100000)
    .Select(i => new Driver(i, random.Next(1000), random.Next(1000)))
    .ToArray();

NearestDriverFinder[] finders =
[
    new BruteForceFinder(),
    new FilterFinder(),
    new GridFinder()
];

Console.WriteLine("=== Driver Search Demo (3 algorithms) ===\n");
Console.WriteLine($"Order: ({order.X}, {order.Y})");
Console.WriteLine($"Total drivers: {drivers.Length:N0}\n");
Console.WriteLine("Algorithm\t\t\t\t\tTime (ms)\tTop IDs");
Console.WriteLine(new string('-', 85));

foreach (var finder in finders)
{
    var sw = System.Diagnostics.Stopwatch.StartNew();
    var result = finder.FindNearest5(order, drivers);
    sw.Stop();

    Console.WriteLine($"{finder.Name,-40}\t{sw.Elapsed.TotalMilliseconds,8:F3}\t{string.Join(", ", result.Take(3).Select(d => d.Id))}...");
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();