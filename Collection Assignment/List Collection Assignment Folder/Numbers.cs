using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Create a List<int>, add 10 numbers, and display all elements.

namespace ProjectDemo.Collection_Assignment.Collection_Assignment_Folder
{
    public class Numbers
    {
        public static void M1()
        {
            List<int> num = new List<int>();
            num.Add(23); num.Add(57);
            num.Add(67); num.Add(90);
            num.Add(46); num.Add(24);
            num.Add(46); num.Add(59);
            num.Add(78); num.Add(100);


            foreach (var item in num)
            {
                Console.WriteLine(item+" ");
            }


        }
    }
}
