using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Inherit.Company
{
    public class Wai : Contract
    {
        string m_HomeName;
        public Wai()
        {
        }
        public Wai(string Name, string HomeName, int Rate, int Hours)
            : base(Name, Rate, Hours)
        {
            m_HomeName = HomeName;
        }

        public new string GetName()         // 非多型, virtual?
        {
            return $"{base.GetName()}({m_HomeName})";
        }

        public override int GetPay()
        {
            return base.GetPay()/2;
        }
    }
}
