using ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Predicate
//13. Write a Predicate<int> that checks if a number is even.
//14. Use a Predicate<string> to check if a string starts with the letter "A".
//15. Create a Predicate<Person> to check if a person is older than 18 (define a Person class).
//16.Use a Predicate<int> with List<int>.FindAll() to filter numbers greater than 50.

namespace ProjectDemo.Collection_Assignment.Assignment_Folder.Using_Predicate_Delegate_Assignment
{

    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            this.Name = name;
            this.Age = age;
        }
        public override string ToString()
        {
            return $"Person [ Name : {Name}, Age : {Age}]";
        }
    }
    public class Demo9
    {

        public static void A10()
        {
            //here for person Predicate
            Person p1 = new Person("Pragati", 24);
            Person p2 = new Person("Mahi", 17);
            

            Predicate<Person> isOlderThan18 = person => person.Age > 18;

            Console.WriteLine($"{p1.Name} older than 18 ? {isOlderThan18(p1)}");
            Console.WriteLine($"{p2.Name} older than 18 ? {isOlderThan18(p2)}");

            Console.WriteLine("++++++++++++++++++++++++++++++");
            Predicate<int> isEven = num => num % 2 == 0;
            Console.WriteLine(isEven(1000));
            Console.WriteLine(isEven(7));


            Console.WriteLine("+++++++++++++++++++++++++++++++++++");

            Predicate<string> startingLetter = letter => letter.StartsWith('a');
            Console.WriteLine("Starting Letter is True : ? "+startingLetter("Pragati"));

            Console.WriteLine("+++++++++++++++++++++++++++++++++++");

            List<int> numbers = new List<int>();
            numbers.Add(1);
            numbers.Add(2);
            numbers.Add(3);
            numbers.Add(45);
            numbers.Add(80);
            numbers.Add(99);

            Predicate<int> greaterNum = numbers => numbers > 50;
            Console.WriteLine(greaterNum(46));


            Console.WriteLine("+++++++++++++++++++++++++++++++++++");

            Predicate<int> isOdd = num => num % 2 != 0;
            Console.WriteLine("The Given Number is Odd ? " + isOdd(1000));

            Console.WriteLine("++++++++++++++++++++++++++++++++");


            Predicate<int> isPositive = num => num > 0;
            Console.WriteLine("The Given Number is Positive ? " + isPositive(-9));
            Console.WriteLine("The Given Number is Positive ? " + isPositive(56));

            Console.WriteLine("+++++++++++++++++++++++++++++++++++++++");

            Predicate<int> isNegative = num => num < 0;
            Console.WriteLine("The Given Number is Negative ? " + isNegative(78));
            Console.WriteLine("The Given Number is Negative ? " + isNegative(-89));
            Console.WriteLine("++++++++++++++++++++++++++++++++++++++");

            Predicate<int> isMax = num => num > 100;
            Console.WriteLine("Given  Number is Maximum ? "+isMax(12));
            Console.WriteLine("Given Number is Maximum ? "+isMax(1290));

            Console.WriteLine("+++++++++++++++++++++++++++++++++++");

            Predicate<int> isMin = num => num < 100;
            Console.WriteLine("Given Number is Minimum ? "+isMin(20));
            Console.WriteLine("Given Number is Minimum ? "+isMin(120));
            Console.WriteLine("++++++++++++++++++++++++++++++");











        }
    }
}