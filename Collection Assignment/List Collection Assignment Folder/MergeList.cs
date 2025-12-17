using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Merge two List<int> and remove duplicates.

namespace ProjectDemo.Collection_Assignment.Collection_Assignment_Folder
{
    public class MergeList
    {
        public static void M11()
        {
            List<int> list = new List<int> { 1,2,3,4,5,6,7,8,9};
            List<int> num = new List<int> { 12,23,34,45,1,2,3,4,89};

         var res=   list.Union(num);
            foreach(var item in res)
            {
                Console.WriteLine(item);
            }
        }
    }
}
