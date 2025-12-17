using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/*2) Multiple Derived Classes
    class A { public virtual void Print() => Console.WriteLine("A Print"); }
    class B : A { public override void Print() => Console.WriteLine("B Print"); }
    class C : A { public override void Print() => Console.WriteLine("C Print"); }
    A obj = new C();
    obj.Print();
    Question: Which executes?*/

namespace ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism
{
   public class AB
        {
            public virtual void Print()
            {
                Console.WriteLine("AB Print...");
            }
        }

        public class C : AB
        {
            public override void Print()
            {
                Console.WriteLine("C Print...");
            }
        }

        public class D : AB
        {
            public override void Print()
            {
                Console.WriteLine("D Print...");
            }
        }

        public class ABDemo
        {
            public static void A12()
            {
                AB obj = new C();
                obj.Print();

                Console.WriteLine();
                AB ob = new D();
                ob.Print();
            }
        }
    }
