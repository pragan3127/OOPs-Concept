using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Sort a List<string> in ascending and descending order.

namespace ProjectDemo.Collection_Assignment.Collection_Assignment_Folder
{
    public class Sorting
    {

        public static void M5()
        {
            List<int> list = new List<int> { 12,34,56,23,98,10,28,58};
            list.Sort();
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("+++++++++++++++");

          int[] arr=  list.OrderByDescending(x => x).ToArray();
            foreach (var num in arr)
            {
                Console.WriteLine(num);
            }
        }
    }
}
