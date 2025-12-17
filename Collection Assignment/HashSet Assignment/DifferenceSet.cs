using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Find the difference between two HashSet<int>.

namespace ProjectDemo.Collection_Assignment.HashSet_Assignment
{
    public class DifferenceSet
    {
        public static void A5()
        {
            HashSet<int> set1 = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> set2 = new HashSet<int> { 3, 4, 5, 6, 7 };

            var difference = set1.Except(set2);
            Console.WriteLine("Difference in set1 but not in set2");
            foreach (var num in difference)
            {
                Console.WriteLine(num);
            }
            Console.WriteLine("++++++++++++++");
            var diff = set2.Except(set1);
            foreach (int num in diff)
            {
                Console.WriteLine(num); 
            }
        }
    }
}
