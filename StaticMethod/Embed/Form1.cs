using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Embed
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEmbed_Click(object sender, EventArgs e)
        {
            Student s1=new Student();
            Trace.WriteLine(s1.ToString()); // Trace.WriteLine(s1);

            Student s2 = new Student("John", 2000, 10, 1);
            Trace.WriteLine(s2.ToString());
        }

        
    }
}
