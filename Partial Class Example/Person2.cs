using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Partial_Class_Example
{
    public partial class Person2
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Person2(int id, string name)
        {
            this.Id = id;
            this.Name = name;
        }
    }
    public partial class Person2
    {
        public Person2()
        { 
            this.Id = 1;
            this.Name = "Pragati";
        }
        public void Display()
        {
            Console.WriteLine($"Person[Id : {Id}, Name : {Name}]");
        }
    }

   public class App1
    {
        public static void A2()
        {
            Person2 p = new Person2();
            p.Display();
            Console.WriteLine();

            Person2 p2 = new Person2(2,"Sanjana");
            p2.Display();
        }
    }
}
