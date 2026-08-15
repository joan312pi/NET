using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Embed
{
    public class Student 
    {
        private string m_Name;
        private Date m_Birthday;

        public Student()
        {
            m_Name = "從缺";
            m_Birthday = new Date();
        }
        public Student(string name, int year, int month, int day)
        {
            m_Name=name;
            m_Birthday = new Date(year, month, day);
        }

        public override string ToString()
        {
            return $"Name={m_Name}, Birthday={m_Birthday}";
        }
    }
}
