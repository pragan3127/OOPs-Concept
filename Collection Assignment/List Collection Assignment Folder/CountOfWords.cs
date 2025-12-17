using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Count how many sentences in a List<string> contain a specific word.

namespace ProjectDemo.Collection_Assignment.Collection_Assignment_Folder
{
    public class CountOfWords
    {
        public static void M9()
        {
            List<string> list = new List<string>()
            {   
                "The cat is sleeping. " ,
                "Dogs are friendly animals. " ,
                "I love my  Cat very much. " ,
                "Birds can fly high."
            };

            string wordToFind = "cat";
            //int count = 0;

           //int count= list.Count(x=> x.Contains(wordToFind,StringComparison.OrdinalIgnoreCase));

           // Console.WriteLine($"Number of Sentences containing {wordToFind} :{count}");
            
            int count = list.Where(x=> x.ToLower().Contains(wordToFind.ToLower())).Count();
            Console.WriteLine(count);

        }
    }
}
