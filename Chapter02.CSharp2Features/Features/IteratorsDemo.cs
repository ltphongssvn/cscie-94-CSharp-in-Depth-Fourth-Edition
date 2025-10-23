// Chapter02.CSharp2Features/Features/IteratorsDemo.cs
using System;
using System.Collections.Generic;

namespace Chapter02.CSharp2Features.Features
{
    /// <summary>
    /// Demonstrates C# 2.0 Iterators features
    /// </summary>
    public static class IteratorsDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Iterators Demo ===\n");
            
            // yield return / yield break
            YieldReturnAndBreakDemo();
            
            // Lazy execution (pause / resume)
            LazyExecutionDemo();
            
            // Compiler generates state machine
            StateMachineDemo();
            
            // finally blocks executed on disposal
            FinallyBlocksDemo();
        }
        
        private static void YieldReturnAndBreakDemo()
        {
            Console.WriteLine("1. yield return / yield break:");
            
            // Simple iterator using yield return
            Console.WriteLine("  Numbers 1-5:");
            foreach (int num in GetNumbers())
            {
                Console.WriteLine($"    {num}");
            }
            
            // Using yield break to exit early
            Console.WriteLine("\n  Numbers until first even:");
            foreach (int num in GetNumbersUntilEven())
            {
                Console.WriteLine($"    {num}");
            }
            
            Console.WriteLine();
        }
        
        private static void LazyExecutionDemo()
        {
            Console.WriteLine("2. Lazy Execution (Pause / Resume):");
            
            Console.WriteLine("  Creating iterator (no execution yet)...");
            IEnumerable<int> sequence = GetNumbersWithLogging();
            
            Console.WriteLine("  Starting iteration...");
            foreach (int num in sequence)
            {
                Console.WriteLine($"    Received: {num}");
                if (num == 2) break; // Stop early
            }
            Console.WriteLine("  Iteration stopped early\n");
        }
        
        private static void StateMachineDemo()
        {
            Console.WriteLine("3. Compiler Generates State Machine:");
            
            // Iterator method compiled into state machine
            Console.WriteLine("  Fibonacci sequence (first 8 numbers):");
            int count = 0;
            foreach (int fib in Fibonacci())
            {
                Console.Write($"  {fib}");
                if (++count >= 8) break;
            }
            Console.WriteLine("\n");
            
            // State is maintained across yields
            Console.WriteLine("  Demonstrating state preservation:");
            var counter = CountWithState();
            var enumerator = counter.GetEnumerator();
            
            enumerator.MoveNext();
            Console.WriteLine($"    First call: {enumerator.Current}");
            
            enumerator.MoveNext();
            Console.WriteLine($"    Second call: {enumerator.Current}");
            
            enumerator.MoveNext();
            Console.WriteLine($"    Third call: {enumerator.Current}");
            
            enumerator.Dispose();
            Console.WriteLine();
        }
        
        private static void FinallyBlocksDemo()
        {
            Console.WriteLine("4. finally Blocks Executed on Disposal:");
            
            Console.WriteLine("  Normal iteration (complete):");
            foreach (int num in GetNumbersWithFinally(3))
            {
                Console.WriteLine($"    {num}");
            }
            
            Console.WriteLine("\n  Early termination (break):");
            foreach (int num in GetNumbersWithFinally(5))
            {
                Console.WriteLine($"    {num}");
                if (num == 2) break;
            }
            
            Console.WriteLine("\n  Exception handling:");
            try
            {
                foreach (int num in GetNumbersWithException())
                {
                    Console.WriteLine($"    {num}");
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"    Caught: {ex.Message}");
            }
            
            Console.WriteLine();
        }
        
        // Iterator methods
        
        private static IEnumerable<int> GetNumbers()
        {
            yield return 1;
            yield return 2;
            yield return 3;
            yield return 4;
            yield return 5;
        }
        
        private static IEnumerable<int> GetNumbersUntilEven()
        {
            yield return 1;
            yield return 3;
            yield return 5;
            yield return 6; // First even
            yield break;    // Stop here
#pragma warning disable CS0162 // Unreachable code - intentional to demonstrate yield break
            yield return 7; // Never reached
#pragma warning restore CS0162
        }
        
        private static IEnumerable<int> GetNumbersWithLogging()
        {
            Console.WriteLine("    [Iterator] Yielding 1");
            yield return 1;
            
            Console.WriteLine("    [Iterator] Yielding 2");
            yield return 2;
            
            Console.WriteLine("    [Iterator] Yielding 3");
            yield return 3;
        }
        
        private static IEnumerable<int> Fibonacci()
        {
            int a = 0, b = 1;
            
            while (true)
            {
                yield return a;
                int temp = a;
                a = b;
                b = temp + b;
            }
        }
        
        private static IEnumerable<string> CountWithState()
        {
            int state = 0;
            
            yield return $"State = {state}";
            state += 10;
            
            yield return $"State = {state}";
            state += 10;
            
            yield return $"State = {state}";
        }
        
        private static IEnumerable<int> GetNumbersWithFinally(int count)
        {
            Console.WriteLine("    [Iterator] Started");
            
            try
            {
                for (int i = 1; i <= count; i++)
                {
                    yield return i;
                }
            }
            finally
            {
                Console.WriteLine("    [Iterator] Finally block executed (cleanup)");
            }
        }
        
        private static IEnumerable<int> GetNumbersWithException()
        {
            Console.WriteLine("    [Iterator] Started");
            
            try
            {
                yield return 1;
                yield return 2;
                throw new InvalidOperationException("Error in iterator");
            }
            finally
            {
                Console.WriteLine("    [Iterator] Finally block executed after exception");
            }
        }
    }
}
