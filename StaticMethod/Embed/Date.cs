using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Embed
{
    public class Date
    {
        private int m_Year;
        private int m_Month;
        private int m_Day;

        public Date() : this(1970, 1, 1)   // m_Year=0,  m_Month=0, m_Day=0
        {
        }
        public Date(int Year, int Month, int Day)
        {
            m_Year = Year;
            m_Month = Month;
            m_Day = Day;
        }        
        public override string ToString()
        {
            return $"{m_Year}年{m_Month}月{m_Day}日";
        }
    }
}
