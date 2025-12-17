using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Find the intersection of two HashSet<int>.

namespace ProjectDemo.Collection_Assignment.HashSet_Assignment
{
    public class Intersection
    {
        public static void A4()
        {
            HashSet<int> set = new HashSet<int> { 1, 2, 3, 4, 5, 6 };
            HashSet<int> set1 = new HashSet<int> { 1, 2, 5, 6, 7, 8, 9 };
        
          var res=  set.Intersect(set1);
            foreach (var item in res)
            {
                Console.WriteLine(item);
            }


        }
    }
}
