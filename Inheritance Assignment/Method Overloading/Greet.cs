using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Method_Overloading
{
    
        public class Greet
        {
            public void SayHello()
            {
                Console.WriteLine("Hello!");
            }
            public void SayHello(string name)
            {
                Console.WriteLine("Hello, " + name + "!");
            }
            public void SayHello(string name, int age)
            {
                Console.WriteLine("Hello, " + name + "! You are " + age + " years old.");
            }
        }

        public class GreetDemo
        {
            public static void A7()
            {
                Greet g = new Greet();
                g.SayHello();
                Console.WriteLine();
                Greet g1 = new Greet();
                g1.SayHello("Pragati");
                Console.WriteLine();
                Greet g2 = new Greet();
                g2.SayHello("Sanjana ", 23);
            }
        }
    }


