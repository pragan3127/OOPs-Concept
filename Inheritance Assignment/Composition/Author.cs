using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Composition
{
    public class Author
    {

        public string Name { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }

        public Author() { }
        public Author(string name, string email, string gender)
        {
            this.Name = name;
            this.Email = email;
            this.Gender = gender;
        }

        public void GetEmail()
        {
            Console.WriteLine("Author Email: " + this.Email);
        }

        public override string ToString()
        {
            return $"Author: [Name: {Name}, Email: {Email}, Gender : {Gender}]";
        }
    }

    public class Book
    {
        public string Name { get; set; }
        public Author Author { get; set; }
        public double Price { get; set; }
        public int Qty { get; set; }

        public Book() { }
        public Book(string name, Author author, double price, int qty)
        {
            this.Name = name;
            this.Author = author;
            this.Price = price;
            this.Qty = qty;
        }

        public void SetPrice(double price)
        {
            this.Price = price;
        }
        public double SetQuantity()
        {
            return this.Qty;
        }

        public override string ToString()
        {
            return $"Book: [Name: {Name}, {Author}, Price : {Price}, Quantity : {Qty}]";
        }

    }

    public class BookData
    {
        public static void A3()
        {



            Author author = new Author("Pragati", "prag123@gmail.com", "Female");
            author.GetEmail();
            Console.WriteLine(author);

            Console.WriteLine();
            Author author1 = new Author("Ganesh", "ganesh3127@gmail.com", "Male");
            author1.GetEmail();
            Console.WriteLine();


            Book book = new Book("Story Books", author, 2000, 500);
            book.SetPrice(250);
            Console.WriteLine(book);
            Console.WriteLine();
            Book b1 = new Book("C# Programming", author, 400, 350);
            book.SetQuantity();
            Console.WriteLine(b1);


        }
    }

}
