// Kata: Hangman
//
// Practices: strings, HashSet, loops, char handling.

using System;
using System.Collections.Generic;
using System.Linq;

string[] words = { "dotnet", "console", "linq", "record", "delegate", "nullable" };
string secret = words[new Random().Next(words.Length)];

var guessed = new HashSet<char>();
int wrong = 0;
const int MaxWrong = 6;

while (true)
{
    string display = string.Concat(secret.Select(c => guessed.Contains(c) ? c : '_'));
    Console.WriteLine($"\nWord: {display}   Wrong: {wrong}/{MaxWrong}");

    if (!display.Contains('_')) { Console.WriteLine("You win!"); break; }
    if (wrong >= MaxWrong)      { Console.WriteLine($"You lose. Word: {secret}"); break; }

    Console.Write("Guess a letter: ");
    string? input = Console.ReadLine()?.Trim().ToLower();
    if (string.IsNullOrEmpty(input) || input.Length != 1 || !char.IsLetter(input[0]))
    {
        Console.WriteLine("One letter please.");
        continue;
    }

    char letter = input[0];
    if (!guessed.Add(letter))
    {
        Console.WriteLine("Already guessed.");
        continue;
    }

    if (!secret.Contains(letter)) wrong++;
}

// EXTENSIONS:
// 1. Load words from a text file (System.IO.File.ReadAllLines).
// 2. Track score across multiple rounds.
// 3. ASCII-art gallows that grows with each wrong guess.
