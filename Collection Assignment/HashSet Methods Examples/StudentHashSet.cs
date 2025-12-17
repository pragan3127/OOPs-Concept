using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Collection_Assignment.HashSet_Methods_Examples
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
       
    }
    class StudentHashSet
    {
        public static void Q4()
        {

            HashSet<Student> students = new HashSet<Student>();
            students.Add(new Student());

            students.Add(new Student { Id = 1, Name = "Pragati", Age = 24 });
            students.Add(new Student { Id = 2, Name = "Akshata", Age = 23 });
            students.Add(new Student { Id = 3, Name = "Sarita", Age = 22 });

            foreach (var studentName in students)
            {
                Console.WriteLine($"ID : {studentName.Id}, Name : {studentName.Name}, Age : {studentName.Age}");
            }


        }
    }
}
