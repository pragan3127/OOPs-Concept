using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Interface_Assignment
{
    public interface IShape
    {
       public double CalculateArea();
    }

    public class Circle : IShape
    {
        public double Radius { get; set; }

        public Circle() : this(4) { }
        public Circle(double radius)
        {
            this.Radius = radius;
        }

        public double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    public class Rectangle : IShape
    {
        public double Length { get; set; }
        public double Width { get; set; }


        public Rectangle() : this(4, 5) { }
        public Rectangle(double length, double width)
        {
            this.Width = width;
            this.Length = length;
        }
        public double CalculateArea()
        {
            return Length * Width;
        }
    }
    public class Shape1
    {
        public static void R2()
        {
            IShape ob = new Circle();
            Console.WriteLine("Area of Circle is : " + ob.CalculateArea());

            Console.WriteLine();

            IShape ob1 = new Rectangle();
            Console.WriteLine("Area of Rectangle is : " + ob1.CalculateArea());

            Console.WriteLine();

            IShape ob2 = new Rectangle(3, 4);
            Console.WriteLine("Area of Rectangle is : " + ob2.CalculateArea());
        }
    }
}

