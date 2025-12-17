using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism
{
    public class ConstructorRTPoly
        {
            public virtual void Msg()
            {
                Console.WriteLine("A Msg...");
            }
        }

        public class BA : ConstructorRTPoly
        {
            public override void Msg()
            {
                Console.WriteLine("B Msg...");
            }
        }

        public class ConstructorRunTimePolymorphism
        {
            public static void A13()
            {
                ConstructorRTPoly ob = new BA();
                ob.Msg();
            }
        }
    }


