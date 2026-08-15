using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inherit.Company
{
    public class Contract : Employee
    {
        private int m_Rate;
        private int m_Hours;

        public Contract()
        {
        }

        public Contract(string Name, int Rate, int Hours) : base(Name)
        {
            m_Rate = Rate;
            m_Hours=Hours;
        }

        public override int GetPay()
        {
            return m_Rate*m_Hours;
        }
    }
}
