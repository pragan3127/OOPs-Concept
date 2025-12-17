using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Abstraction_Assignment
{
    public abstract class Vehicle
    {
        public abstract void Speed();
    }
    public class Car : Vehicle
    {
        public override void Speed()
        {
            Console.WriteLine("Car Speed 120");
        }
    }

    public class Bike : Vehicle
    {
        public override void Speed()
        {
            Console.WriteLine("Bike Speed 80");
        }
    }

    public class VehicleDemo
    {
        public static void A29()
        {
            Vehicle v = new Car();
            v.Speed();
            Console.WriteLine();
            Vehicle v1 = new Bike();
            v1.Speed();
        }
    }

}
