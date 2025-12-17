using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoProject.Factory_Method_Design_Pattern
{

    public interface IPizzaFactory
    {
        void Prepare();
    }

    public class VegPizzaFactory : IPizzaFactory
    {
        public void Prepare()
        {
            Console.WriteLine("Preparing Veg Pizza..");
        }
    }

    public class NonVegPizzaFactory : IPizzaFactory
    {
        public void Prepare()
        {
            Console.WriteLine("Preparing Non Veg Pizza..");
        }
    }
    static class PizzaFactory
    {
        public static IPizzaFactory GetPizza(string type = "Veg Pizza")
        {
            if (type == "Veg Pizza")
            {
                return new VegPizzaFactory();
            }
            else
            {
                return new NonVegPizzaFactory();
            }
        }
    }

    public class FactoryPizza
    {
        public static void A4()
        {
            IPizzaFactory ob = PizzaFactory.GetPizza();
            ob.Prepare();
            Console.WriteLine();
            IPizzaFactory ob1 = PizzaFactory.GetPizza("Non- veg");
            ob1.Prepare();

        }
    }

}
