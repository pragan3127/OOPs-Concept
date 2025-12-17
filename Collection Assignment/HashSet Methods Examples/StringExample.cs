using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Collection_Assignment.HashSet_Methods_Examples
{
    public  class StringExample
    {
       
        public static void Q3()
        {
            HashSet<string> set = new HashSet<string>();

            set.Add("Pragati");
            set.Add("Pruthvi");
            set.Add("Pratiksha");
            set.Add("Dhiraj");
            set.Add("Aniket");

            HashSet<string> set1 = new HashSet<string>();
            set.Add("Pragati");
            set.Add("Pruthvi");
            set.Add("Ganesh");
            set.Add("Mahi");

            //TO PRINT UNION ELEMENTS

            /*  var namess =  set1.Union(set);

                foreach (string name in namess)
                {
                    Console.WriteLine(name + " ");
                }*/


            //TO PRINT INTERSECT ELEMENTS
            var names = set1.Intersect(set);
            foreach (string s in names)
            {
                Console.WriteLine(s + " ");
            }



            //set.Remove("Pragati");

            /*foreach (string name in set)
            {
                Console.WriteLine(name + " ");
            }*/




            bool res = set.Contains("Pragati");
            Console.WriteLine("Set has Name Contains : "+res);

           int result= set.Count();
            Console.WriteLine("The Count of Names : "+result);


        }

       
    }
}
