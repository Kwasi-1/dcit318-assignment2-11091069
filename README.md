# DCIT 318 Assignment 2 - Object-Oriented Programming in C#

This repository contains three C# console applications demonstrating different aspects of object-oriented programming:

## Applications

### 1. InheritanceApp - Inheritance and Method Overriding

- **Location**: `InheritanceApp/`
- **Demonstrates**: Base class `Animal` with virtual method `MakeSound()`
- **Classes**:
  - `Animal` (base class) - prints "Some generic sound"
  - `Dog` (derived) - overrides to print "Bark"
  - `Cat` (derived) - overrides to print "Meow"

### 2. AbstractClassApp - Abstract Classes and Methods

- **Location**: `AbstractClassApp/`
- **Demonstrates**: Abstract class `Shape` with abstract method `GetArea()`
- **Classes**:
  - `Shape` (abstract base class)
  - `Circle` (derived) - calculates area of a circle
  - `Rectangle` (derived) - calculates area of a rectangle

### 3. InterfaceApp - Interfaces

- **Location**: `InterfaceApp/`
- **Demonstrates**: Interface `IMovable` with method `Move()`
- **Classes**:
  - `Car` (implements IMovable) - prints "Car is moving"
  - `Bicycle` (implements IMovable) - prints "Bicycle is moving"

## How to Run

Each application can be run independently:

```bash
# For Inheritance App
cd InheritanceApp
dotnet run

# For Abstract Class App
cd AbstractClassApp
dotnet run

# For Interface App
cd InterfaceApp
dotnet run
```

## Requirements

- .NET 6.0 or higher
- C# compiler

## Student Information

- **Course**: DCIT 318 - Programming II
- **Assignment**: Assignment 2
- **Student ID**: 11091069
