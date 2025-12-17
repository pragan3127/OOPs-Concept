using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Composition
{
    public class Account
    {
        public int Id { get; set; }
        public Customer Customer { get; set; } = new Customer();
        public decimal Balance { get; set; }

        public Account() : this(13, 400) { }

        public Account(int id, Customer Customer, decimal balance)
        {
            this.Id = id;
            this.Customer = Customer;
            this.Balance = balance;
        }
        public Account(int id, decimal balance)
        {
            this.Id = id;
            this.Balance = balance;
        }

        public Account(int id, Customer customer)
        {
            this.Id = id;
            //this.Customer = new Customer();
        }

        public void SetBalance(decimal balance)
        {
            this.Balance = balance;
        }

        public string GetCustomerName()
        {
            return this.GetCustomerName();
        }

        public decimal Deposit(decimal amount)
        {
            return this.Balance += amount;
        }
        public decimal Withdraw(decimal amount)
        {
            if (amount <= Balance)
            {
                return this.Balance -= amount;
            }
            else
            {
                Console.WriteLine("Amount withdrawn exceeds the current balance!");
                return this.Balance;
            }
        }

        public override string ToString()
        {
            return $"Account: [Id: {Id}, {Customer}, Balance : {Balance}]";
        }
    }

    public class Customer
    {
        public int Id { get; set; }
        public Account Account { get; set; }

        public double Balance { get; set; }
        public Customer() { }

        public Customer(int id, Account account, double balance)
        {
            this.Id = id;
            this.Account = account;
            this.Balance = balance;
        }

        public Customer(int id, Customer customer)
        {
            this.Id = id;
            //this.Account = new Account();
        }
    }

    public class CustomerData
    {
        public static void A1()
        {
            /*            Customer customer = new Customer(1,account, 5000);
                        Console.WriteLine(customer);*/

            Account acc = new Account(12, 5000);
            Console.WriteLine(acc);
            Console.WriteLine();

            Account acc1 = new Account();
            acc1.Deposit(400);
            Console.WriteLine(acc1);
            Console.WriteLine();

            Account acc2 = new Account(14, 2000);
            acc2.Withdraw(1000);
            Console.WriteLine(acc2);
            Console.WriteLine();
        }
    }

}
