using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Abstraction_Assignment
{
    public abstract class ShapeA
    {
        public string Color { get; set; }
        public bool IsFilled { get; set; }

        public ShapeA(string color, bool isFilled)
        {
            Color = color;
            IsFilled = isFilled;
        }
        public ShapeA() : this("Red", true) { }
        public abstract double GetArea();

    }

    public class Rectangle : ShapeA
    {
        public double Width { get; set; }
        public double Length { get; set; }

        public Rectangle() : this(5, 4) { }

        public Rectangle(double width, double length)
        {
            this.Width = width;
            this.Length = length;
        }

        public override double GetArea()
        {
            return Width * Length;
        }
    }

    public class ShapeDe1
    {
        public static void A26()
        {
            ShapeA s = new Rectangle();
            Console.WriteLine(s.GetArea());

            Console.WriteLine();

            ShapeA s1 = new Rectangle(3, 4);
            Console.WriteLine(s1.GetArea());
        }
    }
}
