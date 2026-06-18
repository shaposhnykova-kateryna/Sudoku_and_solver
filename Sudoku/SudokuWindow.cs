using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using System.Security.Policy;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Sudoku
{
    public partial class SudokuWindow : SudokuLogic
    {
        private TextBox[,] cells = new TextBox[9, 9];

        int mistakes_counter = 0;

        private Button solveButton; // button for solver

        private Button resetButton; // button for reset

        private Label mistakes_label; // to show how many mistakes the user has made

        public SudokuWindow() // constructor
        {
            InitializeComponent();
            Create_Sudoku_Grid();
            Initialize_Grid_Numbers();
        }
        /// <summary>
        /// Create 81 cells that are separeted in 3x3 nine squares, button "Solve" and button "Reset".
        /// </summary>       

        private void Create_Sudoku_Grid()
        {

            mistakes_label = new Label();
            mistakes_label.Text = "Mistakes: 0/3";
            mistakes_label.Font = new Font("Arial", 14, FontStyle.Bold);
            mistakes_label.Location = new Point(20, 15);
            mistakes_label.AutoSize = true;
            this.Controls.Add(mistakes_label);
            int cell_size = 45;

            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    TextBox box = new TextBox();
                    box.Size = new Size(cell_size, cell_size);
                    box.Font = new Font("Arial", 18, FontStyle.Bold);
                    box.TextAlign = HorizontalAlignment.Center;
                    box.Multiline = true; // if it was false we would not be able to change it's hight or size
                    box.MaxLength = 1; // no more then 1 symbol

                    int x_cells_offset = (j / 3) * 6; // to separate each of 3 columns 
                    int y_cells_offset = (i / 3) * 6;

                    // it works beacuse because first tree columns/rows will jive us 0, second three - 6 and the last - 12

                    box.Left = 20 + j * cell_size + x_cells_offset;
                    box.Top = 55 + i * cell_size + y_cells_offset;

                    box.KeyPress += Check_Valid_Input;
                    box.TextChanged += Basic_Game_Logic;
                    box.Tag = new Point(i, j);


                    cells[i, j] = box;
                    this.Controls.Add(box);
                }
            }

            solveButton = new Button();
            solveButton.Text = "Solve";
            solveButton.Font = new Font("Arial", 12, FontStyle.Bold);
            solveButton.Location = new Point(90, 475);
            solveButton.Size = new Size(120, 40);
            solveButton.Click += SolveButton_Click;
            this.Controls.Add(solveButton);

            resetButton = new Button();
            resetButton.Text = "Reset";
            resetButton.Font = new Font("Arial", 12, FontStyle.Bold);
            resetButton.Location = new Point(230, 475);
            resetButton.Size = new Size(120, 40);
            resetButton.Click += ResetButton_Click;
            this.Controls.Add(resetButton);

            this.ClientSize = new Size(460, 580);
        }
        /// <summary>
        /// We initialize the entries of Sudoku;
        /// First we create the first line by shuffling numbers from 1 to 9;
        /// Based on this line we solve sudoku by sudoku solver;
        /// After we delete 81 - cluesToLeave from already solved sudoku; 
        /// This deleted entries are free cells that the user should fill in properly to win;
        /// At the end we transfer entries from matrix that we created to graphical interface
        /// </summary>
        private void Initialize_Grid_Numbers() // we guaranties that there is at least one solution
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

            Solve(board);

            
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
        /// Check that the input will be a number or Backspace
        /// </summary>
        /// <param name="character"> Pressed key symbol </param>
        private void Check_Valid_Input(object sender, KeyPressEventArgs character)
        {
            if (!char.IsDigit(character.KeyChar) || character.KeyChar == '0') // it is enough to check only for 0 and chracters != digits
                                                                              // because we can put in the cell only 1 number so user can't put 11 or so on
            {
                if (character.KeyChar != (char)Keys.Back) // if Backspace
                {
                    character.Handled = true; // Windows doesn't send character to TextBox
                }
            }
        }
        /// <summary>
        /// Triggered every time when the user fill in the cell;
        /// Chech the move, add mistakes and stop the game if the user is run out of mistakes.
        /// </summary>
        /// <param name="sender">Cell which was filled in by user</param>
        /// <param name="my_event">Event of changing the text</param>
        private void Basic_Game_Logic(object sender, EventArgs my_event)

        {
            TextBox current_box = (TextBox)sender;

            if (string.IsNullOrEmpty(current_box.Text)) // check in case person pressed Backspace
            {
                current_box.ForeColor = Color.Black; // in case previously there was a mistake and peroson changed value
                return;
            }

            Point position = (Point)current_box.Tag; // coordinates of cell

            int row = position.X;
            int column = position.Y;

            if (!Move_Checker(row, column, current_box.Text))
            {
                current_box.ForeColor = Color.Red;
                mistakes_counter++;
                mistakes_label.Text = $"Mistakes: {mistakes_counter}/3";

                if (mistakes_counter >= 3)
                {
                    MessageBox.Show("Game Over! You've made 3 mistakes", "End of the game");
                    Reset_Game();
                }
            }

            else
                current_box.ForeColor = Color.Black;

        }
        /// <summary>
        /// Reset the game 
        /// </summary>
        private void Reset_Game()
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
        /// Checks the user's ьщму according to the Sudoku rules (no duplicates in the column, row, or 3x3 square).
        /// </summary>
        /// <param name="row">index of the row of the cell</param>
        /// <param name="column">index of the column of the cell</param>
        /// <param name="value">number that user put into the cell</param>
        /// <returns>Returns true if the move is valid and false if otherwise</returns>
        private bool Move_Checker(int row, int column, string value)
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
        /// Handling the solve game button; 
        /// </summary>
        private void SolveButton_Click(object sender, EventArgs e) // if the user clicks the button
        {

            int[,] board = ConvertGridToMatrix();

            if (SudokuLogic.Solve(board))
            {

                UpdateGridFromMatrix(board);
                MessageBox.Show("Sudoku was successfully solved by Solver");
            }
            else
            {
                MessageBox.Show("This field doesn't have a solution, you have done a mistake somewhere");
            }
        }
        /// <summary>
        /// Handling the game restart button; 
        /// Asks the user again via a dialog box and, if accepted, restarts the game.
        /// </summary>

        private void ResetButton_Click(object sender, EventArgs e)
        {
            // double chech if the user want to reset
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to start a new game?", "Restarting...", MessageBoxButtons.YesNo);

            if (dialogResult == DialogResult.Yes)
            {
                Reset_Game();
            }
        }

        /// <summary>
        /// Converts the current grid representation in a graphic design into a two-dimensional numerical array (matrix) for the solver algorithm to work with.
        /// </summary>
        /// <returns>Returns a matrix with entries from the grid;
        /// Empty entries are converted to 0's.
        /// </returns>
        private int[,] ConvertGridToMatrix()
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
        /// Chech whether the number is valid for the matrix of Sudoku;
        /// Performs the same things as Move_Checker but not in the graphic.
        /// </summary>
        /// <param name="board">game sudoku board in the two-dimensional numerical array (matrix)</param>
        /// <param name="row">index of the row of the cell</param>
        /// <param name="column">index of the column of the cell</param>
        /// <param name="number">Returns true if the number is valid, false if otherwise</param>
        /// <returns></returns>
        private bool IsSafeForBoard(int[,] board, int row, int column, int number)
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
        private List<int> GetPossibleValues(int[,] board, int row, int column)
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
        private bool Solve(int[,] board) // actual smart solver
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

        /// <summary>
        /// Transfer the matrix tht is solved back to the graphical interface
        /// </summary>
        /// <param name="matrix">Solved two-dimensional array of numbers</param>
        private void UpdateGridFromMatrix(int[,] matrix)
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
    }
}