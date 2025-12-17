using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Abstraction_Assignment
{
    public abstract class BillingSystem
    {
        public int BillId { get; set; }
        public string CustomerName { get; set; }
        public double Amount { get; set; }
        public bool IsPaid { get; set; }

        public abstract double CalculateLateFee();

        public BillingSystem() : this(1, "Ravi", 1200, true) { }

        public BillingSystem(int billId, string customerName, double amount, bool isPaid)
        {
            this.BillId = billId;
            this.CustomerName = customerName;
            this.Amount = amount;
            this.IsPaid = isPaid;

        }
        public abstract void ShowBill();

        public override string ToString()
        {
            return $"Bill Id : {BillId}, Customer Name : {CustomerName}, Amount : {Amount}, Is Paid : {IsPaid}";
        }
    }

    public class ElectricityBill : BillingSystem
    {

        public ElectricityBill() : base(2, "Raju", 2000, false) { }

        public ElectricityBill(int billId, string customerName, double amount, bool isPaid)
        {
            this.BillId = billId;
            this.CustomerName = customerName;
            this.Amount = amount;
            this.IsPaid = isPaid;
        }
        public override void ShowBill()
        {
            Console.WriteLine($"Electricity Bill #{BillId} for  {CustomerName}, Amount is : {Amount}");
        }

        public override double CalculateLateFee()
        {
            return IsPaid ? 0 : Amount * 0.05;  //5% penalty
        }

        public override string ToString()
        {
            return $"Bill Id : {BillId}, Customer Name : {CustomerName}, Amount : {Amount}, Is Paid : {IsPaid}";
        }
    }

    public class WaterBill : BillingSystem
    {
        public override void ShowBill()
        {
            Console.WriteLine($"Water Bill for {CustomerName}, Amount is : {Amount}");
        }

        public override double CalculateLateFee()
        {
            return IsPaid ? 0 : 50;   //Flat Penalty
        }
    }

    public class GasBill : BillingSystem
    {
        public GasBill() : base(6, "Sanju", 3000, true) { }


        public GasBill(int billId, string customerName, double amount, bool isPaid)
        {
            this.BillId = billId;
            CustomerName = customerName;
            Amount = amount;
            IsPaid = IsPaid;
        }

        public override double CalculateLateFee()
        {
            return IsPaid ? 0 : Amount * 0.02;   //2% penalty
        }
        public override void ShowBill()
        {
            Console.WriteLine($"Gas Bill #{BillId} for {CustomerName}, Amount is {Amount}");
        }

        public override string ToString()
        {
            return $"Bill Id : {BillId}, Customer Name : {CustomerName}, Amount : {Amount}, Is Paid : {IsPaid}";
        }
    }

    public class BillDetail
    {
        public static void A35()
        {
            BillingSystem b = new ElectricityBill();
            b.ShowBill();

            Console.WriteLine();

            Console.WriteLine("Late Fee : " + b.CalculateLateFee());

            Console.WriteLine();

            BillingSystem b1 = new WaterBill();
            b1.ShowBill();
            Console.WriteLine();
            Console.WriteLine("Late Fee : " + b1.CalculateLateFee());
            Console.WriteLine();

            BillingSystem b2 = new GasBill();
            b2.ShowBill();
            Console.WriteLine();
            Console.WriteLine("Late Fee " + b2.CalculateLateFee());
            Console.WriteLine();

            BillingSystem b3 = new GasBill(10, "Dhiraj", 5500, true);
            b3.ShowBill();
            Console.WriteLine(b3);
            Console.WriteLine("Late Fee : " + b3.CalculateLateFee());
        }
    }
}
