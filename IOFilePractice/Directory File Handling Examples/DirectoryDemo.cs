using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.IOFilePractice.Directory_File_Handling_Examples
{
    public class DirectoryDemo
    {
     public static void M2()
        {
            //    Directory.CreateDirectory("E:/Pragati");
            //Directory.Delete("E:/Pragati");


            /*bool res = Directory.Exists("E:/Pragati");

            if (res)
            {
                Console.WriteLine("Folder is allready Exist..");
            }
            else
            {
                Directory.CreateDirectory("E:/Pragati");
                Console.WriteLine("Folder is Created Successfully..");
            }*/


            //Directory.Move( "E:/TechRel", "E:/Pragati");
            //Here all the folders are shown which are present in E drive

            string[] dirs = Directory.GetDirectories("E:/");
            foreach (var item in dirs)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("+++++++++++++++++");

            //Here all the files are shown which are present in E drive
            string[] files = Directory.GetFiles("E:/");
            foreach (var item in files)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("+++++++++++++++++");

            //Here all the drives are shown which are present in the system
            string[] drives = Directory.GetLogicalDrives();
            foreach (var item in drives)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("+++++++++++++++++");

           //Get the current directory
            var currentDir = Directory.GetCurrentDirectory();
            Console.WriteLine("This is the Current Directory : "+currentDir);

            Console.WriteLine("+++++++++++++++++++++++++");

            //Set the current directory
            Directory.SetCurrentDirectory("E:/Pragati");
            var newCurrentDir = Directory.GetCurrentDirectory();
            Console.WriteLine("This is the New Current Directory : " + newCurrentDir);

            Console.WriteLine("+++++++++++++++++++++++++++++++");

            //What is Get Parent Directory
            //It returns the parent directory of the specified path
            //If the specified path is a root directory, null is returned
            
            var info = Directory.GetParent("E:/Pragati/FileDemo.cs");
            Console.WriteLine(info);

            Console.WriteLine("++++++++++++++++++++++++");


        }
    }
}
