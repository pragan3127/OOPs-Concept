using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Interface_Assignment
{
    public interface IStudent
    {
        int Id { get; set; }
        string Name { get; set; }
        void Display();

    }

    public class StudentDemo : IStudent
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public void Display()
        {
            Console.WriteLine($"Student :[Student ID : {Id},Student Name : {Name}]");
        }


    }


    public class Student1
    {

        public static void M1()
        {

            IStudent ob = new StudentDemo();
            ob.Display();
        }
    }

}
