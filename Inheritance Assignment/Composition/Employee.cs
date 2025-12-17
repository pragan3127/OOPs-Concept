using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Composition
{
    public class Address
    {
        public int Id { get; set; }
        public string LandMark { get; set; }

        public string City { get; set; }
        public string State { get; set; }
        public int ZipCode { get; set; }

        //Constructor
        public Address() : this(1, "near Deccan Gymkhana Deccan", "Pune", "Maharashtra", 411041) { }

        public Address(int id, string landMark, string city, string state, int zipCode)
        {
            this.Id = id;
            this.LandMark = landMark;
            this.City = city;
            this.State = state;
            this.ZipCode = zipCode;
        }

        //Tostring

        public override string ToString()
        {
            return $"Address : [Id : {Id}, LandMark : {LandMark}, City : {City}, State : {State}, PinCode : {ZipCode}]";
        }
    }
    public class Employee
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }

        public Address Address { get; set; } = new Address();//tightly coupling

        public Employee() : this(1, "Raju") { }

        public Employee(int empId, string empName, Address address)
        {
            this.EmpId = empId;
            this.EmpName = empName;
            this.Address = address;
        }

        public Employee(int empId, string empName)
        {
            EmpId = empId;
            EmpName = empName;

        }

        public override string ToString()
        {
            return $"Employee : [Employee Id : {EmpId}, Employee Name : {EmpName},{Address}]";
        }
    }
    public class EmployeeData
    {
        public static void A1()
        {
            Employee emp = new Employee();
            Console.WriteLine(emp);
        }
    }

}
