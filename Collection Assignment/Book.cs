using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Collection_Assignment
{
    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string AuthorName { get; set; }

        public override string ToString()
        {
            return $"Book [Id :{Id}, Name : {Name}, Author Name : {AuthorName}]";
        }
       
    }

    public class  BookDemo
    {
        public static void W1()
        {

            Book e11 = new Book() { Id = 1, Name = "C# Programming", AuthorName = "Pragati" };
            Book e12= new Book() { Id = 30, Name = "C Language", AuthorName = "Pruthvi" };
            Book e13 = new Book() { Id = 5, Name = "C# language", AuthorName = "Sanjana" };
            Book e14 = new Book() { Id = 88, Name = "C# Programming Code", AuthorName = "Pratiksha" };
            Book e15 = new Book() { Id = 90, Name = "C# Programming language", AuthorName = "Aniket" };




            IList<Book> book = new List<Book>();
            book.Add(e11);
            book.Add(e12);
            book.Add(e13);
            book.Add(e14);
            book.Add(e15);

            foreach(var item in book)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("+++++++++++++++++++++++++++++");
           Book b= book.FirstOrDefault(ob => ob.Name.Equals("C Language"));
            
            book.Remove(b);

            foreach(var item in book)
                { Console.WriteLine(item); }

            Console.WriteLine("++++++++++++++++++++++++++");

           bool res = book.Contains(e15);
            Console.WriteLine(res);

            Console.WriteLine("+++++++++++++++++++++++++++++++");


          int res1 =  book.Count();
            Console.WriteLine("Count is : "+res1);
            Console.WriteLine("++++++++++++++++++++++++++");

            book.Clear();
            
        }
    }
}
