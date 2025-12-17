using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Convert a HashSet<int> to a List<int>.

namespace ProjectDemo.Collection_Assignment.HashSet_Assignment
{
    public class ConvertToList
    {
        public static void A9()
        {
            HashSet<int> set = new HashSet<int> { 1,2,3,4,5,6};

            List<int> list = new List<int>(set);
            foreach (int i in list)
            {
                Console.WriteLine(i);
            }
        }
    }
}
