using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Collection_Assignment.Dictionary_Example
{
   public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        //public decimal Marks { get; set; }

        public override string ToString()
        {
            return $"Student : [Id : {Id}, Name : {Name}]";
        }
    }

    public class StudentData
    {
        public static void S1()
        {
            Student s1 = new Student() {Id= 1, Name="Pratibha" };
            Student s4 = new Student() { Id = 4, Name = "Pradnya" };
            Student s3 = new Student() { Id = 3, Name = "Prachi" };
            Student s2 = new Student() { Id = 2, Name = "Pramila" };
  


            //Dictionary<int,Student> stu = new Dictionary<int,Student>();
            SortedDictionary<int,Student> stu = new SortedDictionary<int,Student>();
            stu.Add(1,s1);
            stu.Add(4,s4);
            stu.Add(2,s3);
            stu.Add(3,s2);

            foreach (var student in stu)
            {
                Console.WriteLine(student);
            }

            Console.WriteLine("++++++++++++++");

           SortedDictionary<int,Student>.KeyCollection keys= stu.Keys;
            Console.Write("Keys collection are : [");
            foreach (var key in keys)
            {
                Console.Write(key+" ");
            }
            Console.WriteLine("]");

            Console.WriteLine("+++++++++++++++++++++");

            SortedDictionary<int, Student>.ValueCollection values =stu.Values;

            Console.Write("Values Collection are : [");
            foreach (var value in values)
            {
                Console.WriteLine(value+" ");
            }
            Console.WriteLine("]");

           /* Action<> table = (num) =>
            {
                for (int i = 1; i <= 10; i++)
                    Console.WriteLine(num * i);
            };

            table(5);*/

            //Predicate<> email = (num)=> !string.IsNullOrEmpty(email)&& email.Con

        }
    }
}
