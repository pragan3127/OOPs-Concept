using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Partial_Model_Class_Examples_Revision
{
    public partial class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Email { get; set; }

        public void JobDetails()
        {
            Console.WriteLine($"Employee[Id : {Id}, Name : {Name}, Email : {Email}]");
        }
    }
}
