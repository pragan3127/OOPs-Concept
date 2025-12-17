using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Cache;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Partial_Class_Example.Inner_Class_Examples.Anonymous_Inner_Class_Example
{
    public class OuterDemo
    {
        public static void A7()
        {
            var person = new
            {
                Name = "John Doe",
                Age = 30
            };

            Console.WriteLine(person.Name+ " "+ person.Age);
            Console.WriteLine();
            Console.WriteLine(person.ToString());
            Console.WriteLine();
            Console.WriteLine(person.GetType());
        }
    }
}
