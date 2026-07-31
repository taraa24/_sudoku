

public class Solver
{
    
    private Grid grid;
    

    public Solver(Grid grid)
    {
        this.grid = grid;
    }
    

    public Dictionary<string,string> parsirajSudoku(string grid, List<string> Squares)
    {
        Dictionary<string, string> sveVrijednostiUKucici = new Dictionary<string, string>();
        string numbers = "123456789";

        for(int i = 0; i < Squares.Count(); i++)
        {
            sveVrijednostiUKucici[Squares[i]] = numbers;
        }

        Dictionary<string, string> gridValues = this.grid.ucitavanjePodataka(grid, Squares); 
        
        foreach(var vrijednosti in gridValues)
        {
            string pozicija = vrijednosti.Key;
            string postavljeniBroj = vrijednosti.Value;

            
            if(numbers.Contains(postavljeniBroj))
            {
                bool uspijeh = assign(sveVrijednostiUKucici, pozicija, postavljeniBroj);
                if(!uspijeh) return null;
            }
        }

        return sveVrijednostiUKucici;
    }

    public bool assign(Dictionary<string, string> sveVrijednostiUKucici, string pozicija, string postavljeniBroj)
    {
        
        return true;
    }




}