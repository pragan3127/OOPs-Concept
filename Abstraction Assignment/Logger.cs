using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Abstraction_Assignment
{
    public abstract class Logger
    {
        public abstract void Log();
    }
    public class FileLogger : Logger
    {
        public override void Log()
        {
            Console.WriteLine("Logging to File..");
        }
    }

    public class ConsoleLogger : Logger
    {
        public override void Log()
        {
            Console.WriteLine("Logging to Console..");
        }
    }
    public class DatabaseLogger : Logger
    {
        public override void Log()
        {
            Console.WriteLine("Logging to Database..");
        }
    }

    public class LoggerDetail
    {
        public static void A34()
        {
            Logger l = new FileLogger();
            l.Log();
            Console.WriteLine();

            Logger l1 = new ConsoleLogger();
            l1.Log();
            Console.WriteLine();

            Logger l2 = new DatabaseLogger();
            l2.Log();

        }
    }

}
