using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PropEvent
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        void test1()
        {
        }
         static void test2()
        {
        }

        private void btnProp_Click(object sender, EventArgs e)
        {
            Book b=new Book();
            b.Title = "環遊世界100天";
            MessageBox.Show(b.Title);

            b.Publisher = "Sams";
            MessageBox.Show(b.Publisher);

            ThreadStart ts1= new ThreadStart(this.test1);
            ThreadStart ts2 = new ThreadStart(Form1.test2);
        }
    }
}
