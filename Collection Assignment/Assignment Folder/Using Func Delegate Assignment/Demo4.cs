using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//Func
//5. Use a Func<int, int, int> to implement multiplication.


namespace ProjectDemo.Collection_Assignment.Assignment_Folder.Using_Func_Delegate_Assignment
{
    
  public  class Demo4
    {

        public static int Multiply(int x, int y) => x * y;
        public static void A5()
        {
            Func<int, int, int> multiply = (x, y) => x * y;
            Console.WriteLine("Multiplication is : "+Multiply(10,20));
        }
    }
}
