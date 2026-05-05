// Kata: FizzBuzz
//
// Print 1..100. For multiples of 3 print "Fizz", multiples of 5 "Buzz",
// multiples of both "FizzBuzz".
//
// Try it yourself first, then compare to the solution below.

using System;

for (int i = 1; i <= 100; i++)
{
    string output = (i % 3, i % 5) switch
    {
        (0, 0) => "FizzBuzz",
        (0, _) => "Fizz",
        (_, 0) => "Buzz",
        _      => i.ToString(),
    };
    Console.WriteLine(output);
}

// VARIATIONS to try:
// 1. Add "Bazz" for multiples of 7.
// 2. Make it data-driven: List<(int divisor, string word)> and build the string.
// 3. Wrap in `static IEnumerable<string> FizzBuzz(int n)` and unit-test it.
