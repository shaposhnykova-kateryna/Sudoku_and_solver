using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Sudoku
{
    public class SudokuLogic : Form
    {
        protected TextBox[,] cells = new TextBox[9, 9];

        protected int mistakes_counter = 0;

        protected Button solveButton; // button for solver

        protected Button resetButton; // button for reset

        protected Label mistakes_label; // to show how many mistakes the user has made

        /// <summary>
        /// We initialize the entries of Sudoku;
        /// First we create the first line by shuffling numbers from 1 to 9;
        /// Based on this line we solve sudoku by sudoku solver;
        /// After we delete 81 - cluesToLeave from already solved sudoku; 
        /// This deleted entries are free cells that the user should fill in properly to win;
        /// At the end we transfer entries from matrix that we created to graphical interface
        /// </summary>
        protected void Initialize_Grid_Numbers() // we guaranties that there is at least one solution
        {
            int[,] board = new int[9, 9];
            Random random = new Random();

            // we create a first random row for each game to be unique
            List<int> firstRow = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            // Shuffle the list of numbers ( I found this basic algo on the Internet)
            for (int i = 0; i < firstRow.Count; i++)
            {
                int temp = firstRow[i];
                int randomIndex = random.Next(i, firstRow.Count);
                firstRow[i] = firstRow[randomIndex];
                firstRow[randomIndex] = temp;
            }

            // Put this shufled list into the first row
            for (int c = 0; c < 9; c++)
            {
                board[0, c] = firstRow[c];
            }

            SudokuLogic.Solve(board);


            int cluesToLeave = 30; // we basicly just delete entries of already solved sudoku be solver to generate a grid
            int cellsToRemove = 81 - cluesToLeave;

            while (cellsToRemove > 0)
            {
                int row = random.Next(0, 9);
                int col = random.Next(0, 9);

                // if there is a number in the cell we delete it

                if (board[row, col] != 0)
                {
                    board[row, col] = 0;
                    cellsToRemove--;
                }
            }

            // Translate matrix to a graphic
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    if (board[i, j] != 0)
                    {
                        cells[i, j].Text = board[i, j].ToString();
                        cells[i, j].ReadOnly = true;
                        cells[i, j].BackColor = Color.LightGray;
                        cells[i, j].ForeColor = Color.Black;
                    }
                    else // if it an entry that we deleted
                    {
                        cells[i, j].Text = "";
                        cells[i, j].ReadOnly = false;
                        cells[i, j].BackColor = Color.White;
                    }
                }
            }
        }
        /// <summary>
        /// Reset the game 
        /// </summary>
        protected void Reset_Game()
        {
            mistakes_counter = 0;
            mistakes_label.Text = "Mistakes: 0/3";

            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    cells[i, j].Text = "";
                    cells[i, j].ReadOnly = false;
                    cells[i, j].BackColor = Color.White;
                    cells[i, j].ForeColor = Color.Black;


                }
            }
            Initialize_Grid_Numbers();
        }
        /// <summary>
        /// Checks the user's number according to the Sudoku rules (no duplicates in the column, row, or 3x3 square).
        /// </summary>
        /// <param name="row">index of the row of the cell</param>
        /// <param name="column">index of the column of the cell</param>
        /// <param name="value">number that user put into the cell</param>
        /// <returns>Returns true if the move is valid and false if otherwise</returns>
        protected bool Move_Checker(int row, int column, string value)
        {

            // 1. Check if such value exists in row where we have put value

            for (int j = 0; j < 9; j++)
            {
                if (j != column && cells[row, j].Text == value)  // thanks to j != column we skip the cell into which we have put the value
                    return false;
            }

            // 2. Check if such value exists in column where we put value

            for (int i = 0; i < 9; i++)
            {
                if (i != row && cells[i, column].Text == value)
                    return false;
            }

            // 3. Сheck squares 3x3

            int left_top_square_row = (row / 3) * 3;
            int left_top_square_column = (column / 3) * 3;

            for (int i = left_top_square_row; i < left_top_square_row + 3; i++)
            {
                for (int j = left_top_square_column; j < left_top_square_column + 3; j++)
                {
                    if ((i != row || j != column) && cells[i, j].Text == value)
                        return false;
                }
            }

            return true;
        }
        /// <summary>
        /// Converts the current grid representation in a graphic design into a two-dimensional numerical array (matrix) for the solver algorithm to work with.
        /// </summary>
        /// <returns>Returns a matrix with entries from the grid;
        /// Empty entries are converted to 0's.
        /// </returns>
        protected int[,] ConvertGridToMatrix()
        {
            int[,] matrix = new int[9, 9];

            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    if (string.IsNullOrEmpty(cells[i, j].Text))
                    {
                        matrix[i, j] = 0; // if the entry is empty, the number in matrix is 0
                    }
                    else
                    {
                        matrix[i, j] = int.Parse(cells[i, j].Text);
                    }
                }
            }
            return matrix;
        }

        /// <summary>
        /// Transfer the matrix tht is solved back to the graphical interface
        /// </summary>
        /// <param name="matrix">Solved two-dimensional array of numbers</param>
        protected void UpdateGridFromMatrix(int[,] matrix)
        {
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    // If cell is emty we write there a number that we got from solver
                    if (string.IsNullOrEmpty(cells[i, j].Text))
                    {
                        cells[i, j].Text = matrix[i, j].ToString();
                        cells[i, j].ForeColor = Color.Blue;
                    }
                }
            }
        }

        /// <summary>
        /// Chech whether the number is valid for the matrix of Sudoku;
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
        /// Like a true detective, before each move, it examines the entire board and makes a list of possible digits for each empty cell.
        /// If only one specific digit can be placed in a cell(the list consists of a single element), the solver places it instantly.
        /// If there are no cells with a single solution, the solver chooses the cell with the fewest possible solutions.
        /// We solve Sudoku recursively and use backtracking to step back and rediscover the correct solution.
        /// </summary>
        /// <param name="board">game sudoku board in the two-dimensional numerical array (matrix)</param>
        /// <returns>Returns true if there is a solution to this sudoku grid and false if otherwise</returns>
        public static bool Solve(int[,] board) // actual smart solver
        {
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

                            if (possibleValues.Count == 0) // if no possible solutions - just return
                                return false;


                            if (possibleValues.Count == 1) // if the number of solutions is one - put it
                            {
                                board[row, column] = possibleValues[0];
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

            return false;
        }
    }
}
