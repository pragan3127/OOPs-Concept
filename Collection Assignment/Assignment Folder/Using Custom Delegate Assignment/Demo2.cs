using ProjectDemo.Interface_Assignment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//3. Write a program where a delegate is used to switch between addition, subtraction, multiplication, and division dynamically.


namespace ProjectDemo.Collection_Assignment.Assignment_Folder.Using_Custom_Delegate_Assignment
{
    public delegate int Calculator(int x, int y);

    public static class MathHepler1
    {
        public static int Add(int a, int b) => a + b;
        public static int Subtract(int a, int b) => a > b ? a - b : b - a;
        public static int Multiply(int a, int b) => a * b;
        public static int Divide(int a, int b) => a > b ? a / b : b / a;
    }
    public class Demo2
    {
        public static void A3()
        {
            Calculator cal = MathHepler1.Add;
            Calculator cal3 = MathHepler1.Subtract;
            Calculator cal1 = MathHepler1.Divide;
            Calculator cal2 = MathHepler1.Multiply;


            Console.WriteLine("Addition is : " + cal(10, 20));
            Console.WriteLine("+++++++");
            Console.WriteLine("Subtraction is : "+cal3(50,60));
            Console.WriteLine();
            Console.WriteLine("Multiplication is : "+cal2(20,30));
            Console.WriteLine();
            Console.WriteLine("Division is : " + cal1(100, 40));
        }
    }
}
