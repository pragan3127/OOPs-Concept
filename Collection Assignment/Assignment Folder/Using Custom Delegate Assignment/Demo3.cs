using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//4. Implement a delegate to handle string operations (e.g., uppercase, lowercase, reverse).*/


namespace ProjectDemo.Collection_Assignment.Assignment_Folder.Using_Custom_Delegate_Assignment
{
    public delegate string StringDelegate(string name);

    public static class StringOperation
    {
        public static string ToUpperCase(string name) => name.ToUpper();
        public static string ToLowerCase(string name) => name.ToLower();

        public static string Reverse (string name)
        {
            char[] arr = name.ToCharArray();
            Array.Reverse(arr);
            return new string(arr);
        }
    }
    public class Demo3
    {
        public static void A4()
        {
            string input = "Hello Pragati";

            StringDelegate str = StringOperation.ToUpperCase;
            StringDelegate str1 = StringOperation.ToLowerCase;
            StringDelegate str2 = StringOperation.Reverse;

            Console.WriteLine("UpperCase : "+str(input));
            Console.WriteLine();
            Console.WriteLine("LowerCase : "+str1("Bye Pragati"));
            Console.WriteLine();
            Console.WriteLine("Reverse : "+ str2("C# Programming Language"));
        }
    }
}
