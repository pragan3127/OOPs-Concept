using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Collection_Assignment
{
    public class Employee :IComparable<Employee>
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public decimal Salary { get; set; }


        public override string ToString()
        {
            return $"Employee [ Id : {this.Id}, Name :{this.Name}, Salary : {this.Salary}]";
        }

        public int CompareTo(Employee? ob)
        {
            if(this.Id> ob.Id)
            {
                return 1;
            }
            else if(this.Id< ob.Id)
            {
                return -1;
            }
            else
            {
                return 0;
            }
        }
    }

   public  class IdWiseCollection : IComparer<Employee>
    {
        public int Compare(Employee x, Employee y)
        {
            return x.Id.CompareTo(y.Id);
        }
    }

    public class EmployeeAssignDetails
    {
        public static void S1()
        {

            Employee e1 = new Employee() {Id= 1, Name= "Pragati", Salary= 2000 };
            Employee e2 = new Employee() { Id = 12, Name = "Pruthvi", Salary = 2100 };
            Employee e3 = new Employee() { Id = 13, Name = "Pratiskha", Salary = 2200 };
            Employee e4 = new Employee() { Id = 15, Name = "Sanjana", Salary = 2300 };
            Employee e5 = new Employee() { Id = 19, Name = "Praju", Salary = 2400 };

            IdWiseCollection iwc = new IdWiseCollection();

            //HashSet<Employee> emp = new HashSet<Employee>();



            SortedSet<Employee> emp = new SortedSet<Employee>();
            emp.Add(e1);
            emp.Add(e2);
            emp.Add(e3);
            emp.Add(e4);
            emp.Add(e5);

            foreach (Employee e in emp)
            {
                Console.WriteLine(e);
            }
        }
    }
}
