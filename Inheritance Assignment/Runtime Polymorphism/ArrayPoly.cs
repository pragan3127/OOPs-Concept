using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism
{
    public class ArrayPoly
        {
            public virtual void Show()
            {
                Console.WriteLine("Array Elements are : ");
            }
        }

        public class ArrayPoly2 : ArrayPoly
        {
            public override void Show()
            {
                Console.WriteLine("Array elements are shown in brackets : []");
            }
        }


        public class ArrayDemo
        {
            public static void A14()
            {
                ArrayPoly[] array = new ArrayPoly[5];
                array[0] = new ArrayPoly();
                array[1] = new ArrayPoly2();
                array[2] = new ArrayPoly();
                array[3] = new ArrayPoly2();
                array[4] = new ArrayPoly();

                foreach (var item in array)
                {
                    item.Show();
                }

            }
        }
    }


