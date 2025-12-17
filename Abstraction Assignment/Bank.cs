using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Abstraction_Assignment
{
    public abstract class Bank
    {
        public abstract void GetInterest();
    }

    public class SBI : Bank
    {
        public override void GetInterest()
        {
            Console.WriteLine("SBI Interest 6 percent..");
        }
    }

    public class HDFC : Bank
    {
        public override void GetInterest()
        {
            Console.WriteLine("HDFC Interest 7 percent..");
        }
    }

    public class ICICI : Bank
    {
        public override void GetInterest()
        {
            Console.WriteLine("ICICI Interest 7.5 percent..");
        }
    }

    public class BankDetail
    {
        public static void A31()
        {
            Bank b = new SBI();
            b.GetInterest();
            Console.WriteLine();

            Bank b1 = new HDFC();
            b1.GetInterest();
            Console.WriteLine();

            Bank b2 = new ICICI();
            b2.GetInterest();
            Console.WriteLine();
        }
    }

}
