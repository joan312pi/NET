using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StaticMethod
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAbs_Click(object sender, EventArgs e)
        {
            //MyMath m = new MyMath();
            //Console.WriteLine(m.Abs(5));
            //Console.WriteLine(m.Abs(-10));

            Console.WriteLine(MyMath.Abs<int>(5));
            Console.WriteLine(MyMath.Abs<double>(-10.1));

            //Console.WriteLine(MyMath.Abs(-10.3));
        }
    }
}
