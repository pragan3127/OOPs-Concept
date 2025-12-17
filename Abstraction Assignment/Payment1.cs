using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Abstraction_Assignment
{
    public abstract class Payment1
    {
         public string GenerateTransactionId { get; set; }

        public abstract void MakePayment(double  amount);

        public void GenerateTransactionId2()
        {
            GenerateTransactionId = Guid.NewGuid().ToString();
            Console.WriteLine($"Transaction Id is : {GenerateTransactionId}");
        }
    }


    public class CreditCardPayment : Payment1
    {
        public override void MakePayment(double amount)
        {
            Console.WriteLine($"Rs. {amount}  is succeessfully Debited.");
        }
    }

    public class UpiPayment : Payment1
    {
        public override void MakePayment(double amount)
        {
            Console.WriteLine($"Rs. {amount} is successfully debited from your bank account..");
        }
    }


   public class Program2
    {
        public static void M1()
        {
            
            
            Payment1 payment = new CreditCardPayment();
            payment.GenerateTransactionId2();
            payment.MakePayment(1000);
           

            Console.WriteLine("+++++++++++++++++++++++++++++");

            Payment1 pay = new UpiPayment();
            pay.GenerateTransactionId2();
            pay.MakePayment(5000);
        }
    }

}
