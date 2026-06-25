using System;
using System.Collections.Generic;

class Program
{
    static char[,] board = new char[3, 3];
    static string playerXName, playerOName;
    static string currentPlayerName;
    static Dictionary<string, int> scores = new Dictionary<string, int>();

    static void Main(string[] args)
    {
        bool playAgain = true;
        while (playAgain)
        {
            PlayTicTacToe();

            Console.WriteLine("Do you want to play again? (yes/no)");
            string playAgainResponse = Console.ReadLine();
            if (playAgainResponse.ToLower() == "yes")
            {
                playAgain = true;
            }
            else
            {
                playAgain = false;
                Console.WriteLine("Thank you for playing Tic Tac Toe!");
            }
        }
        DisplayScores();
    }

  


static void PlayTicTacToe()
    {
        InitializeBoard();

        Console.WriteLine("Enter Player X's name:");
        playerXName = Console.ReadLine();
        Console.WriteLine("Enter Player O's name:");
        playerOName = Console.ReadLine();

        currentPlayerName = playerXName;

        bool gameWon = false;
        int totalMoves = 0;

        do
        {
            DrawBoard();

            Console.WriteLine($"Player {currentPlayerName}'s turn.");
            Console.WriteLine("Enter row (0-2) and column (0-2) separated by space:");
            string[] input = Console.ReadLine().Split();
            int row = int.Parse(input[0]);
            int col = int.Parse(input[1]);

            if (IsValidMove(row, col))
            {
                board[row, col] = currentPlayerName[0];
                totalMoves++;

                if (CheckWin(row, col))
                {
                    gameWon = true;
                    DrawBoard();
                    Console.WriteLine($"Player {currentPlayerName} wins!");

                    if (!scores.ContainsKey(currentPlayerName))
                    {
                        scores[currentPlayerName] = 1;
                    }
                    else
                    {
                        scores[currentPlayerName]++;
                    }
                }
                else if (totalMoves == 9)
                {
                    gameWon = true;
                    DrawBoard();
                    Console.WriteLine("It's a draw!");
                }
                else
                {
                    currentPlayerName = (currentPlayerName == playerXName) ? playerOName : playerXName;
                }
            }
            else
            {
                Console.WriteLine("Invalid move. Try again.");
            }

        } while (!gameWon);
    }

    static void InitializeBoard()
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                board[i, j] = ' ';
            }
        }
        Console.WriteLine("Welcome to Tic-Tac-Toe!");
    }

    static void DrawBoard()
    {
        for (int i = 0; i < 3; i++)
        {
            if (i < 1)
            {
                Console.WriteLine("---------");
            }
            for (int j = 0; j < 3; j++)
            {
                char symbol = board[i, j];
                if (symbol == playerXName[0])
                {
                    Console.Write("X");
                }
                else if (symbol == playerOName[0])
                {
                    Console.Write("O");
                }
                else
                {
                    Console.Write(board[i, j]);
                }
                if (j < 2)
                {
                    Console.Write(" | ");
                }
            }
            Console.WriteLine();

            if (i < 2)
            {
                Console.WriteLine("---------");
            }
          else if(i>1) {
                Console.WriteLine("---------");
            }
          
        }
    }

    static bool IsValidMove(int row, int col)
    {
        return row >= 0 && row < 3 && col >= 0 && col < 3 && board[row, col] == ' ';
    }

    static bool CheckWin(int row, int col)
    {
        return (board[row, 0] == currentPlayerName[0] && board[row, 1] == currentPlayerName[0] && board[row, 2] == currentPlayerName[0]) ||
            (board[0, col] == currentPlayerName[0] && board[1, col] == currentPlayerName[0] && board[2, col] == currentPlayerName[0]) ||
            (row == col && board[0, 0] == currentPlayerName[0] && board[1, 1] == currentPlayerName[0] && board[2, 2] == currentPlayerName[0]) ||
            (row + col == 2 && board[0, 2] == currentPlayerName[0] && board[1, 1] == currentPlayerName[0] && board[2, 0] == currentPlayerName[0]);
    }

    static void DisplayScores()
    {
        Console.WriteLine("Scores:");
        foreach (var kvp in scores)
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        }
    }
}