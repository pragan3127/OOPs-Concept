using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism
{
   
        public class Employee
        {
            public virtual void CalculateSalary()
            {
                Console.WriteLine("Base Employee salary..");
            }
        }

        public class FullTimeEmployee : Employee
        {
            public override void CalculateSalary()
            {
                Console.WriteLine("Full Time Salary 50000");
            }
        }

        public class PartTimeEmployee : Employee
        {
            public override void CalculateSalary()
            {
                Console.WriteLine("Part Time Salary 10000");
            }
        }

        public class EmployeePayment
        {
            public static void A17()
            {
                Employee emp = new Employee();
                emp.CalculateSalary();
                Console.WriteLine();

                Employee emp2 = new FullTimeEmployee();
                emp2.CalculateSalary();
                Console.WriteLine();

                Employee emp3 = new PartTimeEmployee();
                emp3.CalculateSalary();
                Console.WriteLine();
            }
        }
    }


