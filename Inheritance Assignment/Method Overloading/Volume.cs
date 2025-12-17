using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Method_Overloading
{
 
        public class Volume
        {
            public int Calculate(int side)
            {
                int volume = side * side * side;

                return volume;
            }
            public double Calculate(double radius, double height)
            {
                double volume = Math.PI * radius * radius * height;

                Console.WriteLine("Volume of Cylinder: " + volume);
                return volume;
            }

            public double Calculate(double l, double w, double h)
            {
                double volume = l * w * h;

                Console.WriteLine("Volume of Box is : " + volume);
                return volume;

            }


        }

        public class VolumeDemo
        {
            public static void A9()
            {
                Volume vol = new Volume();
                double volume = vol.Calculate(4);
                Console.WriteLine("Volume of Cube is  : " + volume);
                vol.Calculate(4);
                Console.WriteLine();
                vol.Calculate(3.5, 7.2);
                Console.WriteLine();
                vol.Calculate(2.0, 3.0, 4.0);
            }
        }
    }


