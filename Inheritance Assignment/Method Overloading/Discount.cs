using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Method_Overloading
{

        public class Discount
        {
            public double SellingPrice { get; set; }
            public double CostPrice { get; set; }
            public double Dis { get; set; }

            public Discount() { }
            public Discount(double sellingPrice, double costPrice)
            {
                this.SellingPrice = sellingPrice;
                this.CostPrice = costPrice;
            }

            public double GetDiscount(double discount)
            {
                return SellingPrice * discount / 100;
            }

            public int GetDiscount(int price, int percentage)
            {
                return price * percentage / 100;
            }

            public void GetDiscount(int price, bool isFestivalSeason)
            {

            }

        }
    }


