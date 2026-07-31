public class Grid
{
    
    public Dictionary<string, string> pocetneVrijednostiSudokua;
   

    public Grid(Dictionary<string, string> pocetneVrijednostiSudokua)
    {
        this.pocetneVrijednostiSudokua = pocetneVrijednostiSudokua;
    }

    public Dictionary<string,string> ucitavanjePodataka(string grid, List<string> pozicije) // grid = '4.....8.5.3..........7......2.....6.....8.4......1.......6.3.7.5..2.....1.4......'
    {
        pocetneVrijednostiSudokua = new Dictionary<string, string>();
        string numbers = "123456789";

        for(int i = 0; i < pozicije.Count(); i++)
        {
            pocetneVrijednostiSudokua[pozicije[i]] = numbers.Contains(grid[i]) ? grid[i].ToString() : "."; //Cols = "123456789"
        }

        return pocetneVrijednostiSudokua;
    }


}