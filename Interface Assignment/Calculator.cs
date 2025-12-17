using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Interface_Assignment
{
    interface ICalculator
    {
      public  double Add(int a, int b);
       public double Subtract(int a, int b);
      public  double Multiply(int a, int b);
    public    double Divide(int a, int b);
    }
    public class Calculator : ICalculator
    {
        public double Add(int a, int b) => a + b;

        public double Subtract(int a, int b) => (a > b) ? a - b : b - a;

        public double Multiply(int a, int b) => a * b;

        public double Divide(int a, int b) => (a > b) ? a / b : b / a;
    }

    public class CalculatorDemo
    {
        public static void M5()
        {
            ICalculator ob = new Calculator();
            Console.WriteLine("Addition is : " + ob.Add(3, 4));
            Console.WriteLine("Subtraction is : " + ob.Subtract(3, 4));
            Console.WriteLine("Multiplication is : " + ob.Multiply(3, 4));
            Console.WriteLine("Division is : " + ob.Divide(10, 5));
        }
    }

}
