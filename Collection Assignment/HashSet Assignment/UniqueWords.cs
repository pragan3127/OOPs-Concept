using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Extract unique words from a paragraph using HashSet<string>.

namespace ProjectDemo.Collection_Assignment.HashSet_Assignment
{
    public class UniqueWords
    {
        public static void A6()
        {
            string paragraph = "C# is powerful. C# is simple. HashSet helps extract unique words from a paragraph.";

            var uniqueWords = paragraph
                .Split(' ','.')   // break into words
                .Distinct();                                // keep only unique

            foreach (var word in uniqueWords)
            {
                if (!string.IsNullOrWhiteSpace(word))       // skip empty entries
                    Console.WriteLine(word);
            }

        }
    }
}
