using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Method_Overloading
{
    
        public class Printer
        {
            public Printer() { }
            public void Print(int number)
            {
                Console.WriteLine("Printing integer: " + number);
            }
            public void Print(string text)
            {
                Console.WriteLine("Printing string: " + text);
            }
            public void Print(double number)
            {
                Console.WriteLine("Printing double: " + number);
            }
            public void Print(float number)
            {
                Console.WriteLine("Printing float: " + number);
            }
        }

        public class PrinterDemo
        {
            public static void A8()
            {
                Printer printer = new Printer();
                printer.Print(42);
                printer.Print("Hello, World!");
                printer.Print(3.14);
                printer.Print(2.71f);
            }
        }
    }


