using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism
{
   public class Bank
        {
            public virtual void GetIntersetRate()
            {
                Console.WriteLine("Interest as per...");
            }
        }

        public class SBI : Bank
        {
            public override void GetIntersetRate()
            {
                Console.WriteLine("SBI Interest 6 Percent");
            }
        }

        public class HDFC : Bank
        {
            public override void GetIntersetRate()
            {
                Console.WriteLine("HDFC Interest 7 Percent");
            }
        }

        public class ICICI : Bank
        {
            public override void GetIntersetRate()
            {
                Console.WriteLine("ICICI Interest 7.5 Percent");
            }
        }

        public class BankInterest
        {
            public static void A20()
            {
                Bank b = new Bank();
                b.GetIntersetRate();
                Console.WriteLine();

                Bank b1 = new SBI();
                b1.GetIntersetRate();
                Console.WriteLine();

                Bank b2 = new HDFC();
                b2.GetIntersetRate();
                Console.WriteLine();

                Bank b3 = new ICICI();
                b3.GetIntersetRate();
                Console.WriteLine();

            }
        }
    }


