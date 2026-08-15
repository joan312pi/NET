using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inherit.Company
{
    public class Fulltime : Employee
    {
        private int m_Salary;

        public Fulltime()
        {
        }

        public Fulltime(string Name,  int Salary) : base(Name) 
        {
            m_Salary = Salary;
        }
        
        public override int GetPay()
        {
            return m_Salary;
        }
    }
}
