using Inherit.Company;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inherit
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            List<Employee> EmpList = new List<Employee>();
            EmpList.Add(new Fulltime("全職員工", 42000));
            EmpList.Add(new Contract("臨時工", 190, 100));
            EmpList.Add(new Sales("業務員", 50000, 100000));
            EmpList.Add(new Wai("外籍勞工", "AR($Q", 190, 200 ));

            EmpList.Sort();

            foreach (Employee emp in EmpList)
            {
                listBox1.Items.Add($"姓名:{emp.GetName()}, 薪水:{emp.GetPay()}");
            }

            Wai w=new Wai();
            w.GetName();

            // 手動資源管理
            Sales s1 = new Sales();
            //s1.Dispose();

            // 自動資源管理
            using (Sales s2 = new Sales()) 
            {
            }   // 自動呼叫s2.Dispose();

            Customer c;
        }
    }
}
