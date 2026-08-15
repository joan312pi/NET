using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattern.SingletonModule
{
    public class Singleton
    {
        static Singleton s = null;
        Singleton() { }

        public static Singleton CreateObject()
        {
            if (s == null)
            {
                s = new Singleton();
            }
            return s;
        }
    }
}
