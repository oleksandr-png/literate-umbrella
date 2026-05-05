// Kata: Guess the Number
//
// Computer picks 1..100; player guesses; program responds higher/lower until correct.
// Practices: input parsing, loops, Random.

using System;

var rng = new Random();
int target = rng.Next(1, 101);   // 1..100 inclusive low, exclusive high
int attempts = 0;

Console.WriteLine("I'm thinking of a number 1..100. Guess!");

while (true)
{
    Console.Write("> ");
    string? line = Console.ReadLine();
    if (!int.TryParse(line, out int guess))
    {
        Console.WriteLine("Please enter a number.");
        continue;
    }

    attempts++;

    if      (guess < target) Console.WriteLine("Higher.");
    else if (guess > target) Console.WriteLine("Lower.");
    else
    {
        Console.WriteLine($"Got it in {attempts} tries!");
        break;
    }
}

// EXTENSIONS:
// 1. Limit to 7 attempts; lose after that.
// 2. Let the player pick the range.
// 3. Reverse it: player picks the number, computer guesses using binary search.
