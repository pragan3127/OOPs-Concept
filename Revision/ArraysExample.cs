using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace ProjectDemo.Revision
{
    public class ArraysExample
    {

        public static void A1()
        {
            /*int[] arr = new int[5];
            Console.WriteLine("Enter Arrays Elements : ");
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.Write("Array Elements are : [");

            foreach(int i in arr)
            {
                Console.Write(i+ " ");
            }
            Console.WriteLine("]");*/


            //Find Missing Number
            /*var num = new int[] { 2, 4, 5, 6 };
            int l = num.Length - 1;
            var totalAdd = ((num[0] + num[l]) * num[l]) / 2;
            Console.WriteLine(totalAdd);

            var actualAdd = 0;
            for(int i = 0; i <= l; i++)
            {
                actualAdd += num[i];
            }
            Console.WriteLine(actualAdd);
            var missingNum = totalAdd - actualAdd;
            if(missingNum > num[l])
            {
                missingNum = missingNum / 2;
            }

            Console.WriteLine(totalAdd == actualAdd? "No Missing Num":$"Missing Number Present ==> {missingNum}");
            
             
             //LINQ METHOD
            int [] arr=Enumerable.Ramge(1,6);
             
             
             */


            //Find Second Max
            int[] a = {1, 2, 3, 4, 5, 6, 7, 8, 9};
            int max = a[0];
            int min = a[1];
            for(int i = 0; i < a.Length; i++)
            {
                if(a[i] > max)
                {
                    min = max;
                    max = a[i];
                }
                else if(a[i] > min && a[i] != max)
                {
                    min = a[i];
                }
            }
            Console.WriteLine($"Max : {max} , Second Max : {min}");
           
        }
    } 
}
