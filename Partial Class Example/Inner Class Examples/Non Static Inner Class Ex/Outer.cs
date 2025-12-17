using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Partial_Class_Example.Inner_Class_Examples.Non_Static_Inner_Class_Ex
{
    public class Outer
    {
        private string outerField = "Outer Field";

        public class Inner
        {
            public void Display(Outer o)
            {
                Console.WriteLine(o.outerField);
            }
        }

    }

    public class NonStatic
    {
        public static void A4()
        {
            Outer o = new Outer();
            Outer.Inner i = new Outer.Inner();
            i.Display(o);
        }
    }
}
