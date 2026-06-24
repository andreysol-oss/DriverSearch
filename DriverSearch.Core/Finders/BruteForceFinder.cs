using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DriverSearch.Core.Models;

namespace DriverSearch.Core.Finders
{
    public class BruteForceFinder : BaseFinder
    {
        public override string Name => "Brute Force (O(n))";

        public override Driver[] FindNearest5(Order order, IEnumerable<Driver> drivers)
            => TakeTop5(order, drivers);
    }
}
