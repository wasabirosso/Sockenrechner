namespace Sockenrechner;

public struct Schuhmasse
{
    public double Fusslaenge { get; }
    public double Ballenumfang { get; }

    public Schuhmasse(double fusslaenge, double ballenumfang)
    {
        Fusslaenge = fusslaenge;
        Ballenumfang = ballenumfang;
    }
}