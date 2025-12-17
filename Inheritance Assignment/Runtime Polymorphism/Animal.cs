using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism
{
    public class Animal
    {
        public virtual void Sound()
        {
            Console.WriteLine("Animal sound...");
        }
    }

    public class Dog : Animal
    {
        public override void Sound()
        {
            Console.WriteLine("Dog Barks...");
        }
    }

    public class Moti : Dog
    {
        public override void Sound()
        {
            Console.WriteLine("Moti Barks Loudly...");
        }
    }

    public class Cat : Animal
    {
        public override void Sound()
        {
            Console.WriteLine("Cat Meows");
        }
    }

    public class AnimalDemo
    {
        public static void A15()
        {
            /*Animal a = new Animal();
            a.Sound();
            Console.WriteLine();
            Animal a2 = new Dog();
            a2.Sound();
            Console.WriteLine();
            Animal a3 = new Cat();
            a3.Sound();
*/

            Animal d = new Moti();
            d.Sound();
        }
    }
}