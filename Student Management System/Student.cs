using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Student_Management_System
{
    public partial class Student
    {

        public int Mark1 { get; set; }
        public int Mark2 { get; set; }

        public int Mark3 { get; set; }

        public Student()
        {
            this.Mark1 = 85;
            this.Mark2 = 90;
            this.Mark3 = 95;
        }

        /*public Student(int roll, string name, string course, int m1, int m2, int m3) : this(roll, name, course)
        {
            this.Mark1 = m1;
            this.Mark2 = m2;
            this.Mark3 = m3;
        }*/

        public int CalculateTotal()
        {
           int result = Mark1 + Mark2 + Mark3;
            return result;
        }

        public void ShowResult()
        {
            Console.WriteLine("Total Marks : ");
        }
    }
}
