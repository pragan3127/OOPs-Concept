using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Inheritance_Assignment_Examples
{
    public class Vehicle1
    {
        //public int Id { get; set; }

        //public void Start()
        //{
        //    Console.WriteLine("Vehicle Started");
        //}

        //public void Stop()
        //{
        //    Console.WriteLine("Vehicle Stopped");
        //}

        public void Speed()
        {
            Console.WriteLine("The Vehicle Speed is Maximum...");
        }
    }

    public class Car : Vehicle1
    {
        //public void OpenTrunk()
        //{
        //    Console.WriteLine("Car Trunk Opened");
        //}

        public void CloseTrunk()
        {
            Console.WriteLine("Car Trunk Closed");

        }
        public void Speed()
        {
            Console.WriteLine("The Car Speed is 200 km/h...");
        }
    }

    public class BMW : Car
    {
        //public void ActivateSportMode()
        //{
        //    Console.WriteLine("BMW Sport Mode Activated");
        //}
        public void DeactivateSportMode()
        {
            Console.WriteLine("BMW Sport Mode Deactivated");
        }
        public void Speed()
        {
            Console.WriteLine("The BMW Speed is 250 km/h...");
        }
    }

   public class VehicleInfo
    {
        public static void N1()
        {
            /* Vehicle v = new Vehicle();
             v.Start();
             v.Speed();
             v.Stop();
             Console.WriteLine();*/

            Vehicle1 c = new BMW();
            //c.Start();
            c.Speed();
            //c.Stop();
            /*c.OpenTrunk();
            c.CloseTrunk();*/

            Console.WriteLine();
/*
            BMW b = new BMW();
            b.Start();
            b.Speed();
            b.Stop();
            b.OpenTrunk();
            b.CloseTrunk();
            b.Speed();
            b.ActivateSportMode();
            b.DeactivateSportMode();
            b.Speed();
            Console.WriteLine();*/


        }
    }
}
