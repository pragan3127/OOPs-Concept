using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism
{
        public class Shape
        {
            public string Color { get; set; }
            public Boolean Filled { get; set; }

            public Shape()
            {
                this.Color = "Red";
                this.Filled = false;
            }

            public Shape(string color, Boolean filled)
            {
                this.Color = color;
                this.Filled = filled;
            }
            public virtual double GetArea()
            {
                return 0;
            }
            public virtual double GetPerimeter()
            {
                return 0;
            }

            public override string ToString()
            {
                return $"Shape : [Color : {Color}, IsFilled : {Filled}]";
            }


        }

        public class Circle : Shape
        {
            public double Radius { get; set; }
            public Circle()
            {
                this.Radius = 4;
            }
            public Circle(double radius)
            {
                this.Radius = radius;
            }

            public Circle(double radius, string color, Boolean filled) : base(color, filled)
            {
                this.Radius = radius;

            }

            public override double GetArea()
            {
                return Math.PI * Radius * Radius;
            }

            public override double GetPerimeter()
            {
                return 2 * Math.PI * Radius;
            }

            public override string ToString()
            {
                return $"Circle [Radius : {Radius}, {base.ToString()}]";
            }
        }

        public class Rectangle : Shape
        {
            public double Width { get; set; }
            public double Length { get; set; }

            public Rectangle()
            {
                this.Width = 4;
                this.Length = 4;

            }
            public Rectangle(double width, double length)
            {
                this.Width = width;
                this.Length = length;
            }
            public Rectangle(double width, double length, string color, Boolean filled) : this(width, length)
            {

                this.Color = color;
                this.Filled = filled;
            }

            public override double GetArea()
            {
                return Length * Width;
            }
            public override double GetPerimeter()
            {
                return 2 * (Length + Width);
            }

            public override string ToString()
            {
                return $"Rectangle : [Width : {Width}, Length : {Length}, {base.ToString()}]";
            }



        }

        public class ShapeDemo
        {
            public static void A10()
            {
                Shape s = new Circle();
                double result = s.GetArea();
                Console.WriteLine("Area of Circle : " + result);
                Console.WriteLine();
                double result1 = s.GetPerimeter();
                Console.WriteLine("Perimeter of Circle : " + result1);

                Console.WriteLine();

                Shape s1 = new Rectangle(4, 5);
                double res = s1.GetPerimeter();
                Console.WriteLine("Perimeter of Rectangle : " + s1);
                Console.WriteLine();
                double res1 = s1.GetArea();
                Console.WriteLine("Area of Rectangle : " + res1);



            }
        }
    }


