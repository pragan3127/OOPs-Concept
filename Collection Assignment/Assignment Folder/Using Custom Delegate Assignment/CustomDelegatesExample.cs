using ProjectDemo.Inheritance_Assignment.Composition;
using ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*Custom Delegate
1. Define a custom delegate that takes two integers and returns their difference. Write code to use it.*/

namespace ProjectDemo.Collection_Assignment.Assignment_Folder.Using_Custom_Delegate_Assignment
{
    public delegate int Difference(int x, int y);
    public static class CustomDelegatesExample
    {
        public static int Diff(int a, int b) => a > b ? a - b : b - a;

    }

    public class Demo
    {
        public static void A1()
        {
            Difference diff = CustomDelegatesExample.Diff;
            Console.WriteLine(diff(10,15));

            Console.WriteLine("+++++++++++++++++++++++++++++");

            Console.WriteLine(diff(20, 5));
        }
    }
}
