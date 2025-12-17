using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Partial_Model_Class_Examples_Revision
{
    public partial class Employee
    {
        public string Description { get; set; }

        public string Designation { get; set; }

        public void ShowDetails()
        {
            Console.WriteLine($"Employee[Id : {Id}, Name : {Name}, Description : {Description}, Designation : {Designation}]");
        }
    }
}
