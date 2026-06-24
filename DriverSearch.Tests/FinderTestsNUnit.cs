using NUnit.Framework;
using DriverSearch.Core.Finders;
using DriverSearch.Core.Models;
using DriverSearch.Core.Interfaces;

namespace DriverSearch.Tests;

public class FinderTests
{
    // Используем ваш интерфейс NearestDriverFinder
    private static readonly NearestDriverFinder[] Finders = new NearestDriverFinder[]
    {
        new BruteForceFinder(),
        new FilterFinder(),
        new GridFinder()
    };

    [TestCaseSource(nameof(Finders))]
    public void FindNearest5_ReturnsCorrectOrder(NearestDriverFinder finder)
    {
        var order = new Order(10, 10);
        var drivers = new Driver[]
        {
            new Driver(1, 10, 10),
            new Driver(2, 10, 11),
            new Driver(3, 11, 10),
            new Driver(4, 10, 12),
            new Driver(5, 12, 10),
            new Driver(6, 20, 20)
        };

        var result = finder.FindNearest5(order, drivers);

        Assert.That(result.Length, Is.EqualTo(5));
        Assert.That(result[0].Id, Is.EqualTo(1));
        Assert.That(result[1].Id, Is.EqualTo(2));
        Assert.That(result[2].Id, Is.EqualTo(3));
        Assert.That(result[3].Id, Is.EqualTo(4));
        Assert.That(result[4].Id, Is.EqualTo(5));
    }

    [TestCaseSource(nameof(Finders))]
    public void FindNearest5_WithLessThan5Drivers_ReturnsAll(NearestDriverFinder finder)
    {
        var order = new Order(0, 0);
        var drivers = new Driver[]
        {
            new Driver(1, 5, 5),
            new Driver(2, 10, 10),
            new Driver(3, 15, 15)
        };

        var result = finder.FindNearest5(order, drivers);

        Assert.That(result.Length, Is.EqualTo(3));
    }

    [TestCaseSource(nameof(Finders))]
    public void FindNearest5_EmptyList_ReturnsEmpty(NearestDriverFinder finder)
    {
        var order = new Order(0, 0);
        var drivers = Array.Empty<Driver>();

        var result = finder.FindNearest5(order, drivers);

        Assert.That(result.Length, Is.EqualTo(0));
    }

    [Test]
    public void AllFinders_ReturnSameResult()
    {
        var order = new Order(50, 50);
        var drivers = Enumerable.Range(1, 1000)
            .Select(i => new Driver(i, i % 100, (i * 13) % 100))
            .ToArray();

        var expected = new BruteForceFinder().FindNearest5(order, drivers);
        var expectedIds = expected.Select(d => d.Id).OrderBy(id => id).ToArray();

        foreach (var finder in Finders)
        {
            var result = finder.FindNearest5(order, drivers);
            var resultIds = result.Select(d => d.Id).OrderBy(id => id).ToArray();

            Assert.That(resultIds, Is.EqualTo(expectedIds), $"Finder {finder.Name} failed");
        }
    }
}