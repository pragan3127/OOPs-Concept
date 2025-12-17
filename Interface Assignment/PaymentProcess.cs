using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Interface_Assignment
{
    interface IPayment
    {
        void ProcessPayment();
    }

    public class CreditCardPayment : IPayment
    {
        public void ProcessPayment()
        {
            Console.WriteLine("Payment by using Credit Card..");
        }
    }
    public class Payment : IPayment
    {
        public void ProcessPayment()
        {
            Console.WriteLine("Payment by using PayPalPayement..");
        }
    }
    public class PaymentProcess
    {
        public static void M7()
        {
            IPayment ob = new Payment();
            ob.ProcessPayment();
            Console.WriteLine();
            IPayment ob1 = new CreditCardPayment();
            ob1.ProcessPayment();
        }
    }

}
