using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;

namespace Sudoku
{
    public class SudokuLogic
    {
        /// <summary>
        /// Check whether the number is valid for the matrix of Sudoku;
        /// Performs the same things as Move_Checker but not in the graphic.
        /// </summary>
        /// <param name="board">game sudoku board in the two-dimensional numerical array (matrix)</param>
        /// <param name="row">index of the row of the cell</param>
        /// <param name="column">index of the column of the cell</param>
        /// <param name="number">Returns true if the number is valid, false if otherwise</param>
        /// <returns></returns>
        public static bool IsSafeForBoard(int[,] board, int row, int column, int number)
        {
            for (int i = 0; i < 9; i++)
            {
                if (board[row, i] == number || board[i, column] == number)
                {
                    return false;
                }
            }

            // check squares 3х3
            int startRow = (row / 3) * 3;
            int startColumn = (column / 3) * 3;

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (board[startRow + i, startColumn + j] == number)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Gather all possible numbers that can fit in cell in the list;
        /// Is needed for "smart" solver.
        /// </summary>
        /// <param name="board">game sudoku board in the two-dimensional numerical array (matrix)</param>
        /// <param name="row">index of the row of the cell</param>
        /// <param name="column"></param>
        /// <returns></returns>
        public static List<int> GetPossibleValues(int[,] board, int row, int column)
        {
            List<int> possibilities = new List<int>();

            for (int number = 1; number <= 9; number++)
            {
                if (IsSafeForBoard(board, row, column, number)) // we check whether we can fit this number thanks to IsSafeForBoard
                {
                    possibilities.Add(number);
                }
            }

            return possibilities;
        }

        /// <summary>
        /// Sudoku solver;
        /// Before each move, it examines the entire board and makes a list of possible digits for each empty cell.
        /// If only one specific digit can be placed in a cell(the list consists of a single element), the solver places it instantly.
        /// If there are no cells with a single solution, the solver chooses the cell with the fewest possible solutions.
        /// We solve Sudoku recursively and use backtracking to step back and rediscover the correct solution.
        /// </summary>
        /// <param name="board">game sudoku board in the two-dimensional numerical array (matrix)</param>
        /// <returns>Returns true if there is a solution to this sudoku grid and false if otherwise</returns>
        public static bool Solve(int[,] board)

            // Previously, if the algorithm reached a dead end(encountered a cell where no digits could be placed),
            // it simply returned false.
            // However, all the single digits it had placed earlier in the while loop remained in the field.
            // Now, before returning false and returning control,
            // the algorithm iterates through the autoFilled list and clears (zeros) all the cells it had just filled.
            // The field returns to its original, clear state.
        {
            // A list to remember the cells we filled in automatically in this step
            List<Point> autoFilled = new List<Point>();

            // 1. If the cell can have the only possible entry
            bool boardChanged = true;

            while (boardChanged)
            {
                boardChanged = false;

                for (int row = 0; row < 9; row++)
                {
                    for (int column = 0; column < 9; column++)
                    {
                        if (board[row, column] == 0) // if the cell is empty
                        {
                            var possibleValues = GetPossibleValues(board, row, column);

                            if (possibleValues.Count == 0) // if no possible solutions
                            {
                                // !We clear everything that was auto-filled before returning it
                                foreach (var cell in autoFilled)
                                {
                                    board[cell.X, cell.Y] = 0;
                                }
                                return false;
                            }

                            if (possibleValues.Count == 1) // if the number of solutions is one - put it
                            {
                                board[row, column] = possibleValues[0];
                                autoFilled.Add(new Point(row, column)); // !Remember the coordinate
                                boardChanged = true;
                            }
                        }
                    }
                }
            }

            // 2. Finding the cell with the minimum number of posibilities
            int bestRow = -1;
            int bestColumn = -1;
            int minOptions = 10;// start with 10 so any cell number can be smaller

            for (int row = 0; row < 9; row++)
            {
                for (int column = 0; column < 9; column++)
                {
                    if (board[row, column] == 0)
                    {
                        int optionsCount = GetPossibleValues(board, row, column).Count;

                        if (optionsCount < minOptions) // save the cell with minimum number of posibilities and row/column of it
                        {
                            minOptions = optionsCount;
                            bestRow = row;
                            bestColumn = column;
                        }
                    }
                }
            }

            // if bestRow stays -1 then there is no empty cells and thus sudoku is solved
            if (bestRow == -1)
                return true;

            // 3. Recursion and Backtracking
            var bestValues = GetPossibleValues(board, bestRow, bestColumn);

            foreach (int value in bestValues)
            {
                board[bestRow, bestColumn] = value; // Try a number

                if (Solve(board)) // we recursivly solve and if everything works return true
                {
                    return true;
                }

                // if it doesn't work we return to empty cell and try again
                board[bestRow, bestColumn] = 0;
            }

            // !If we have tried all the options and nothing works,
            // clear all the auto-steps before going back any further.
            foreach (var cell in autoFilled)
            {
                board[cell.X, cell.Y] = 0;
            }

            return false;
        }
    }
}