using ClassLibrary3;
using DesignPattern.SingletonModule;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesignPattern
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSingleton_Click(object sender, EventArgs e)
        {
            //Singleton s1=new Singleton();
            //Singleton s2 = new Singleton();
            //Singleton s3 = new Singleton();            

            Singleton s1=Singleton.CreateObject();
            Singleton s2 = Singleton.CreateObject();
            Singleton s3 = Singleton.CreateObject();
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            //Account acc=new Account();
            Bank TaiwanBank= new Bank();
            Account acc=TaiwanBank.CreateAccount("A123456789");

           // Class1 c=new Class1();
        }
    }
}
