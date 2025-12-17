using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Partial_Class_Example.Inner_Class_Examples.Private_Inner_Class_Example
{
  public  class OuterClass
    {
        private string outerField = "Unknown";

        private class Inner
        {
            public void Display(OuterClass o)
            {
                Console.WriteLine(o.outerField);

            }
        }
        public void GetInnerClassData()
        {
            Inner inner = new Inner();
            inner.Display(this);
        }
    }

    public class PrivateClassDemo
    {
        public static void A6()
        {
            OuterClass o = new OuterClass();
            o.GetInnerClassData();
        }
    }
}
