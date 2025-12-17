using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Remove duplicate elements from a List<int> without using HashSet.

namespace ProjectDemo.Collection_Assignment.Collection_Assignment_Folder
{
    public class DuplicateList
    {
        public static void M3()
        {
            List<int> list = new List<int> { 1, 2, 3, 2, 3, 4, 5 };
            //list.Sort();

            List<int> uniqueEle = list.Distinct().ToList();
            //list.Distinct().ToList();
            foreach (int num in uniqueEle)
            {
                Console.WriteLine(num);
            }


            //By Using List.Contains() check(manual way)
            /* List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };
             List<int> uniqueNumbers = new List<int>();

             foreach (int num in numbers)
             {
                 if (!uniqueNumbers.Contains(num))
                 {
                     uniqueNumbers.Add(num);
                 }
             }

             foreach (int num in uniqueNumbers)
             {
                 Console.WriteLine(num);
             }*/

            //Using GroupBy(if you want Counts too)

            /*            List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };

                        var uniqueNumbers = numbers.GroupBy(n => n)
                                                   .Select(p => p.Key)
                                                   .ToList();

                        foreach (int num in uniqueNumbers)
                        {
                            Console.WriteLine(num);
                        }*/
            //here select works for unique elements

        }
    }
}
