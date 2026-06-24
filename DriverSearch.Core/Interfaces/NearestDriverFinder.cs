using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DriverSearch.Core.Models;

namespace DriverSearch.Core.Interfaces
{
    public interface NearestDriverFinder
    {
        string Name {  get ; }
        Driver[] FindNearest5(Order order, IEnumerable<Driver> drivers);
    }
}
