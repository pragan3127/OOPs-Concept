using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProjectDemo.Serializable_Concept
{

    //[Serializable] used for only binary formatter
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public override string ToString()
        {
            return $"Id : {Id}, Name :{Name}, Email :{Email}, Password : {Password}";
        }
    }

    public class EmployeeData
    {
        public static void F11() 
        { 
            Employee emp = new Employee() { Id= 1, Name="Pragati", Email="prag@gmail.com",Password="prag@123"};



            //BinaryFormatter bf = new BinaryFormatter(); 

           string data= JsonSerializer.Serialize(emp);
            Console.WriteLine(data);
        }


    }


}
