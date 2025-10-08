using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisposeVsFinalizer
{
    class ResourceHolder : IDisposable
    {
        private bool isDisposed = false;
        private StreamReader reader; // unmanaged resource
        private List<string> resourceFileNames; // managed resource
        // Simulate handle that wrapping unmanged resource e.g database connection, file handler, network socket etc
        // GDI objects (graphic handler like Brush, Pen)
        // They are handler provided by OS and CLR just wrapping it around their class
        // But these handler are managed by CLR gabage collector so we need to make sure
        // these handler are dipsose, closed properly to prevent memory leak
        private IntPtr unmanagedResourceHandle; 
        public ResourceHolder(string filePath)
        { 
            reader = new StreamReader(filePath);
            resourceFileNames = new List<string>();
            unmanagedResourceHandle = new IntPtr(123);
        }

        public void AddResourceFileName(string fileName)
        {
            resourceFileNames.Add(fileName);
        }

        public string ReadLine()
        {
            return reader.ReadLine();
        }

        // manually call  by us to dispose unmanged resources/managed resources
        public virtual void Dispose()
        {
            Dispose(true);
        }

        private void Dispose(bool isDisposing)
        {
            if (!isDisposed)
            {

                if (isDisposing)
                {
                    // Clear managed resources
                    resourceFileNames.Clear();
                    resourceFileNames = null;
                    Console.WriteLine("Managed resources are cleared...");
                }

                // Clear unmanged resources
                reader.Dispose();
                reader = null;
                unmanagedResourceHandle = IntPtr.Zero;
                GC.SuppressFinalize(this);
                this.isDisposed = true;
                Console.WriteLine("Unmanaged resources are cleared...");
            }
        }


        // Finalizer - called by GC
        ~ResourceHolder() 
        {
            Dispose(false);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            using(var rh = new ResourceHolder(@"c:\temp\mycounter.txt"))
            {
                rh.AddResourceFileName("My Resource File 1");
                rh.AddResourceFileName("My Resource File 2");
                rh.AddResourceFileName("My Resource File 3");

                string line = rh.ReadLine();
            } // Dispose get called automatically

            var rh2 = new ResourceHolder(@"c:\temp\mycounter.txt");

            rh2.AddResourceFileName("My Resource File 1");
            rh2.AddResourceFileName("My Resource File 2");
            rh2.AddResourceFileName("My Resource File 3");

            string l = rh2.ReadLine();

            GC.Collect(); // Force GC to run and GC will automatically call Finalizer to clear unmanaged resources
            GC.WaitForPendingFinalizers(); // We have to wait for Finalizer to be called by GC and finished

            Console.WriteLine("Finished!");
        }
    }
}
