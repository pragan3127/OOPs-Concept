/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism
{
      public class Student
        {
            public virtual void Result()
            {
                Console.WriteLine("Result is Declared...");
            }
        }

        public class EngineeringStudent : Student
        {
            public override void Result()
            {
                Console.WriteLine("Engineering Result Pass..");
            }

        }

        public class MedicalStudent : Student
        {
            public override void Result()
            {
                Console.WriteLine("Medical Result Fail..");
            }
        }

        public class StudentResult
        {
            public static void A22()
            {
                Student student = new Student();
                student.Result();
                Console.WriteLine();

                Student s1 = new EngineeringStudent();
                s1.Result();
                Console.WriteLine();

                Student s2 = new MedicalStudent();
                s2.Result();
                Console.WriteLine();
            }
        }
    }


*/