using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//2. Create a method Calculate that accepts a delegate and two integers, then executes the delegate.


namespace ProjectDemo.Collection_Assignment.Assignment_Folder.Using_Custom_Delegate_Assignment
{

    public delegate int Operation(int x, int y);

    public static  class MathHelper
    {
        public static int DoAdd(int a, int b) => a + b;

        public static int DoSub(int a, int b) => a > b ? a - b : b - a;

        public static int DoMultiply(int a, int b) => a * b;

        public static int DoDivision(int a, int b) => a > b ? a / b : b / a;

    }

    public class Demo1
    {
        public static void A2()
        {
            Operation op = MathHelper.DoAdd;
            Operation op1 = MathHelper.DoSub;
            Operation op2 = MathHelper.DoMultiply;
            Operation op3 = MathHelper.DoDivision;

            Console.WriteLine( op(20, 50));
            Console.WriteLine("++++++++++++++");
            Console.WriteLine(op1(50,10));
            Console.WriteLine("++++++++++++++++++");
            Console.WriteLine(op2(10,50));
            Console.WriteLine("+++++++++++++");
            Console.WriteLine(op3(100,50));
        }
    }
}
