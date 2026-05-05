# Learn C# / .NET

A self-paced path through C# fundamentals, finishing with console-game katas.

## Setup

Install the .NET SDK (8.0+): https://dotnet.microsoft.com/download

Verify:

```bash
dotnet --version
```

## How to run a lesson

Each lesson folder is a standalone console project. From the folder:

```bash
dotnet run
```

If a folder has only a `.cs` file (no `.csproj`), create a throwaway project:

```bash
dotnet new console -o /tmp/play && cp Program.cs /tmp/play/ && cd /tmp/play && dotnet run
```

Or use https://dotnetfiddle.net to paste and run any single file.

## Path

1. **01-fundamentals/**
   - `01-syntax.cs` — Hello world, variables, string interpolation
   - `02-types.cs` — value vs reference types, nullable, records
   - `03-control-flow.cs` — if / switch / loops / pattern matching
   - `04-collections.cs` — arrays, List, Dictionary, HashSet
   - `05-linq.cs` — Where / Select / GroupBy / aggregation
2. **02-katas/**
   - `fizzbuzz/` — warm-up
   - `guess-the-number/` — input, loops, parsing
   - `hangman/` — strings, collections, state
   - `tic-tac-toe/` — 2D arrays, game loop, win detection

Read the comments top-to-bottom in each file — they're the lesson. Then do the
**Exercises** at the bottom before moving on.
