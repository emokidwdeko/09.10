using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3.Task6_LogicalPuzzles
{
    internal class SudokuSolver
    {
        public static bool Solve(int[,] board)
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (board[row, col] == 0)
                    {
                        for (int num = 1; num <= 9; num++)
                        {
                            if (IsValid(board, row, col, num))
                            {
                                board[row, col] = num;

                                if (Solve(board))
                                    return true;

                                board[row, col] = 0;
                            }
                        }
                        return false;
                    }
                }
            }
            return true;
        }

        private static bool IsValid(int[,] board, int row, int col, int num)
        {
            // Проверка строки
            for (int i = 0; i < 9; i++)
                if (board[row, i] == num)
                    return false;

            // Проверка столбца
            for (int i = 0; i < 9; i++)
                if (board[i, col] == num)
                    return false;

            // Проверка квадрата 3x3
            int startRow = row - row % 3;
            int startCol = col - col % 3;

            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    if (board[startRow + i, startCol + j] == num)
                        return false;

            return true;
        }

    }
}
