using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Revision
{
    abstract class Vehicle
    {
        private int speed;

        /*public void SetSpeed(int s)
        {
            speed = s;
        }*/

        public int GetSpeed()
        {
            return speed;
        }

        public abstract void Start();   

        public virtual void Drive()     
        {
            Console.WriteLine("Vehicle is moving...");
        }
    }
    class Car : Vehicle
    {
        public override void Start()
        {
            Console.WriteLine("Car starts with a key or push button");
        }

        public override void Drive()   // ✅ Polymorphism (override)
        {
            Console.WriteLine("Car is driving smoothly on the road");
        }

        
    }
    class Bike : Vehicle
    {
        public override void Start()
        {
            Console.WriteLine("Bike starts with a kick or self-start");
        }

        public override void Drive()
        {
            Console.WriteLine("Bike is speeding through traffic");
        }
    }



    public class VehicleData
    {
        public static void M1()
        {
            
            Vehicle car = new Car();
            car.Start();
            Console.WriteLine("Car Speed: " + car.GetSpeed());
            car.Drive();

            Console.WriteLine();

          
            Vehicle bike = new Bike();
            bike.Start();
            Console.WriteLine("Bike Speed: " + bike.GetSpeed());
            bike.Drive();

        }
    }
}
