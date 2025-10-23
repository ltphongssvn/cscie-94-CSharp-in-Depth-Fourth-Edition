// Chapter02.CSharp2Features/Features/GenericsDemo.cs
using System;
using System.Collections.Generic;

namespace Chapter02.CSharp2Features.Features
{
    /// <summary>
    /// Demonstrates C# 2.0 Generics features
    /// </summary>
    public static class GenericsDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Generics Demo ===\n");
            
            // Type safety and less duplication
            TypeSafetyDemo();
            
            // Type parameters and arguments
            TypeParametersDemo();
            
            // Type inference for methods
            TypeInferenceDemo();
            
            // Type constraints
            TypeConstraintsDemo();
            
            // Static fields independent per closed type
            StaticFieldsDemo();
            
            // default(T) and typeof(T)
            DefaultAndTypeofDemo();
        }
        
        private static void TypeSafetyDemo()
        {
            Console.WriteLine("1. Type Safety & Less Duplication:");
            
            // Before C# 2: ArrayList with boxing/unboxing
            // var list = new ArrayList();
            // list.Add(1);
            // int value = (int)list[0]; // Cast required, runtime error possible
            
            // With C# 2: Generic List<T>
            List<int> numbers = new List<int>();
            numbers.Add(42);
            numbers.Add(100);
            int value = numbers[0]; // No cast needed, compile-time type safety
            
            Console.WriteLine($"  Generic List<int>: {string.Join(", ", numbers)}");
            Console.WriteLine($"  Type-safe access: {value}\n");
        }
        
        private static void TypeParametersDemo()
        {
            Console.WriteLine("2. Type Parameters / Arguments:");
            
            // Generic class with type parameter T
            var intPair = new Pair<int, string>(1, "One");
            var stringPair = new Pair<string, double>("Pi", 3.14);
            
            Console.WriteLine($"  Pair<int, string>: ({intPair.First}, {intPair.Second})");
            Console.WriteLine($"  Pair<string, double>: ({stringPair.First}, {stringPair.Second})\n");
        }
        
        private static void TypeInferenceDemo()
        {
            Console.WriteLine("3. Type Inference for Methods:");
            
            // Explicit type arguments
            int max1 = Max<int>(10, 20);
            
            // Type inference - compiler infers <int> from arguments
            int max2 = Max(15, 25);
            string maxStr = Max("apple", "banana");
            
            Console.WriteLine($"  Max(10, 20) = {max1}");
            Console.WriteLine($"  Max(15, 25) = {max2} (inferred)");
            Console.WriteLine($"  Max(\"apple\", \"banana\") = {maxStr} (inferred)\n");
        }
        
        private static void TypeConstraintsDemo()
        {
            Console.WriteLine("4. Type Constraints (where T : ...):");
            
            // where T : IComparable<T>
            var sortedInts = new SortedList<int>();
            sortedInts.Add(5);
            sortedInts.Add(2);
            sortedInts.Add(8);
            Console.WriteLine($"  SortedList<int>: {string.Join(", ", sortedInts.Items)}");
            
            // where T : new()
            var factory = new Factory<Person>();
            Person person = factory.Create();
            Console.WriteLine($"  Factory<Person>.Create(): {person.Name}");
            
            // where T : class
            var refHolder = new ReferenceHolder<string>("Hello");
            Console.WriteLine($"  ReferenceHolder<string>: {refHolder.Value}\n");
        }
        
        private static void StaticFieldsDemo()
        {
            Console.WriteLine("5. Static Fields Independent per Closed Type:");
            
            Counter<int>.Increment();
            Counter<int>.Increment();
            Counter<string>.Increment();
            
            Console.WriteLine($"  Counter<int>.Count = {Counter<int>.Count}");
            Console.WriteLine($"  Counter<string>.Count = {Counter<string>.Count}");
            Console.WriteLine("  (Each closed type has its own static field)\n");
        }
        
        private static void DefaultAndTypeofDemo()
        {
            Console.WriteLine("6. default(T) and typeof(T):");
            
            Console.WriteLine($"  default(int) = {GetDefault<int>()}");
            Console.WriteLine($"  default(string) = {GetDefault<string>() ?? "null"}");
            Console.WriteLine($"  default(bool) = {GetDefault<bool>()}");
            
            Console.WriteLine($"  typeof(int) = {GetTypeName<int>()}");
            Console.WriteLine($"  typeof(List<string>) = {GetTypeName<List<string>>()}");
            Console.WriteLine();
        }
        
        // Helper methods and classes
        
        private static T Max<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) > 0 ? a : b;
        }
        
#pragma warning disable CS8603 // Intentional demonstration of default(T) returning null for reference types
        private static T GetDefault<T>()
        {
            return default(T);
        }
#pragma warning restore CS8603
        
        private static string GetTypeName<T>()
        {
            return typeof(T).Name;
        }
    }
    
    // Supporting generic classes
    
    public class Pair<T1, T2>
    {
        public T1 First { get; set; }
        public T2 Second { get; set; }
        
        public Pair(T1 first, T2 second)
        {
            First = first;
            Second = second;
        }
    }
    
    public class SortedList<T> where T : IComparable<T>
    {
        private List<T> items = new List<T>();
        
        public void Add(T item)
        {
            items.Add(item);
            items.Sort();
        }
        
        public List<T> Items => items;
    }
    
    public class Factory<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }
    
    public class ReferenceHolder<T> where T : class
    {
        public T Value { get; set; }
        
        public ReferenceHolder(T value)
        {
            Value = value;
        }
    }
    
    public static class Counter<T>
    {
        public static int Count { get; private set; }
        
        public static void Increment()
        {
            Count++;
        }
    }
    
    public class Person
    {
        public string Name { get; set; } = "Default Person";
    }
}
