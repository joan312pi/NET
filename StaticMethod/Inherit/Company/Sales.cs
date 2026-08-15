using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inherit.Company
{
    public class Sales : Employee
    {
        int m_Bonus;
        int m_Commi;

        public Sales()
        {
        }

        public Sales(string Name, int Bonus, int Commi) : base(Name) 
        {
            m_Bonus = Bonus;
            m_Commi = Commi;
        }

        public override int GetPay()
        {
            return m_Bonus+m_Commi;
        }
    }
}
