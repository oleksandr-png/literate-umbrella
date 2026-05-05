// Lesson 05 — LINQ (Language Integrated Query)
//
// LINQ adds SQL-like operations (Where, Select, GroupBy...) to any IEnumerable.

using System;
using System.Linq;
using System.Collections.Generic;

record Product(string Name, string Category, decimal Price);

var products = new List<Product>
{
    new("Apple",   "Fruit",   1.20m),
    new("Bread",   "Bakery",  3.50m),
    new("Cheese",  "Dairy",   5.99m),
    new("Donut",   "Bakery",  0.99m),
    new("Egg",     "Dairy",   0.30m),
    new("Fig",     "Fruit",   2.10m),
};

// --- Where (filter) ---
var cheap = products.Where(p => p.Price < 2);
foreach (var p in cheap) Console.WriteLine($"cheap: {p.Name}");

// --- Select (project / map) ---
var names = products.Select(p => p.Name.ToUpper()).ToList();
Console.WriteLine(string.Join(", ", names));

// --- OrderBy / ThenBy ---
var sorted = products
    .OrderBy(p => p.Category)
    .ThenByDescending(p => p.Price);
foreach (var p in sorted) Console.WriteLine($"{p.Category,-7} {p.Name,-7} {p.Price}");

// --- GroupBy ---
var byCat = products.GroupBy(p => p.Category);
foreach (var g in byCat)
{
    Console.WriteLine($"{g.Key}: {g.Count()} items, avg {g.Average(p => p.Price):F2}");
}

// --- Aggregations ---
Console.WriteLine($"total = {products.Sum(p => p.Price)}");
Console.WriteLine($"max   = {products.Max(p => p.Price)}");
Console.WriteLine($"any cheap? {products.Any(p => p.Price < 1)}");
Console.WriteLine($"all priced? {products.All(p => p.Price > 0)}");

// --- First / Single / FirstOrDefault ---
var first = products.First(p => p.Category == "Fruit");
var maybe = products.FirstOrDefault(p => p.Name == "Zebra"); // null
Console.WriteLine($"{first.Name}, missing={maybe is null}");

// --- Chained pipeline ---
var topFruitNames = products
    .Where(p => p.Category == "Fruit")
    .OrderByDescending(p => p.Price)
    .Select(p => p.Name)
    .Take(2)
    .ToList();
Console.WriteLine(string.Join(",", topFruitNames));

// --- Query syntax (alternative) ---
var q = from p in products
        where p.Price < 3
        orderby p.Name
        select p.Name;
Console.WriteLine(string.Join(",", q));

// EXERCISES
// 1. Count items per category as a Dictionary<string,int>.
// 2. Find the most expensive product in each category.
// 3. Given int[] xs, return only even numbers, squared, summed — in one LINQ chain.
