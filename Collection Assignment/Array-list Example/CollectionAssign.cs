using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Collection_Assignment.Non___Generic_Examples
{
    

  public  class CollectionAssign
    {
        public record Person(string Name, int Age,string City);
        //record type with positional parameters
        //what is record type?
        //record type is reference type with value based equality
        public static void M5()
        {

            Person p1 = new Person("John", 30,"Pune");
            //p1.Age = 70;
            //we can not change the value of Age because it is init only property
            int[] arr = { 1, 2, 3, 4, 5 };

            //Collection 
            ArrayList list = new ArrayList();

            list.Add(12);
            list.Add(null);

            //Console.WriteLine(list.Capacity);
            list.Add("ABC");
            list.Add(12.5);
            list.Add(12);
            list.Add(null);

            list.Add(true);
            list.Add(5f);
            list.Add(12);
            list.Add(null);

            //Console.WriteLine(list.Capacity);
            list.Add('A');
            list.Add(p1);
            list.AddRange(arr);
            //Console.WriteLine(list.Capacity);
            foreach (Object ele in list)
            {
                Console.WriteLine(ele);
            }
            //IEnumerator res= list.GetEnumerator();
            //  while(res.MoveNext())
            // {
            //   System.Console.WriteLine(res.Current);
            // }
            //list[8] = 9;
            //Console.WriteLine(list.Count);
            //Console.WriteLine(list.IsFixedSize);
            //Console.WriteLine(list[8]);
            //Console.WriteLine(list.IsReadOnly);
            //Console.WriteLine(list.Contains(12)); 




        }
    }
}
