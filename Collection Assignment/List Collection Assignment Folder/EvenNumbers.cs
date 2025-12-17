using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//From a List<int>, create a new list containing only even numbers.

namespace ProjectDemo.Collection_Assignment.Collection_Assignment_Folder
{
    public class EvenNumbers
    {
        public static void M2()
        {

            //List<int> list = new List<int>() { 1,24,45,56,67,78,89,90,24,35,46,58,60};

            //List<int> evenNumbers = list.Where(n => n % 2 == 0).ToList();

            //Console.WriteLine("Even Numbers : ");

            //foreach (var ele in evenNumbers)
            //{
            //    Console.Write(ele+" ");
            //}

            List<int> list = new List<int> { 1,2,3,4,5,6,7,8,9,10};
            List<int> evenNumbers = new List<int>();

            foreach (var num in list)
            {
                if(num % 2 ==0)
                {
                    evenNumbers.Add(num);
                }
            }

            foreach (var even in evenNumbers)
            {
                Console.WriteLine(even);
            }
        }
    }
}
