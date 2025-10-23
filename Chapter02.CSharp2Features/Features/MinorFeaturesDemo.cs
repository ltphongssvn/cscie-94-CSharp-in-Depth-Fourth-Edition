// Chapter02.CSharp2Features/Features/MinorFeaturesDemo.cs
using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Chapter02.Tests")]

namespace Chapter02.CSharp2Features.Features
{
    /// <summary>
    /// Demonstrates C# 2.0 Minor Features
    /// </summary>
    public static class MinorFeaturesDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Minor Features Demo ===\n");
            
            // Partial types
            PartialTypesDemo();
            
            // Static classes
            StaticClassesDemo();
            
            // InternalsVisibleTo
            InternalsVisibleToDemo();
        }
        
        private static void PartialTypesDemo()
        {
            Console.WriteLine("1. Partial Types:");
            Console.WriteLine("  Allows splitting a type definition across multiple files");
            
            // Using partial class defined across two parts
            var person = new PartialPerson("John", "Doe", 30);
            person.DisplayBasicInfo();
            person.DisplayFullInfo();
            
            Console.WriteLine($"  Age in 5 years: {person.CalculateAgeInYears(5)}");
            Console.WriteLine();
        }
        
        private static void StaticClassesDemo()
        {
            Console.WriteLine("2. Static Classes:");
            Console.WriteLine("  Cannot be instantiated, can only contain static members");
            
            // Using static class for utility methods
            double radius = 5.0;
            double area = MathUtilities.CalculateCircleArea(radius);
            double circumference = MathUtilities.CalculateCircleCircumference(radius);
            
            Console.WriteLine($"  Circle with radius {radius}:");
            Console.WriteLine($"    Area: {area:F2}");
            Console.WriteLine($"    Circumference: {circumference:F2}");
            
            // Static class for constants
            Console.WriteLine($"\n  Application constants:");
            Console.WriteLine($"    Name: {AppConstants.ApplicationName}");
            Console.WriteLine($"    Version: {AppConstants.Version}");
            Console.WriteLine($"    Max Users: {AppConstants.MaxUsers}");
            
            Console.WriteLine();
        }
        
        private static void InternalsVisibleToDemo()
        {
            Console.WriteLine("3. InternalsVisibleTo:");
            Console.WriteLine("  Allows internal members to be visible to specified assemblies");
            Console.WriteLine("  [assembly: InternalsVisibleTo(\"Chapter02.Tests\")]");
            
            // Internal class visible to test assembly
            var helper = new InternalHelper();
            Console.WriteLine($"  Internal helper message: {helper.GetMessage()}");
            
            Console.WriteLine("  (Useful for unit testing internal classes)\n");
        }
    }
    
    // Partial class - Part 1 (typically in PartialPerson.cs)
    public partial class PartialPerson
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        
        public PartialPerson(string firstName, string lastName, int age)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
        }
        
        public void DisplayBasicInfo()
        {
            Console.WriteLine($"  Basic Info: {FirstName} {LastName}");
        }
    }
    
    // Partial class - Part 2 (typically in PartialPerson.Extended.cs)
    public partial class PartialPerson
    {
        public int Age { get; set; }
        
        public void DisplayFullInfo()
        {
            Console.WriteLine($"  Full Info: {FirstName} {LastName}, Age: {Age}");
        }
        
        public int CalculateAgeInYears(int years)
        {
            return Age + years;
        }
    }
    
    // Static class for utilities
    public static class MathUtilities
    {
        public static double Pi => 3.14159265359;
        
        public static double CalculateCircleArea(double radius)
        {
            return Pi * radius * radius;
        }
        
        public static double CalculateCircleCircumference(double radius)
        {
            return 2 * Pi * radius;
        }
        
        public static double Square(double value)
        {
            return value * value;
        }
    }
    
    // Static class for constants
    public static class AppConstants
    {
        public const string ApplicationName = "C# In Depth Demo";
        public const string Version = "2.0";
        public const int MaxUsers = 1000;
        public const bool EnableLogging = true;
    }
    
    // Internal class (visible to test assembly via InternalsVisibleTo)
    internal class InternalHelper
    {
        public string GetMessage()
        {
            return "This is an internal class accessible to test assembly";
        }
        
        internal int Calculate(int a, int b)
        {
            return a + b;
        }
    }
}
