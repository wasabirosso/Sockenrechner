namespace Sockenrechner;

public class SockenErgebnis
{
    public int Gesamtmaschen { get; set; }
    public int SchaftReihen { get; set; }
    public double Schaftlaenge { get; set; }
    public int Fersenmaschen { get; set; }
    public int FersenblattReihen { get; set; }
    public int FersenMittelmaschen { get; set; }
    public int FersenSeitenmaschen { get; set; }
    public int WendReihenPaare { get; set; }
    public int Aufgenommenemaschen { get; set; }
    public int BlattReihen { get; set; }
    public double BlattlaengeCm { get; set; }
    public bool MitBandspitze { get; set; }
    public double SpitzenlaengeCm { get; set; }
    public int SpitzenAbnahmeReihen { get; set; }
    public double MaschenPro10cm { get; set; }
    public double ReihenPro10cm { get; set; }
    public double Fusslaenge { get; set; }
    public double Ballenumfang { get; set; }
}