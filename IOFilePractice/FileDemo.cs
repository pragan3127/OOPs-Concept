using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.IOFilePractice
{
    public class FileDemo
    {
        public static void M1()
        {
            //For File Class
            //File class is static class in System.IO namespace
            //It provides static methods for the creation, copying, deletion, moving, and opening of files,
            //and helps in the creation of FileStream objects.
            //It also contains static methods for the reading and writing of files.
            //Some commonly used methods of File class are:
            // Create, Copy, Delete, Move, Open, ReadAllText, ReadAllLines, WriteAllText, WriteAllLines, AppendAllText, AppendAllLines, Exists etc.


            //File.Create("E:/notepad.txt");
            //File.Delete("E:/notepad.txt");


            //For FileStream
            //It provides a Stream for a file, supporting both synchronous and asynchronous read and write operations.
            // It is used to read from and write to any location in a file.
            // Some commonly used methods of FileStream class are:
            // Read, Write, Seek, SetLength, Flush, Close etc.


            //FileStream ob = File.Create("E:/notepad.txt");
            //ob.Close();
            //// File.Copy("E:/notepad.png", "E:\\Angular\\Angular Project");*/ //Gives the error

            //string[] arr = { "Hello World", "Welcome to C# Programming", "File Handling in C#" };
            //File.WriteAllLines("E:/notepad.txt", arr);
            ////Console.WriteLine();
            //////File.WriteAllLinesAsync("E:/notepad.txt", arr);
            ////File.ReadAllText("E:/notepad.txt");
            ////Console.WriteLine();
            //string[] data = File.ReadAllLines("E:/notepad.txt");
            //foreach (var item in data)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine();
            //File.AppendAllLines("E:/notepad.txt", arr);
            //Console.WriteLine();
            //File.AppendAllText("E:/notepad.txt", "This is appended text.");
            //Console.WriteLine();
            //File.AppendText("E:/notepad.txt");
            //Console.WriteLine();
            //var isExist= File.Exists("E://notepad.txt");
            // Console.WriteLine(isExist);



            //For FileInfo Class
            //it provides instance methods for the same operations as the static methods on the File class.
            //It also provides properties to get information about the file.

            /*FileInfo file = new FileInfo("E:/notepad.txt");
            Console.WriteLine(file.FullName);
            Console.WriteLine( file.Name);
            Console.WriteLine(file.Extension);
            Console.WriteLine(file.DirectoryName);
            Console.WriteLine(file.CreationTime);
            Console.WriteLine(file.LastAccessTime);
            Console.WriteLine(file.LastWriteTime);*/








            //Directory.CreateDirectory("E:/Test");
            //Directory.Delete("E:/Test");


            Directory.CreateDirectory("E:/A");
            Directory.CreateDirectory("E:/A/B");
            Directory.CreateDirectory("E:/A/B/C");

            var res = File.Create("E:/A/B/C/notepad.txt");
            res.Close();

            string[] arr = { "Hello World", "Welcome to C# Programming", "File Handling in C#" };
            File.WriteAllLines("E:/A/B/C/notepad.txt", arr);















            




















        }
    }
}
