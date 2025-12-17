using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Interface_Assignment
{
    interface ILogger
    {
        void Log();
    }
    public class FileLogger : ILogger
    {
        public void Log()
        {
            Console.WriteLine("File is Login..");
        }
    }

    public class DbLogger : ILogger
    {
        public void Log()
        {
            Console.WriteLine("DataBase is Login..");
        }
    }
    public class LoggerDetails
    {
        public static void M6()
        {
            ILogger ob = new FileLogger();
            ob.Log();
            Console.WriteLine();
            ILogger ob1 = new DbLogger();
            ob1.Log();
        }
    }

}
