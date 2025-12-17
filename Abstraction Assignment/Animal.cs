using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Abstraction_Assignment
{
    public abstract class Animal
    {
        public string Name { get; set; }

        public int Age { get; set; }

        public abstract void Sound();
        


        public Animal()
        {

        }
        public Animal(string name)
        {
            Name = name;
        }



    }

    public class Dog : Animal
    {

        public Dog(string name, int age)
        {
            base.Name = name;
            base.Age = age;
        }

        public Dog()
        {
            this.Name = "Tommy";
            this.Age = 12;

        }
        public override void Sound()
        {
            Console.WriteLine("Dogs are Barking...");
        }

        public override string ToString()
        {
            return $"Dog Name : {Name}, Age : {Age}";
        }
    }

    class AnimalD
    {
        public static void A25()
        {
            Animal a = new Dog("Moti", 23);
            a.Sound();
        }
    }

}
