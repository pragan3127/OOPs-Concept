using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Create a HashSet<string> and perform add, remove, and contains operations.

namespace ProjectDemo.Collection_Assignment.HashSet_Assignment
{
    public class OperationsPerform
    {
        public static void A1()
        {
            HashSet<string> set = new HashSet<string>();
            set.Add("Hii");
            set.Add("Byyy");
            set.Add("See You Later");
            set.Add("Always Welcome!!!");


            foreach (string s in set)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine("++++++++++++");
            set.Remove("Byyy");
            foreach (string s in set)
            { Console.WriteLine(s); }

            Console.WriteLine("+++++++++++++++++");

            bool res = set.Contains("Hii");
            Console.WriteLine(res);

            //Or by using if else condition

            if (set.Contains("Always Welcome!!!"))
            { 
                Console.WriteLine("Always Welcome!!! is present in the HashSet");
            }
            else
            {
                Console.WriteLine("Always Welcome!!! is NOT Present in HashSet");
             }

        }
    }
}
