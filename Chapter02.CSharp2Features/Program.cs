// Chapter02.CSharp2Features/Program.cs
using System;
using Chapter02.CSharp2Features.Features;

namespace Chapter02.CSharp2Features
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║  C# 2.0 Features Demonstration                         ║");
            Console.WriteLine("║  C# in Depth - Chapter 2                               ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");
            Console.WriteLine();

            try
            {
                // Run all feature demonstrations
                GenericsDemo.Run();
                Console.WriteLine(new string('─', 60));
                Console.WriteLine();

                NullableTypesDemo.Run();
                Console.WriteLine(new string('─', 60));
                Console.WriteLine();

                DelegatesDemo.Run();
                Console.WriteLine(new string('─', 60));
                Console.WriteLine();

                IteratorsDemo.Run();
                Console.WriteLine(new string('─', 60));
                Console.WriteLine();

                MinorFeaturesDemo.Run();
                Console.WriteLine(new string('─', 60));
                Console.WriteLine();

                Console.WriteLine("╔════════════════════════════════════════════════════════╗");
                Console.WriteLine("║  All C# 2.0 demonstrations completed successfully!     ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════╝");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }
    }
}
