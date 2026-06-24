using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriverSearch.Core.Models
{
    public record Driver(int Id, int X, int Y)
    {
        public double DistanceTo(int x, int y)
            => Math.Sqrt(Math.Pow(X - x, 2) + Math.Pow(Y - y, 2));

        public int SquaredDistanceTo(int x, int y)
            => (X - x) * (X - x) + (Y - y) * (Y - y);
    }
}
