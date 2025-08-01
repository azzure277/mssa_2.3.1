using System;
using System.IO;

namespace mssa_2._3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = "details.txt"; 

            // Details 
            string name = "Donny Boy";
            int age = 36;
            string address = "463 Fisher St, Bakersfield";

            // Write details to file
            using (StreamWriter writer = new StreamWriter(filePath)) 
            {
                writer.WriteLine($"Name: {name}");
                writer.WriteLine($"Age: {age}");
                writer.WriteLine($"Address: {address}");
            }

            // Read details from file and print to console
            Console.WriteLine("Reading details from file:");
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
        }
    }
}
