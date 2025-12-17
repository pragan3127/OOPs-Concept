using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism
{
    
        public class ShapeA
        {
            public virtual double GetArea()
            {
                return 0;
            }
        }

        public class Circle1 : ShapeA
        {
            public double Radius { get; set; }

            public Circle1() { }

            public Circle1(double radius)
            {
                this.Radius = radius;
            }

            public override double GetArea()
            {
                return 2 * Math.PI * Radius * Radius;
            }
        }

        public class Recta : ShapeA
        {
            public double Length { get; set; }
            public double Width { get; set; }

            public Recta() { }

            public Recta(double length, double width)
            {
                this.Width = width;
                this.Length = length;
            }

            public override double GetArea()
            {
                return Length * Width;
            }
        }

        public class ShapeADemo
        {
            public static void A24()
            {
                ShapeA shapeA = new ShapeA();
                shapeA.GetArea();
                Console.WriteLine();

                ShapeA s1 = new Circle1(3.5);
                Console.WriteLine("Area of Circle is  : " + s1.GetArea());
                Console.WriteLine();

                ShapeA s2 = new Recta(5, 8);
                Console.WriteLine("Area of Rectangle is : " + s2.GetArea());

            }
        }
    }


