using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism
{
      public class Vehicle
        {
            public virtual void Speed()
            {
                Console.WriteLine("Vehicle Speed ..");
            }
        }

        public class Car : Vehicle
        {
            public override void Speed()
            {
                Console.WriteLine("Car Speed is 120");
            }
        }
        public class Bike : Vehicle
        {
            public override void Speed()
            {
                Console.WriteLine("Bike Speed is 80");
            }
        }

        public class VehicleDetail
        {
            public static void A18()
            {
                Vehicle v = new Vehicle();
                v.Speed();
                Console.WriteLine();

                Vehicle car = new Car();
                car.Speed();
                Console.WriteLine();

                Vehicle bike = new Bike();
                bike.Speed();
                Console.WriteLine();
            }
        }
    }

