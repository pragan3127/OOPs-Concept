using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//7. Use a Func<int, bool> to check if a number is prime.

namespace ProjectDemo.Collection_Assignment.Assignment_Folder.Using_Func_Delegate_Assignment
{
    public class Demo6
    {
       
        public static void A7()
        {


            Func<int, bool> prime = (x) =>
            {
                if (x <= 1)
                    return false;
                for (int i = 2; i <= Math.Sqrt(x); i++)
                {
                    if (x % i == 0)
                        return false;
                }
                return true;
            };
            Console.WriteLine("Enter a Number : ");
            int num = Convert.ToInt32(Console.ReadLine());

            if (prime(num))
                Console.WriteLine($"{num} is a Prime Number");
            else
                Console.WriteLine($"{num} is NOT a Prime Number.");

        }
    }
}
