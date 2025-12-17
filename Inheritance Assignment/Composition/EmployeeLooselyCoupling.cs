using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Composition
{
    public class Address1
    {
        public int Id { get; set; }
        public string LandMark { get; set; }

        public string City { get; set; }
        public string State { get; set; }
        public int ZipCode { get; set; }

        public Address1() { }

        public Address1(int id, string landmark, string city, string state, int zipCode)
        {
            this.Id = id;
            this.LandMark = landmark;
            this.City = city;
            this.State = state;
            this.ZipCode = zipCode;
        }

        public override string ToString()
        {
            return $"Address : [Id : {Id}, LandMark : {LandMark}, City : {City}, State : {State}, ZipCode : {ZipCode}]";
        }
    }

    public class EmployeeLooselyCoupling
    {
        public int EId { get; set; }
        public string EName { get; set; }

        public Address1 Address1 { get; set; }

        public EmployeeLooselyCoupling() { }

        public EmployeeLooselyCoupling(int eId, string eName, Address1 address1)
        {
            this.EId = eId;
            this.EName = eName;
            this.Address1 = address1;
        }
        public EmployeeLooselyCoupling(int eId, string eName)
        {
            this.EId = eId;
            this.EName = eName;
        }

        public override string ToString()
        {
            return $"Employee : [EId : {EId}, EName : {EName}, {Address1}]";
        }
    }

    public class EmployeeData1
    {
        public static void A2()
        {
            Address1 address1 = new Address1(1, "near Deccan Gymkhana Deccan", "Pune", "Maharashtra", 411041);
            EmployeeLooselyCoupling emp = new EmployeeLooselyCoupling(1, "Raju", address1);
            Console.WriteLine(emp);
        }
    }

}
