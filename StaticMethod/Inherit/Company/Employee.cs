using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inherit.Company
{
    public abstract class Employee : IComparable<Employee>, IDisposable
    {
        private string m_Name;
        public Employee()
        {
            //沒有程式碼
        }
        public Employee(string Name)
        { 
            m_Name = Name; 
        }

        public int CompareTo(Employee other)    // this vs other
        {
            //return this.GetPay() - other.GetPay();
            return this.GetPay().CompareTo(other.GetPay());
        }

        public void Dispose()
        {
            //寫好了
        }

        public  string GetName()         // 非多型, virtual?
        {            
            return m_Name;
        }

        public void SetName(string NewName)         // 非多型, virtual?
        {
            m_Name=NewName;
        }


        public abstract int GetPay();   // 多型
    }
}
