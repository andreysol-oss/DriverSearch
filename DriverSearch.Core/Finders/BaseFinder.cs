using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DriverSearch.Core.Interfaces;
using DriverSearch.Core.Models;

namespace DriverSearch.Core.Finders
{
    public abstract class BaseFinder : NearestDriverFinder
    {
        public abstract string Name { get; }
        public abstract Driver[] FindNearest5(Order order, IEnumerable<Driver> drivers);

        protected static Driver[] TakeTop5(Order order, IEnumerable<Driver> drivers)
        {
            return drivers
                .Select(d => new { Driver = d, Dist = d.SquaredDistanceTo(order.X, order.Y) })
                .OrderBy(x => x.Dist)
                .Take(5)
                .Select(x => x.Driver)
                .ToArray();
        }
    }
}
