// Lesson 02 — Types
//
// C# is statically typed. Two big families: VALUE types and REFERENCE types.

using System;

// --- Built-in value types ---
int i = 42;             // 32-bit integer
long big = 10_000_000L; // 64-bit
double d = 3.14;        // 64-bit float
decimal money = 19.99m; // 128-bit, exact — use for currency
bool flag = true;
char c = 'A';

// --- Reference types ---
string s = "hello";     // reference, but immutable & behaves value-like
int[] arr = { 1, 2, 3 };

// --- Value vs reference semantics ---
int x = 5;
int y = x;              // copy
y = 10;
Console.WriteLine(x);   // 5  — independent

int[] a = { 1, 2, 3 };
int[] b = a;            // same reference!
b[0] = 99;
Console.WriteLine(a[0]); // 99  — they share the array

// --- Nullable ---
int? maybeAge = null;             // value type made nullable with ?
string? maybeName = null;         // reference type — explicit null with ?
Console.WriteLine(maybeAge ?? -1);

// --- Conversions ---
int n = 7;
double dn = n;                    // implicit (safe widening)
int back = (int)3.9;              // explicit cast — truncates to 3
int parsed = int.Parse("123");
bool ok = int.TryParse("abc", out int result);  // safer: returns false

Console.WriteLine($"parsed={parsed}, tryParseOk={ok}, result={result}");

// --- Records (immutable data classes, C# 9+) ---
record Point(int X, int Y);

var p1 = new Point(1, 2);
var p2 = p1 with { Y = 99 };      // non-destructive update
Console.WriteLine(p2);            // Point { X = 1, Y = 99 }
Console.WriteLine(p1 == new Point(1, 2)); // True — value equality

// --- Classes vs structs (preview — covered later) ---
// class  → reference type, on the heap
// struct → value type, on the stack (small, immutable-ish data)
// record → reference type with value semantics by default

// EXERCISES
// 1. Why is `decimal` better than `double` for prices? Try: 0.1 + 0.2 with each.
// 2. Create a record `Person(string Name, int Age)`. Make a copy with Age+1 using `with`.
// 3. Use TryParse to read an int safely; print "not a number" if it fails.
