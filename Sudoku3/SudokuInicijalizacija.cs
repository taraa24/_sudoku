

public class SudokuInicijalizacija
{
    public string Rows = "ABCDEFGHI";
    public string Cols = "123456789";

    public List<string> Squares;
    public List<List<string>> Unitlist;

    public Dictionary<string, List<List<string>>> units;
    public Dictionary<string,HashSet<string>> peers;

    public SudokuInicijalizacija(List<string> Squares, List<List<string>> Unitlist, Dictionary<string, List<List<string>>> units, Dictionary<string,HashSet<string>> peers)
    {
        this.Squares = Squares;
        this.Unitlist = Unitlist;
        this.units = units;
        this.peers = peers;
    }

    public SudokuInicijalizacija()
    {
        
        Squares = Cross(Rows, Cols);
        Unitlist = new List<List<string>>();

        foreach(char c in Cols)
            Unitlist.Add(Cross(Rows,c.ToString()));


        foreach(char r in Rows)
            Unitlist.Add(Cross(r.ToString(), Cols));

        string[] BoxRow = {"ABC", "DEF", "GHI"};
        string[] BoxCols = {"123", "456", "789"};

        foreach(var br in BoxRow)
            foreach(var bc in BoxCols)
                Unitlist.Add(Cross(br, bc));


        //npr. A1 gdje se nalazi tj u kojin units: prvi red[a1a2a3a4], prvi stupac [A1B1C1..], i u prvoj kockici gornja lijevo
        units = new Dictionary<string, List<List<string>>>();
        foreach(var s in Squares)
        {   
            var poklapanja = new List<List<string>>();
            foreach(var u in Unitlist)
                if(u.Contains(s)) poklapanja.Add(u);

            units.Add(s, poklapanja);
        }

        //npr.F2 isto kao i gore samo je iz svih unitsa uklonjena f2
        peers = new Dictionary<string, HashSet<string>>();
        foreach(var s in Squares)
        {
            var poklapanja = new HashSet<string>();
            foreach(var u in Unitlist)
                if (u.Contains(s))
                {
                    foreach(var clan in u)
                        if(clan != s) poklapanja.Add(clan);
                }

            peers.Add(s, poklapanja);
        }
            

    }   

    


    public List<string> Cross(string A, string B)
    {
        var result = new List<string>();
        foreach(char a in A)
        {
            foreach(char b in B)
            {
                result.Add($"{a}{b}");
            }
        }

    
        return result;
    }

    public void Print(Dictionary<string, string> result)
    {
        int counter = 0;
        foreach(var kockica in result)
        {
            if(counter%9 == 0)
            {
                Console.WriteLine();

                if(counter % 27 == 0)
                {
                    Console.WriteLine();
                }
            } 
            Console.Write(kockica.Value + " ");
            if(counter%9 == 2 || counter %9 == 5)
            {
                Console.Write("  ");
            }
            counter++;
        }
    }

}