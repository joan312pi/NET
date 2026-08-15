using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaticMethod
{
    public class MyMath
    {
        static int n = 0;
        MyMath()        //預設建構函式
        {
        }

        public static T Abs<T>(T Value)   // int, float, double, decimal, ...
        {
            dynamic n = Value;              // dynamic動態語言
            return n >= 0 ? n : -n;
        }
    }
    //public static class MyMath
    //{
    //    static  MyMath() { }
    //    public static int Abs(int Value)
    //    {
    //        return Value >= 0 ? Value : -Value;
    //    }

    //    //客製化做不完
    //    public static double Abs(double Value)
    //    {
    //        return Value >= 0 ? Value : -Value;
    //    }
    //}
}
