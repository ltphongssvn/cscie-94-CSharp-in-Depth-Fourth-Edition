// Chapter02.CSharp2Features/Features/NullableTypesDemo.cs
using System;

namespace Chapter02.CSharp2Features.Features
{
    /// <summary>
    /// Demonstrates C# 2.0 Nullable Value Types (T?)
    /// </summary>
    public static class NullableTypesDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Nullable Value Types Demo ===\n");
            
            // Expressing absence of information
            AbsenceOfInformationDemo();
            
            // System.Nullable<T> struct
            NullableStructDemo();
            
            // Boxing behavior
            BoxingBehaviorDemo();
            
            // Lifted operators
            LiftedOperatorsDemo();
            
            // Null-coalescing ?? operator
            NullCoalescingDemo();
            
            // as operator support
            AsOperatorDemo();
        }
        
        private static void AbsenceOfInformationDemo()
        {
            Console.WriteLine("1. Expressing Absence of Information:");
            
            // Before C# 2: Use magic values like -1 or int.MinValue
            int age = -1; // -1 means "unknown"
            
            // With C# 2: Nullable types express absence clearly
            int? nullableAge = null; // null means "unknown"
            int? knownAge = 25;
            
            Console.WriteLine($"  Non-nullable age (magic value): {age}");
            Console.WriteLine($"  Nullable age (unknown): {nullableAge?.ToString() ?? "null"}");
            Console.WriteLine($"  Nullable age (known): {knownAge}\n");
        }
        
        private static void NullableStructDemo()
        {
            Console.WriteLine("2. System.Nullable<T> Struct:");
            
            // int? is syntactic sugar for Nullable<int>
            Nullable<int> longForm = new Nullable<int>(42);
            int? shortForm = 42;
            
            Console.WriteLine($"  Nullable<int> longForm: {longForm}");
            Console.WriteLine($"  int? shortForm: {shortForm}");
            
            // HasValue and Value properties
            int? value = 100;
            if (value.HasValue)
            {
                Console.WriteLine($"  HasValue: {value.HasValue}, Value: {value.Value}");
            }
            
            int? nullValue = null;
            Console.WriteLine($"  Null HasValue: {nullValue.HasValue}");
            
            // GetValueOrDefault
            Console.WriteLine($"  GetValueOrDefault(): {nullValue.GetValueOrDefault()}");
            Console.WriteLine($"  GetValueOrDefault(99): {nullValue.GetValueOrDefault(99)}\n");
        }
        
        private static void BoxingBehaviorDemo()
        {
            Console.WriteLine("3. Boxing Behavior:");
            
            // Boxing nullable with value
            int? withValue = 42;
            object boxedWithValue = withValue; // Boxes to int, not Nullable<int>
            Console.WriteLine($"  Boxing int? with value: {boxedWithValue} (Type: {boxedWithValue.GetType().Name})");
            
            // Boxing nullable without value (HasValue = false)
            int? withoutValue = null;
#pragma warning disable CS8600 // Intentional demonstration of boxing null nullable
            object boxedWithoutValue = withoutValue; // Becomes null reference
#pragma warning restore CS8600
            Console.WriteLine($"  Boxing int? without value: {boxedWithoutValue ?? "null"}\n");
        }
        
        private static void LiftedOperatorsDemo()
        {
            Console.WriteLine("4. Lifted Operators:");
            
            int? a = 10;
            int? b = 20;
            int? c = null;
            
            // Arithmetic operators are "lifted" to work with nullable types
            int? sum = a + b;           // 30
            int? sumWithNull = a + c;   // null (null propagates)
            int? product = a * b;       // 200
            
            Console.WriteLine($"  10 + 20 = {sum}");
            Console.WriteLine($"  10 + null = {sumWithNull?.ToString() ?? "null"}");
            Console.WriteLine($"  10 * 20 = {product}");
            
            // Comparison operators
            bool? comparison1 = a < b;   // true
            bool? comparison2 = a < c;   // null
            
            Console.WriteLine($"  10 < 20 = {comparison1}");
            Console.WriteLine($"  10 < null = {comparison2?.ToString() ?? "null"}");
            
            // Equality operators (special behavior)
            bool equals1 = (a == c);     // false (not null!)
            bool equals2 = (c == null);  // true
            
            Console.WriteLine($"  10 == null = {equals1}");
            Console.WriteLine($"  null == null = {equals2}\n");
        }
        
        private static void NullCoalescingDemo()
        {
            Console.WriteLine("5. Null-Coalescing ?? Operator:");
            
            int? nullable = null;
            int? withValue = 42;
            
            // Provide default value if null
            int result1 = nullable ?? 100;
            int result2 = withValue ?? 100;
            
            Console.WriteLine($"  null ?? 100 = {result1}");
            Console.WriteLine($"  42 ?? 100 = {result2}");
            
            // Chain multiple nullable values
            int? first = null;
            int? second = null;
            int? third = 99;
            
            int result3 = first ?? second ?? third ?? 0;
            Console.WriteLine($"  null ?? null ?? 99 ?? 0 = {result3}");
            
            // Works with reference types too
            string? nullString = null;
            string result4 = nullString ?? "default";
            Console.WriteLine($"  null string ?? \"default\" = {result4}\n");
        }
        
        private static void AsOperatorDemo()
        {
            Console.WriteLine("6. 'as' Operator Support:");
            
            // Before C# 2: as operator didn't work with value types
            // With C# 2: as operator returns nullable value type
            
            object intObj = 42;
            object stringObj = "hello";
            
            int? asInt1 = intObj as int?;      // Succeeds, returns 42
            int? asInt2 = stringObj as int?;   // Fails, returns null
            
            Console.WriteLine($"  (object)42 as int? = {asInt1}");
            Console.WriteLine($"  (object)\"hello\" as int? = {asInt2?.ToString() ?? "null"}");
            
            // Practical usage
            if (asInt1.HasValue)
            {
                Console.WriteLine($"  Successfully cast to int: {asInt1.Value}");
            }
            
            if (!asInt2.HasValue)
            {
                Console.WriteLine($"  Cast failed, value is null");
            }
            
            Console.WriteLine();
        }
    }
}
