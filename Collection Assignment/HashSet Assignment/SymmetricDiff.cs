using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Find the symmetric difference between two HashSet<int>.

namespace ProjectDemo.Collection_Assignment.HashSet_Assignment
{
    public class SymmetricDiff
    {
        public static void A8()
        {
            HashSet<int> set1 = new HashSet<int> { 1, 2, 3, 4 };
            HashSet<int> set2 = new HashSet<int> { 3, 4, 5, 6 };

          var res=  set1.Union(set2).Except(set1.Intersect(set2));

            Console.WriteLine("Symmetric Difference : ");
            foreach (int num in res)
            {
                Console.WriteLine(num);
            } 
            
            //output
            //5 , 6 , 1, 2
        }
    }
}
