using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Find the second largest number in a List<int>.

namespace ProjectDemo.Collection_Assignment.Collection_Assignment_Folder
{
    public class SecondLargest
    {
        public static void M10()
        {
            List<int> list = new List<int> { 13, 78, 90, 99, 35, 68, 912, 245 };

             int secondMax =list. Distinct().OrderByDescending(x => x).Skip(1).Max();
            Console.WriteLine(secondMax);
        }
    }
}
