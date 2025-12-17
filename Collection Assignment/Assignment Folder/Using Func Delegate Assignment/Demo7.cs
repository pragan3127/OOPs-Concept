using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//8. Apply a Func<string, string> to transform a list of names into uppercase using LINQ.


namespace ProjectDemo.Collection_Assignment.Assignment_Folder.Using_Func_Delegate_Assignment
{
    public class Demo7
    {
        public static void A8()
        {
            List<string> names = new List<string> { "pragati", "sakshi", "vidya" };

            Func<string, string> toUpper = name => name.ToUpper();

            var result = names.Select(toUpper).ToList();
            Console.WriteLine("Names in Uppercase:  ");

            foreach (var name in result)
            {
                Console.WriteLine(" "+name);
            }
        }
    }
}
