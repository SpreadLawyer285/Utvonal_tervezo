namespace Utvonal_tervezo;

public class Varos
{ 
    public string nev;
    public int nepesseg;
    public bool tolto;
    public int x;
    public int y;

    public Varos(string line)
    {
        var sor = line.Split(';');
        this.nev = sor[0];
        this.nepesseg = int.Parse(sor[1]);
        this.tolto = int.Parse(sor[2]) == 1;
        this.x = int.Parse(sor[3]);
        this.y = int.Parse(sor[4]);
    }
}