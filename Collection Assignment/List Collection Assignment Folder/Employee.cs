using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Create a List<Employee> and print employees with salary greater than 30000

namespace ProjectDemo.Collection_Assignment.Collection_Assignment_Folder
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }

        public override string ToString()
        {
            return $"Employee [Id : {Id}, Name : {Name},  Salary :{Salary}]";
        }
    }
    public class EmployeeData
    {
        public static void M12()
        {
            Employee emp = new Employee() { Id=1, Name= "Prapti", Salary= 26000};
            Employee emp1 = new Employee() { Id = 2, Name = "Pranjal", Salary = 36000 };
            Employee emp2 = new Employee() { Id = 3, Name = "Prajakta", Salary = 29000 };
            Employee emp3 = new Employee() { Id = 4, Name = "Pratibha", Salary = 46000 };
            Employee emp4 = new Employee() { Id = 5, Name = "Pradnya", Salary = 56000 };
            Employee emp5 = new Employee() { Id = 6, Name = "Praniti", Salary = 96000 };
            Employee emp6 = new Employee() { Id = 7, Name = "Pramila", Salary = 86000 };

            List<Employee> list = new List<Employee>();
            list.Add(emp); list.Add(emp1);
            list.Add(emp2); list.Add(emp3);
            list.Add(emp4); list.Add(emp5); 
            list.Add(emp6);

            var highSalary=  list.Where(x=> x.Salary>30000);

            Console.WriteLine("Employees with Salary greater than 30000 : ");

            foreach(var employee in highSalary)
            {
                Console.WriteLine($"Id : {employee.Id}, Name : {employee.Name}, Salary : {employee.Salary}");
            }
          


        }
    }
}
