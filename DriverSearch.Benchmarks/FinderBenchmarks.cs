using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using DriverSearch.Core.Finders;
using DriverSearch.Core.Models;

namespace DriverSearch.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(launchCount: 1, warmupCount: 2, iterationCount: 5)]
public class FinderBenchmarks
{
    [Params(100, 1000, 10000, 100000)]
    public int DriverCount { get; set; }

    [Params(100, 500)]
    public int GridSize { get; set; }

    private Order _order;
    private Driver[] _drivers;
    private BruteForceFinder _bruteForce;
    private FilterFinder _filtered;
    private GridFinder _grid;

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(42);
        _order = new Order(random.Next(GridSize), random.Next(GridSize));
        _drivers = Enumerable.Range(1, DriverCount)
            .Select(i => new Driver(i, random.Next(GridSize), random.Next(GridSize)))
            .ToArray();

        _bruteForce = new BruteForceFinder();
        _filtered = new FilterFinder();

        _grid = new GridFinder(cellSize: Math.Max(1, GridSize / 20));
        _grid.BuildGrid(_drivers);
    }

    [Benchmark(Baseline = true)]
    public Driver[] BruteForce() => _bruteForce.FindNearest5(_order, _drivers);

    [Benchmark]
    public Driver[] Filtered() => _filtered.FindNearest5(_order, _drivers);

    [Benchmark]
    public Driver[] Grid() => _grid.FindNearest5(_order, _drivers);
}

public class Program
{
    public static void Main(string[] args)
    {
        BenchmarkRunner.Run<FinderBenchmarks>();
    }
}
