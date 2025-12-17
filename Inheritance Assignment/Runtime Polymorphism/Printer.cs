using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism
{
    public class Printer
        {
            public virtual void Print()
            {
                Console.WriteLine("Printer works Printing....");
            }
        }

        public class LaserPrinter : Printer
        {
            public override void Print()
            {
                Console.WriteLine("Printing using Laser Printer..");
            }
        }

        public class InkjetPrinter : Printer
        {
            public override void Print()
            {
                Console.WriteLine("Printing using Inkjet Printer...");
            }
        }

        public class PrinterDemo1
        {
            public static void A21()
            {
                Printer p = new Printer();
                p.Print();
                Console.WriteLine();

                Printer p2 = new LaserPrinter();
                p2.Print();
                Console.WriteLine();

                Printer p3 = new InkjetPrinter();
                p3.Print();

            }
        }
    }


