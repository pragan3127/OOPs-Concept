using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Insert an element at index 3 in a List<int>.

namespace ProjectDemo.Collection_Assignment.Collection_Assignment_Folder
{
    public class InsertElement
    {
        public static void M8()
        {
            List<int> list = new List<int> { 2, 6, 8, 4, 9 };
            list.Insert(3,7);
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
        }
    }
}
