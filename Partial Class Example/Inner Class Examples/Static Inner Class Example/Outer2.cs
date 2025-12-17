using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Partial_Class_Example.Inner_Class_Examples.Static_Inner_Class_Example
{
    public class Outer2
    {
        private string outerField = "Hii I am from Outer Field";

        public static class Inner
        {
            public static void Display(Outer2 o)
            {
                Console.WriteLine(o.outerField);
            }
        }
    }

    public class  StaticDemo
    {
        public static void A5()
        {
            Outer2 o = new Outer2();
            Outer2.Inner.Display(o);
        }
        
    }
}
