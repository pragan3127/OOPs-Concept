using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.IOFilePractice
{

    //1. Create a text file and write a user-entered string into it.

    public class FileAssignment
    {
        public static void M3()
        {

            Directory.CreateDirectory("E:/FileDemoAssignment");
            File.Create("E:/FileDemo.txt").Close();
        }
    }
}
