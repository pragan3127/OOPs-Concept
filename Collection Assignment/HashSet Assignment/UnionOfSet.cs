using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Find the union of two HashSet<int>.

namespace ProjectDemo.Collection_Assignment.HashSet_Assignment
{
    public class UnionOfSet
    {
        public static void A3()
        {
            HashSet<int> set = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> set1 = new HashSet<int> { 1, 4, 5, 8, 9, 0, 11, 23 };

            var res = set.Union(set1);
            foreach (var item in res)
            {
                Console.WriteLine(item);
            }
        }
    }
}
