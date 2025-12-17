using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Abstraction_Assignment
{
    public abstract class Employee
    {
        public abstract void CalculateSalary();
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

    public class EmployeeSalary
    {
        public static void A28()
        {
            Employee e = new PartTimeEmployee();
            e.CalculateSalary();
            Console.WriteLine();

            Employee e2 = new FullTimeEmployee();
            e2.CalculateSalary();
        }
    }

}
