using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DriverSearch.Core.Finders;
using DriverSearch.Core.Models;

namespace DriverSearch.Core.Finders
{
    public class GridFinder : BaseFinder
    {
        private readonly int _cellSize;
        private Dictionary<(int, int), List<Driver>> _grid;
        public override string Name => $"Grid Index (Cell={_cellSize})";
        private bool _isBuilt;

        public GridFinder(int cellSize = 10)
        {
            _cellSize = cellSize;
            _grid = new Dictionary<(int, int), List<Driver>>();
            _isBuilt = false;
        }

        public void BuildGrid(IEnumerable<Driver> drivers)
        {
            _grid = new Dictionary<(int, int), List<Driver>>();
            foreach (var d in drivers)
            {
                var key = (d.X / _cellSize, d.Y / _cellSize);
                if (!_grid.ContainsKey(key))
                    _grid[key] = new List<Driver>();
                _grid[key].Add(d);
            }
            _isBuilt = true;
        }

        public override Driver[] FindNearest5(Order order, IEnumerable<Driver> drivers)
        {
            if (!_isBuilt)
                BuildGrid(drivers);

            var (cx, cy) = (order.X / _cellSize, order.Y / _cellSize);
            var found = new List<Driver>();

            for (int r = 0; found.Count < 5 && r <= 3; r++)
            {
                for (int dx = -r; dx <= r; dx++)
                {
                    for (int dy = -r; dy <= r; dy++)
                    {
                        if (Math.Abs(dx) != r || Math.Abs(dy) != r && r == 0)
                            continue;
                        var key = (cx + dx, cy + dy);

                        if (_grid.TryGetValue(key, out var cell))
                            found.AddRange(cell);
                    }
                }
            }

            if (found.Count < 5)
            {
                var remaining = drivers
                    .Where(d => !found.Contains(d))
                    .OrderBy(d => d.SquaredDistanceTo(order.X, order.Y))
                    .Take(5 - found.Count);

                found.AddRange(remaining);
            }

            return TakeTop5(order, found);
        }
    }
}


