using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism
{
        public class Payment
        {

            public virtual void Pay()
            {
                Console.WriteLine("Payment is in Process...");
            }
        }

        public class CreditCard : Payment
        {
            public override void Pay()
            {
                Console.WriteLine("Payment is Done By Using Credit Card...");
            }
        }

        public class UPI : Payment
        {
            public override void Pay()
            {
                Console.WriteLine("Payment is Done By Using UPI....");
            }
        }

        public class Cash : Payment
        {
            public override void Pay()
            {
                Console.WriteLine("Payment is Done By Using Cash...");
            }
        }

        public class PaymentMode
        {
            public static void A16()
            {
                Payment p = new Payment();
                p.Pay();
                Console.WriteLine();

                Payment p2 = new CreditCard();
                p2.Pay();
                Console.WriteLine();

                Payment p3 = new UPI();
                p3.Pay();
                Console.WriteLine();

                Payment p4 = new Cash();
                p4.Pay();
                Console.WriteLine();
            }
        }
    }




