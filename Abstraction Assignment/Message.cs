using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Abstraction_Assignment
{
    public abstract class Message
    {
        public abstract void Send();
    }

    public class EmailMessage : Message
    {
        public override void Send()
        {
            Console.WriteLine("Sending Email..");
        }
    }

    public class SmsMessage : Message
    {
        public override void Send()
        {
            Console.WriteLine("Sending Sms..");
        }
    }

    public class PushNotification : Message
    {
        public override void Send()
        {
            Console.WriteLine("Sending Push Notification..");
        }
    }

    public class MessageDemo
    {
        public static void A30()
        {
            Message m = new EmailMessage();
            m.Send();
            Console.WriteLine();

            Message m2 = new SmsMessage();
            m2.Send();
            Console.WriteLine();

            Message m3 = new PushNotification();
            m3.Send();
            Console.WriteLine();

        }
    }

}
