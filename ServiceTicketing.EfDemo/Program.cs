using ServiceTicketing.EfDemo.Data;

namespace ServiceTicketing.EfDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Starting EF Core Demo...");

            using var db = new ServiceTicketingContext();

            // This does NOT create schema by itself.
            // It simply validates that the context can connect/configure.
            Console.WriteLine("DbContext created successfully.");

            Console.WriteLine("Done.");
        }
    }
}
