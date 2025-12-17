using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Abstraction_Assignment
{
    public abstract class Printer
    {
        public abstract void Print();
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
            Console.WriteLine("Printing using Inkjet Printer..");
        }
    }

    public class PrinterDe
    {
        public static void A32()
        {
            Printer p = new LaserPrinter();
            p.Print();
            Console.WriteLine();

            Printer p1 = new InkjetPrinter();
            p1.Print();
        }
    }

}
