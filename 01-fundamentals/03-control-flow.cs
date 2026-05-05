// Lesson 03 — Control flow & pattern matching

using System;

int score = 87;

// --- if / else if / else ---
if (score >= 90)      Console.WriteLine("A");
else if (score >= 80) Console.WriteLine("B");
else if (score >= 70) Console.WriteLine("C");
else                  Console.WriteLine("F");

// --- Ternary ---
string label = score >= 60 ? "pass" : "fail";
Console.WriteLine(label);

// --- switch (classic) ---
string day = "Tue";
switch (day)
{
    case "Mon":
    case "Tue":
        Console.WriteLine("early week");
        break;
    case "Fri":
        Console.WriteLine("almost weekend");
        break;
    default:
        Console.WriteLine("other");
        break;
}

// --- switch expression (C# 8+) — concise & exhaustive ---
string grade = score switch
{
    >= 90 => "A",
    >= 80 => "B",
    >= 70 => "C",
    _     => "F",          // _ = default
};
Console.WriteLine(grade);

// --- Pattern matching ---
object obj = 42;
if (obj is int n && n > 10)
    Console.WriteLine($"big int: {n}");

// --- Loops ---
for (int i = 0; i < 3; i++) Console.Write($"{i} ");
Console.WriteLine();

int j = 0;
while (j < 3) { Console.Write($"{j} "); j++; }
Console.WriteLine();

foreach (var word in new[] { "alpha", "beta", "gamma" })
    Console.WriteLine(word);

// break / continue
for (int i = 0; i < 10; i++)
{
    if (i == 3) continue;   // skip 3
    if (i == 7) break;      // stop at 7
    Console.Write($"{i} ");
}
Console.WriteLine();

// EXERCISES
// 1. FizzBuzz 1..30 with `switch` expression on (i % 3, i % 5).
// 2. Read numbers until the user enters 0; print their sum.
// 3. Pattern-match: given object x, print "int N", "string S of length L", or "other".
