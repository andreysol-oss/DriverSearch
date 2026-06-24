using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DriverSearch.Core.Models;

namespace DriverSearch.Core.Finders
{
    public class FilterFinder : BaseFinder
    {
        public override string Name => "Filtered by X/Y (Early Pruning)";

        public override Driver[] FindNearest5(Order order, IEnumerable<Driver> drivers)
        {
            var list = drivers.ToList();
            if (list.Count <= 5) return TakeTop5(order, list);

            var threshold = FindThreshold(order, list);
            var filtered = list.Where(d =>
                Math.Abs(d.X - order.X) <= threshold &&
                Math.Abs(d.Y - order.Y) <= threshold).ToList();

            return TakeTop5(order, filtered.Count >= 5 ? filtered : list);
        }

        private static int FindThreshold(Order order, List<Driver> drivers)
        {
            var random = new Random();
            var sample = drivers.OrderBy(_ => random.Next()).Take(Math.Min(50, drivers.Count)).ToList();
            var dists = sample.Select(d => d.SquaredDistanceTo(order.X, order.Y)).OrderBy(d => d).Take(5).ToList();
            return dists.Count == 5 ? (int)Math.Sqrt(dists.Last()) + 1 : int.MaxValue;
        }
    }
}
