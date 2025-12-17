using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism
{
     public class Logger
        {
            public virtual void Log() { }
        }

        public class FileLogger : Logger
        {
            public override void Log()
            {
                Console.WriteLine("Logging to File");
            }
        }

        public class ConsoleLogger : Logger
        {
            public override void Log()
            {
                Console.WriteLine("Logging to Console");
            }
        }

        public class DatabaseLogger : Logger
        {
            public override void Log()
            {
                Console.WriteLine("Logging to Database");
            }
        }

        public class LoggerDemo
        {
            public static void A23()
            {
                Logger l = new Logger();
                l.Log();
                Console.WriteLine();

                Logger l1 = new FileLogger();
                l1.Log();
                Console.WriteLine();

                Logger l2 = new ConsoleLogger();
                l2.Log();
                Console.WriteLine();

                Logger l3 = new DatabaseLogger();
                l3.Log();
                Console.WriteLine();
            }
        }
    }


