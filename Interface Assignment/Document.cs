using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDemo.Interface_Assignment
{
    public interface IReadable
    {
        void Read();
    }

    interface IWritable
    {
        void Write();
    }

    public class Document : IReadable, IWritable
    {
        private string text;
        public void Read()
        {
            Console.WriteLine("Document content text");
        }

        public void Write()
        {
            Console.WriteLine("Content written to document");
        }
    }

    class DocumentDetails
    {
        public static void M3()
        {
            IReadable d = new Document();
            d.Read();
            Console.WriteLine();
            IWritable w = new Document();
            w.Write();
        }
    }

}
