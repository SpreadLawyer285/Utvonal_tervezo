namespace Utvonal_tervezo;

class Program
{
    public static List<Varos> Varosok = new List<Varos>();
    public static List<int> utvonalak = new List<int>();
    public static int megtehetoTav = 200;

    public static List<Varos> Beolvasas(string file)
    {
        using StreamReader sr = new StreamReader(file);
        sr.ReadLine();
        string line;
        while ((line = sr.ReadLine()) != null)
        {
            Varosok.Add(new Varos(line));
        }
        return Varosok;
    }
    
    public static bool MegtehetoE()
    {
        for (int i = 0; i < utvonalak.Count; i++)
        {
            if (utvonalak[i] > megtehetoTav)
            {
                return false;
            }

            if (Varosok[i].tolto != true)
            {
                megtehetoTav -= utvonalak[i];
            }
        }

        return true;
    }

    static void Main(string[] args)
    {
        Beolvasas("varosok.csv");

        for (int i = 1; i < Varosok.Count; i++)
        {
            int r = Convert.ToInt32(Math.Sqrt(Math.Pow(Varosok[i].x - Varosok[i].y, 2) +
                                              Math.Pow(Varosok[i - 1].x - Varosok[i - 1].y, 2)));
            utvonalak.Add(r);
        }

        bool megteheto = MegtehetoE();

        Console.WriteLine(megteheto ? "Igaz: az út megtehető." : "Hamis: az út nem tehető meg.");
    }
}