// Lesson 01 — Syntax basics
//
// Run with: dotnet run  (after `dotnet new console` with this as Program.cs)
//
// C# 10+ supports "top-level statements" — no Main() needed for small programs.

using System;

// --- Output ---
Console.WriteLine("Hello, C#!");           // writes line + newline
Console.Write("No newline. ");             // no newline
Console.WriteLine("Same line.");

// --- Variables ---
int age = 30;                               // explicit type
var name = "Ada";                           // inferred type (still static — string)
const double Pi = 3.14159;                  // compile-time constant
double radius = 2.0;

// --- String interpolation ---
Console.WriteLine($"{name} is {age} years old.");
Console.WriteLine($"Area = {Pi * radius * radius:F2}");   // F2 = 2 decimal places

// --- Reading input ---
// Console.Write("Your name? ");
// string? input = Console.ReadLine();   // ReadLine can return null
// Console.WriteLine($"Hi {input ?? "stranger"}");   // ?? = null-coalescing

// --- Verbatim & multi-line strings ---
string path = @"C:\Users\Ada";              // @ disables escape sequences
string poem = """
    Roses are red,
    Violets are blue.
    """;                                    // raw string literal (C# 11)
Console.WriteLine(poem);

// EXERCISES
// 1. Print your name and birth year on one line using interpolation.
// 2. Read two numbers from the console and print their sum.
//    Hint: int.Parse(Console.ReadLine()!)
// 3. Print a 3-line address using a raw string literal.
