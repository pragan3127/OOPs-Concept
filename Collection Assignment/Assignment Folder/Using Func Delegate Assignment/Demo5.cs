using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//6. Write a Func<string, int> that returns the length of a string.


namespace ProjectDemo.Collection_Assignment.Assignment_Folder.Using_Func_Delegate_Assignment
{
    public class Demo5
    {
       public string SayHello(string name, int age)
        {
            return "Hello " + name + " " + "And u r Age is : " + age;
        }
        public static void A6()
        {
            Func<string, int, string> valid = new Demo5().SayHello;
           string message= valid("Pragati", 24);

            Console.WriteLine(message);
        }
    }
}
