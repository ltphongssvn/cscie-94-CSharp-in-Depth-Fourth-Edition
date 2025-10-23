# C# In Depth - Chapter 2: C# 2.0 Features

Comprehensive demonstrations of all C# 2.0 features from "C# in Depth, Fourth Edition"

## Features Demonstrated

### 1. Generics
- Type safety and reduced code duplication
- Type parameters and arguments
- Type inference for generic methods
- Type constraints (`where T : ...`)
- Static fields independent per closed type
- `default(T)` and `typeof(T)` operators

### 2. Nullable Value Types (`T?`)
- Expressing absence of information
- `System.Nullable<T>` struct
- Boxing behavior (null reference if HasValue = false)
- Lifted operators
- Null-coalescing `??` operator
- `as` operator support for value types

### 3. Delegates Simplified
- Method group conversions
- Anonymous methods with closures
- Delegate compatibility (covariance/contravariance)

### 4. Iterators
- `yield return` and `yield break` statements
- Lazy execution with pause/resume
- Compiler-generated state machine
- Finally blocks executed on disposal

### 5. Minor Features
- Partial types
- Static classes
- `InternalsVisibleTo` attribute

## Project Structure
```
Chapter02.CSharp2Features/
├── Program.cs                      # Main entry point
├── Features/
│   ├── GenericsDemo.cs            # Generics demonstrations
│   ├── NullableTypesDemo.cs       # Nullable types demonstrations
│   ├── DelegatesDemo.cs           # Delegates demonstrations
│   ├── IteratorsDemo.cs           # Iterators demonstrations
│   └── MinorFeaturesDemo.cs       # Minor features demonstrations
└── Chapter02.CSharp2Features.csproj
```

## Building and Running

### Build
```bash
dotnet build Chapter02.CSharp2Features/Chapter02.CSharp2Features.csproj
```

### Run
```bash
dotnet run --project Chapter02.CSharp2Features/Chapter02.CSharp2Features.csproj
```

## Requirements

- .NET 8.0 SDK or later
- Any OS supporting .NET (Windows, Linux, macOS)

## Learning Outcomes

After running these demonstrations, you will understand:

1. How generics provide type safety and eliminate boxing/unboxing overhead
2. How nullable value types elegantly handle missing data
3. How anonymous methods enable closures and functional programming patterns
4. How iterators use lazy evaluation with compiler-generated state machines
5. How partial types, static classes, and InternalsVisibleTo improve code organization

## Notes

- All demonstrations include detailed inline comments
- Warnings are intentionally suppressed where they demonstrate C# 2.0 behavior
- Each feature includes practical examples showing real-world usage
