// Lesson 04 — Collections

using System;
using System.Collections.Generic;

// --- Array — fixed size, fastest ---
int[] nums = { 5, 2, 8, 1 };
nums[0] = 50;
Console.WriteLine($"len={nums.Length}, first={nums[0]}");
Array.Sort(nums);
Console.WriteLine(string.Join(",", nums));

// --- List<T> — dynamic array, the everyday workhorse ---
var todo = new List<string> { "buy milk", "write code" };
todo.Add("sleep");
todo.Insert(0, "wake up");
todo.Remove("buy milk");
Console.WriteLine($"count={todo.Count}");
foreach (var item in todo) Console.WriteLine($" - {item}");

// --- Dictionary<TKey,TValue> — hash map ---
var ages = new Dictionary<string, int>
{
    ["Ada"]  = 36,
    ["Alan"] = 41,
};
ages["Grace"] = 85;
if (ages.TryGetValue("Ada", out int a))
    Console.WriteLine($"Ada is {a}");
Console.WriteLine(ages.ContainsKey("Linus")); // False

// --- HashSet<T> — unique elements, fast Contains ---
var seen = new HashSet<int> { 1, 2, 3 };
seen.Add(2);                  // ignored — already there
Console.WriteLine(seen.Count); // 3

// --- Tuples — quick grouped return ---
(string name, int age) person = ("Ada", 36);
Console.WriteLine($"{person.name} {person.age}");

static (int min, int max) Range(int[] xs)
{
    int mn = xs[0], mx = xs[0];
    foreach (var x in xs) { if (x < mn) mn = x; if (x > mx) mx = x; }
    return (mn, mx);
}
var r = Range(new[] { 4, 9, -1, 7 });
Console.WriteLine($"min={r.min}, max={r.max}");

// EXERCISES
// 1. Word count: read a sentence, build Dictionary<string,int> of word -> count.
// 2. From {1,2,2,3,3,3,4}, produce the unique items and their counts.
// 3. Implement a queue of tasks using List<T>; add at end, remove from front.
