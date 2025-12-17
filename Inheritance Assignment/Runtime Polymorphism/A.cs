using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/*Method Override Output
    class A { public virtual void Show() => Console.WriteLine("A"); }
    class B : A { public override void Show() => Console.WriteLine("B"); }
    A obj = new B();
    obj.Show();
    Question: What will be the output?*/


namespace ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism
{
    public class A
        {
            public virtual void Show()
            {
                Console.WriteLine("A");
            }
        }

        public class B : A
        {
            public override void Show()
            {
                Console.WriteLine("B");
            }
        }

        public class App
        {
            public static void A11()
            {
                A ob = new B();
                ob.Show();
                A ob2 = new A();
                ob2.Show();

                B ob3 = new B();
                ob3.Show();

            }
        }
    }
