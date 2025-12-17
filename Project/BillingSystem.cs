using System;

// Interface (Abstraction)
interface ICustomer
{
  public void GetCustomerDetails();
  public void DisplayBill();
}
// Base class
class Customer : ICustomer
{
    public string customerName;
    public int units;
    public double totalBill;
    public int daysLate;
    public double penalty;

    public virtual void GetCustomerDetails()
    {
        Console.Write("Enter Customer Name: ");
        customerName = Console.ReadLine();

        Console.Write("Enter Units Consumed: ");
        units = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Days Late in Payment (0 if on time): ");
        daysLate = Convert.ToInt32(Console.ReadLine());
    }

    public virtual void CalculateBill()
    {
        totalBill = 0; // default
    }

    // Method for calculating penalty
    public void CalculatePenalty()
    {
        if (daysLate > 0 && daysLate <= 10)
            penalty = 50; // Rs.50 if up to 10 days late
        else if (daysLate > 10 && daysLate <= 20)
            penalty = 100; // Rs.100 if up to 20 days
        else if (daysLate > 20)
            penalty = 200; // Rs.200 if more than 20 days
        else
            penalty = 0; // No penalty
    }

    public virtual void DisplayBill()
    {
        Console.WriteLine("\n----- Electricity Bill -----");
        Console.WriteLine($"Customer Name: {customerName}");
        Console.WriteLine($"Units Consumed: {units}");
        Console.WriteLine($"Days Late: {daysLate}");
        Console.WriteLine($"Penalty: Rs. {penalty}");
        Console.WriteLine($"Total Bill (including penalty): Rs. {totalBill + penalty}");
    }
}

// Derived class 1
class DomesticCustomer : Customer
{
    public override void CalculateBill()
    {
        if (units <= 100)
            totalBill = units * 2.5;
        else if (units <= 200)
            totalBill = (100 * 2.5) + ((units - 100) * 3.5);
        else
            totalBill = (100 * 2.5) + (100 * 3.5) + ((units - 200) * 5);
    }

    public override void DisplayBill()
    {
        Console.WriteLine("\n--- Domestic Customer Bill ---");
        base.DisplayBill();
    }
}

// Derived class 2
class CommercialCustomer : Customer
{
    public override void CalculateBill()
    {
        if (units <= 100)
            totalBill = units * 4.5;
        else if (units <= 200)
            totalBill = (100 * 4.5) + ((units - 100) * 6);
        else
            totalBill = (100 * 4.5) + (100 * 6) + ((units - 200) * 7.5);
    }

    public override void DisplayBill()
    {
        Console.WriteLine("\n--- Commercial Customer Bill ---");
        base.DisplayBill();
    }
}

// Main class
class Program1
{
    public static void N1()
    {
        Console.WriteLine("Select Customer Type:");
        Console.WriteLine("1. Domestic");
        Console.WriteLine("2. Commercial");
        Console.Write("Enter your choice: ");
        int choice = Convert.ToInt32(Console.ReadLine());
       if(choice > 3)
        {
            Console.WriteLine("Please Select Correct Customer Type ");
        }

        Customer customer ;

        if (choice == 1)
            customer = new DomesticCustomer();
        else
            customer = new CommercialCustomer();
        
            

        customer.GetCustomerDetails();
        customer.CalculateBill();
        customer.CalculatePenalty();
        customer.DisplayBill();

        Console.WriteLine("\nThank you for using the Electricity Bill System!");
    }
}