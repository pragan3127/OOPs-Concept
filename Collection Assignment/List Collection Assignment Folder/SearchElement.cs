using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Search for an element in a List<int> using Contains() and IndexOf().

namespace ProjectDemo.Collection_Assignment.Collection_Assignment_Folder
{
    public class SearchElement
    {
        public static void M6()
        {
            List<int> list = new List<int> {2,45,67,12,34,89 };
            bool res =list.Contains(67);
            bool res1 = list.Contains(78);
            Console.WriteLine(res);
            Console.WriteLine(res1);

            Console.WriteLine("++++++++++++++++++");

            int result=list.IndexOf(67);
            Console.WriteLine(result);

            int res2 = list.IndexOf(78);
            Console.WriteLine(res2);
            //if element not found in list then return -1
        }
    }
}
