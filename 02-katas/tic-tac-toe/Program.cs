// Kata: Tic-Tac-Toe (2 players, hot-seat)
//
// Practices: 2D arrays, game loop, win detection, input validation.

using System;

char[,] board = new char[3, 3];
for (int r = 0; r < 3; r++)
    for (int c = 0; c < 3; c++)
        board[r, c] = ' ';

char player = 'X';
int moves = 0;

while (true)
{
    Print(board);
    Console.Write($"Player {player}, enter row,col (0-2): ");
    string? line = Console.ReadLine();
    var parts = line?.Split(',');
    if (parts is null || parts.Length != 2
        || !int.TryParse(parts[0], out int r) || !int.TryParse(parts[1], out int c)
        || r < 0 || r > 2 || c < 0 || c > 2)
    {
        Console.WriteLine("Bad input. Example: 1,2");
        continue;
    }
    if (board[r, c] != ' ')
    {
        Console.WriteLine("Cell taken.");
        continue;
    }

    board[r, c] = player;
    moves++;

    if (Wins(board, player))
    {
        Print(board);
        Console.WriteLine($"Player {player} wins!");
        break;
    }
    if (moves == 9)
    {
        Print(board);
        Console.WriteLine("Draw.");
        break;
    }

    player = player == 'X' ? 'O' : 'X';
}

static void Print(char[,] b)
{
    Console.WriteLine();
    for (int r = 0; r < 3; r++)
    {
        Console.WriteLine($" {b[r,0]} | {b[r,1]} | {b[r,2]} ");
        if (r < 2) Console.WriteLine("---+---+---");
    }
    Console.WriteLine();
}

static bool Wins(char[,] b, char p)
{
    for (int i = 0; i < 3; i++)
    {
        if (b[i,0] == p && b[i,1] == p && b[i,2] == p) return true;  // row
        if (b[0,i] == p && b[1,i] == p && b[2,i] == p) return true;  // col
    }
    if (b[0,0] == p && b[1,1] == p && b[2,2] == p) return true;
    if (b[0,2] == p && b[1,1] == p && b[2,0] == p) return true;
    return false;
}

// EXTENSIONS:
// 1. Add a simple AI opponent that picks a random empty cell.
// 2. Make a 4x4 variant with a `boardSize` constant.
// 3. Use a `record GameState(char[,] Board, char Turn)` and keep state immutable.
