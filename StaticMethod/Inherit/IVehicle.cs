using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inherit
{
    public interface IVehicle
    {
        int Fare { get; set; }

        void Drive();
        void Ride();
    }
}
