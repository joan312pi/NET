using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inherit
{
    public class Bus : IVehicle
    {
        public virtual int Fare { get ; set; }

        public void Drive()
        {
            
        }

        public void Ride()
        {
            
        }
    }
}
