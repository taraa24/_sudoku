
using System.Globalization;

var sudoku = new SudokuInicijalizacija();

/* foreach(var clan in sudoku.peers["A5"])
    Console.WriteLine(clan);

 */
string grid = "4.....8.5.3..........7......2.....6.....8.4......1.......6.3.7.5..2.....1.4......";
string grid1 = "003020600900305001001806400008102900700000008006708200002609500800203009005010300";
Grid g = new Grid(new Dictionary<string, string>());

/* Dictionary<string, string> pocSudoku = g.ucitavanjePodataka(grid1, sudoku.Squares);

foreach (var vrijed in pocSudoku)
{
    Console.WriteLine($"{vrijed.Key}: {vrijed.Value}");
}
 */

var solver = new Solver(g, sudoku);
Dictionary<string,string> result = solver.ParseGrid(grid1, sudoku.Squares);
if (result != null)
{
    result = solver.hardPuzzleSolver(result);
}


if (result != null)
{
    sudoku.Print(result);
}
else
{
    Console.WriteLine("puzla nevalja");
}


