using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Check if one HashSet<int> is a subset of another.
//subset means all elements of set 1 present in set2
//- Set A is a superset of Set B if every element of B is also in A.


namespace ProjectDemo.Collection_Assignment.HashSet_Assignment
{
    public  class Subset
    {
        public static void A7()
        {
            HashSet<int> set1 = new HashSet<int> { 1, 2, 3 };
            HashSet<int> set2 = new HashSet<int> { 1, 2, 4, 5 };

          bool res=  set1.IsSubsetOf(set2);
            Console.WriteLine($"Is set1 a subset of set2 ? {res}");

           bool isSuperset= set1.IsSupersetOf(set2);
            Console.WriteLine($"Is set1 a superset of set2 ? :{isSuperset}");
        }
    }
}
