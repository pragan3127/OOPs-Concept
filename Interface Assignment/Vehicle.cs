using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Interface_Assignment
{
    public interface IVehicle
    {
        public void Start();
        void Stop();
    }
    public class Car : IVehicle
    {
        public void Start()
        {
            Console.WriteLine(" car start bhur bhur bhur");
        }

        public void Stop()
        {
            Console.WriteLine("car has stoped");
        }
    }

    public class Bike : IVehicle
    {
        public void Start()
        {
            Console.WriteLine("Bike is Start...");
        }
        public void Stop()
        {
            Console.WriteLine("Bike is Stop..");
        }
    }

    public class Program1
    {
        public static void R1()
        {
            IVehicle car = new Car();
            car.Start();
            car.Stop();

            Console.WriteLine();

            IVehicle bike = new Bike();
            bike.Start();
            bike.Stop();
        }
    }

}
