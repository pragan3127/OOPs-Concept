using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Collection_Assignment.HashSet_Methods_Examples
{
   
    public class Practice
    {
        public static int Cube(int n) => n * n * n;

        public static void Q1()
        {
            HashSet<int> list = new HashSet<int>();
            list.Add(1);
            list.Add(2);
            list.Add(3);
            list.Add(4);
            list.Add(5);
            list.Add(6);

            //using foreach loop
            /*foreach (var item in list)
            {
                Console.WriteLine(item+ " ");
            }*/


            //Action<int> itr = ele => Console.WriteLine(ele);  //IT Is not working here
            
           

        }

    }
}
