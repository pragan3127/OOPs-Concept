using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Collection_Assignment.Revision
{
    public class ActionDelegates
    {
        public static void D1()
        {
            /*Action<int> isPositive = ele =>
            {
                if (ele > 0)
                    Console.WriteLine($"{ele} Positive Number");
                else
                    Console.WriteLine($"{ele} Negative Number");
            };

            isPositive(19);
            isPositive(-8);*/


            //Predicate<int> isEven = x => x % 2 == 0;
            //Console.WriteLine("Given Number is Even Number : ?  "+isEven(12));

            Func<int, int, int> DoAdd = (a, b) => a + b;
            Console.WriteLine("Addition is : "+DoAdd(12,28));

            Predicate<string> containsA = x => x.Contains("P");
            Console.WriteLine(containsA("Pragati"));





        }
    }
}
