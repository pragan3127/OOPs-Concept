using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Inheritance_Assignment.Runtime_Polymorphism
{
    public class Message
        {
            public virtual void Send()
            {
                Console.WriteLine("Message is Sending here....");
            }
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
                Console.WriteLine("Sending SMS ...");
            }
        }

        public class PushNotification : Message
        {
            public override void Send()
            {
                Console.WriteLine("Sending Push Notification....");
            }
        }

        public class MessageInfo
        {
            public static void A19()
            {
                Message message = new Message();
                message.Send();
                Console.WriteLine();

                Message m1 = new EmailMessage();
                m1.Send();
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


