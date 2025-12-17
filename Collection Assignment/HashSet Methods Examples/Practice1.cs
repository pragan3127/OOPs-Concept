using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Collection_Assignment.HashSet_Methods_Examples
{
    public class Practice1
    {
        public static int Cube(int n) => n * n * n;

        public static void Q2()
        {
           IList<int> list = new List<int>();
            list.Add(21);
            list.Add(22);
            list.Add(23);
            list.Add(25);
            list.Add(26);
            list.Add(27);
            list.Add(24);
            list.Add(25);
            list.Add(26);
            list.Add(27);
            //list.Add(null);

            //using foreach loop
           /* foreach (var item in list)
            {
                Console.WriteLine(item + " ");
            }*/

            //Using Action Delegate
            //Action<int> itr = ele => Console.WriteLine(ele);


           /* IEnumerator<int> itr = list.GetEnumerator();
            while (itr.MoveNext())
            {
                Console.WriteLine(itr.Current);
            }*/

           
        }
    }
}
