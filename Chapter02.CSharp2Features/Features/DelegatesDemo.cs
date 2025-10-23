// Chapter02.CSharp2Features/Features/DelegatesDemo.cs
using System;
using System.Collections.Generic;

namespace Chapter02.CSharp2Features.Features
{
    /// <summary>
    /// Demonstrates C# 2.0 Delegates Simplified features
    /// </summary>
    public static class DelegatesDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Delegates Simplified Demo ===\n");
            
            // Method group conversions
            MethodGroupConversionsDemo();
            
            // Anonymous methods (closures)
            AnonymousMethodsDemo();
            
            // Delegate compatibility (covariance / contravariance)
            DelegateCompatibilityDemo();
        }
        
        private static void MethodGroupConversionsDemo()
        {
            Console.WriteLine("1. Method Group Conversions:");
            
            // Before C# 2: Explicit delegate instantiation required
            Func<int, int, int> addOld = new Func<int, int, int>(Add);
            
            // C# 2: Method group conversion (simpler syntax)
            Func<int, int, int> addNew = Add;
            
            Console.WriteLine($"  Old syntax result: {addOld(5, 3)}");
            Console.WriteLine($"  Method group conversion result: {addNew(5, 3)}");
            
            // Works with instance methods too
            var calculator = new Calculator();
            Func<int, int, int> multiply = calculator.Multiply;
            Console.WriteLine($"  Instance method: {multiply(4, 7)}");
            
            // Multiple methods in event-like scenario
            Action<string> logger = LogToConsole;
            logger += LogWithTimestamp;
            logger("Method group with multiple subscribers");
            
            Console.WriteLine();
        }
        
        private static void AnonymousMethodsDemo()
        {
            Console.WriteLine("2. Anonymous Methods (Closures):");
            
            // Anonymous method syntax
            Func<int, int> square = delegate(int x) { return x * x; };
            Console.WriteLine($"  Anonymous method: square(5) = {square(5)}");
            
            // Anonymous method with no parameters
            Action greet = delegate { Console.WriteLine("  Hello from anonymous method!"); };
            greet();
            
            // Closures: Capturing outer variables
            int multiplier = 10;
            Func<int, int> multiplyByCapture = delegate(int x) { return x * multiplier; };
            Console.WriteLine($"  Closure capturing 'multiplier': {multiplyByCapture(5)}");
            
            // Modify captured variable
            multiplier = 20;
            Console.WriteLine($"  After changing multiplier to 20: {multiplyByCapture(5)}");
            
            // Multiple closures sharing same variable
            List<Func<int>> functions = new List<Func<int>>();
            for (int i = 0; i < 3; i++)
            {
                int captured = i; // Capture loop variable
                functions.Add(delegate { return captured * 10; });
            }
            
            Console.WriteLine("  Multiple closures capturing loop variable:");
            for (int i = 0; i < functions.Count; i++)
            {
                Console.WriteLine($"    Function[{i}]() = {functions[i]()}");
            }
            
            Console.WriteLine();
        }
        
        private static void DelegateCompatibilityDemo()
        {
            Console.WriteLine("3. Delegate Compatibility (Covariance / Contravariance):");
            
            // Covariance: Return type can be more derived
            Func<string> stringFactory = GetString;
            Func<object> objectFactory = stringFactory; // string -> object (covariant)
            Console.WriteLine($"  Covariant return: {objectFactory()}");
            
            // Contravariance: Parameter type can be less derived
            Action<object> objectHandler = HandleObject;
            Action<string> stringHandler = objectHandler; // object <- string (contravariant)
            stringHandler("Hello");
            
            // Practical example with collections
            Func<Animal, Animal> animalFunc = ProcessAnimal;
            
            // Covariance on return type: Can assign to base class return
            Func<Animal, object> objectReturner = animalFunc;
            
            // Contravariance on parameter: Can assign to derived class parameter
            Func<Dog, Animal> dogProcessor = animalFunc;
            
            var dog = new Dog { Name = "Buddy", Breed = "Golden Retriever" };
            Animal result = dogProcessor(dog);
            Console.WriteLine($"  Processed: {result.Name}");
            
            Console.WriteLine();
        }
        
        // Helper methods
        
        private static int Add(int a, int b) => a + b;
        
        private static void LogToConsole(string message)
        {
            Console.WriteLine($"  [LOG] {message}");
        }
        
        private static void LogWithTimestamp(string message)
        {
            Console.WriteLine($"  [LOG @ {DateTime.Now:HH:mm:ss}] {message}");
        }
        
        private static string GetString()
        {
            return "I am a string";
        }
        
        private static void HandleObject(object obj)
        {
            Console.WriteLine($"  Handling object: {obj}");
        }
        
        private static Animal ProcessAnimal(Animal animal)
        {
            Console.WriteLine($"  Processing animal: {animal.Name}");
            return animal;
        }
    }
    
    // Supporting classes
    
    public class Calculator
    {
        public int Multiply(int a, int b) => a * b;
    }
    
    public class Animal
    {
        public string Name { get; set; } = string.Empty;
    }
    
    public class Dog : Animal
    {
        public string Breed { get; set; } = string.Empty;
    }
}
