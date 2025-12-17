using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//Action
//9. Create an Action<string> that prints a message to the console.
//10. Write an Action<int> that prints whether a number is positive, negative, or zero.
//11. Use an Action<string, int> to display a name and age together.
//12. Chain multiple Action delegates to log a message and then print its length.


namespace ProjectDemo.Collection_Assignment.Assignment_Folder.Using_Action_Delegate_Assignment
{
    public class Demo8
    {
        public static void A9()
        {
            Action<string> message = msg => { Console.WriteLine(msg); };
            message("Hello Pragati, this is Action Delegate");

            Console.WriteLine("++++++++++++++++++++++");

            Action<int> checkNumber = ele =>
            {
                if(ele >0)
                    Console.WriteLine($"{ele} Positive Number");
                else
                    Console.WriteLine($"{ele} Negative Number");
            };

            checkNumber(19);
            checkNumber(-8);

            Console.WriteLine("++++++++++++++++++++");

            Action<string, int> showDetail = (name, age) =>
            {
                Console.WriteLine($"Name : {name} , Age : {age}");
            };
            showDetail("Pragati", 24);
            showDetail("Ganesh", 29);

            Console.WriteLine("+++++++++++++++++++++");

            Action<string> logMessage = msg =>
            {
                Console.WriteLine($"Message : {msg}");
            };
            Action<string> printLength = msg =>
            {
                Console.WriteLine($"Message Length : {msg.Length}");
            };

            Action<string> chainedActions = logMessage + printLength;

            chainedActions("Hello Pragati");
        }
    }
}
