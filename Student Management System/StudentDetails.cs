using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Student_Management_System
{
    public partial class Student
    {
        public int RollNo { get; set; }

        public string Name { get; set; }
        public string Course { get; set; }

        public Student(int roll,string name, string course)
        {
            this.RollNo = roll;
            this.Name = name;
            this.Course = course;
        }

        public void ShowBasicDetails()
        {
            Console.WriteLine($"Student[RollNo : {RollNo}, Name : {Name}, Course : {Course}]");
        }
    }
}
