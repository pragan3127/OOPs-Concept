/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Abstraction_Assignment
{
    public abstract class Student
    {
        public abstract void Result();
    }

    public class EngiStudent : Student
    {
        public override void Result()
        {
            Console.WriteLine("Engineering Result Pass.");
        }
    }

    public class MedicalStudent : Student
    {
        public override void Result()
        {
            Console.WriteLine("Medical Result Fail..");
        }
    }

    public class StudentRes
    {
        public static void A33()
        {
            Student s = new EngiStudent();
            s.Result();
            Console.WriteLine();

            Student s2 = new MedicalStudent();
            s2.Result();
        }
    }
}
*/