
public class Solver
{
    
    private Grid grid;
    private SudokuInicijalizacija sudokuUnits;

    public Solver(Grid grid, SudokuInicijalizacija sudokuUnits)
    {
        this.grid = grid;
        this.sudokuUnits = sudokuUnits;
    }
    

    public Dictionary<string,string> ParseGrid(string grid, List<string> Squares)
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
                bool uspijeh = Assign(sveVrijednostiUKucici, pozicija, postavljeniBroj);
                if(!uspijeh) return null;
            }
        }

        return sveVrijednostiUKucici;
    }

    public bool Assign(Dictionary<string, string> sveVrijednostiUKucici, string pozicija, string postavljeniBroj)
    {
        string ostaleVrijednosti = sveVrijednostiUKucici[pozicija].Replace(postavljeniBroj, "");

        foreach(char ostali in ostaleVrijednosti)
        {
            bool uspijeh = Eliminate(sveVrijednostiUKucici, pozicija, ostali.ToString());
            if(!uspijeh) return false;
        }

        return true;
    }


    public bool Eliminate(Dictionary<string, string> sveVrijednostiUKucici, string pozicija, string ostali)
    {

        if (!sveVrijednostiUKucici[pozicija].Contains(ostali))
        {
            return true;
        }
        sveVrijednostiUKucici[pozicija] = sveVrijednostiUKucici[pozicija].Replace(ostali, "");




        if(sveVrijednostiUKucici[pozicija].Length == 0)
        {
            return false;
        }else if(sveVrijednostiUKucici[pozicija].Length == 1)
        {
            string pridodjeljenaVrijednost = sveVrijednostiUKucici[pozicija];

            foreach(var susjedi in sudokuUnits.peers[pozicija])
            {
                bool uspijeh = Eliminate(sveVrijednostiUKucici, susjedi, pridodjeljenaVrijednost);
                if(!uspijeh) return false;
            }
        }

        

        foreach(var djelovi in sudokuUnits.units[pozicija])
        {
           List<string> tocnaPozicija = new List<string>();
            foreach(var pozicijaNaPloci in djelovi)
            {
                if (sveVrijednostiUKucici[pozicijaNaPloci].Contains(ostali))
                {
                    tocnaPozicija.Add(pozicijaNaPloci);
                }
            }

            if(tocnaPozicija.Count == 0)
            {
                return false;

            }else if(tocnaPozicija.Count == 1)
            {
                bool uspijeh = Assign(sveVrijednostiUKucici, tocnaPozicija[0], ostali);
                if(!uspijeh)return false;
            }
        }

        return true;
    }
    public Dictionary<string, string> hardPuzzleSolver(Dictionary<string, string> sveVrijednostiUKucici)
    {
        if (sveVrijednostiUKucici == null) return null;

        string pozicija = null;
        int minMogucnost = 10;
        bool sveRjesno = true;

        foreach(var square in sudokuUnits.Squares)
        {
            int duljina = sveVrijednostiUKucici[square].Length;
            if(duljina > 1)
            {
                sveRjesno = false;
                if(duljina < minMogucnost) // nadi nerjeseno polje s najmanjim brojjem mogucnosti
                {
                    minMogucnost = duljina;
                    pozicija = square;
                }
            }
        }

        if(sveRjesno) return sveVrijednostiUKucici; 

        foreach(var vrjednost in sveVrijednostiUKucici[pozicija])
        {
            var kopija = new Dictionary<string, string>(sveVrijednostiUKucici);
            bool uspjeh = Assign(kopija, pozicija, vrjednost.ToString());

            if (uspjeh)
            {
                var rez = hardPuzzleSolver(kopija);
                if(rez != null) return rez;
            }
        }

        return null;
    }
}