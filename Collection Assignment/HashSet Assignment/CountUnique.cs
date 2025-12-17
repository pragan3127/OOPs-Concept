using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Count unique characters in a string using HashSet<char>.

namespace ProjectDemo.Collection_Assignment.HashSet_Assignment
{
    public class CountUnique
    {
        public static void A10()

        {
            string input = "hello world";
            HashSet<char> set = new HashSet<char>(input);
            int count = set.Count();
            Console.WriteLine($"Unique Characters : {count}");
            Console.WriteLine("Characters are : ");
            foreach (char c in set)
            { 
                Console.Write(c+" "); 
            }
        }
    }
}
