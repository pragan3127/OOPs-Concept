/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Abstraction_Assignment
{
    public abstract class Payment
    {
        public abstract void Pay();
    }

    public class CreditCard : Payment
    {
        public override void Pay()
        {
            Console.WriteLine("Payment using Credit Card..");
        }
    }

    public class UPI : Payment
    {
        public override void Pay()
        {
            Console.WriteLine("Payment using UPI...");
        }
    }

    public class Cash : Payment
    {
        public override void Pay()
        {
            Console.WriteLine("Payment using Cash..");
        }
    }

    class PaymentDetail
    {
        public static void A27()
        {
            Payment p = new CreditCard();
            p.Pay();

            Console.WriteLine();

            Payment p1 = new UPI();
            p1.Pay();
            Console.WriteLine();

            Payment p2 = new Cash();
            p1.Pay();
            Console.WriteLine();
        }
    }

}
*/