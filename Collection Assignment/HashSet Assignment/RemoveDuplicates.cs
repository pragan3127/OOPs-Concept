using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Remove duplicates from a List<int> by converting it to a HashSet.

namespace ProjectDemo.Collection_Assignment.HashSet_Assignment
{
    public class RemoveDuplicates
    {
        public static void A2()
        {
            List<int> list = new List<int> { 1,2,3,4,2,3,4,5};

            HashSet<int> set = new HashSet<int>(list);
            Console.WriteLine("Unique Elements :");
            foreach(int i in set)
            {
                Console.WriteLine(i);
            }
        }
    }
}
