using System.Collections.Generic;

namespace Sockenrechner;

public static class SockenBerechnung
{
    private static readonly Dictionary<int, Schuhmasse> SchuhgroessenMasse = new()
    {
        {35, new Schuhmasse(22.5, 20.5)},
        {36, new Schuhmasse(23.0, 21.0)},
        {37, new Schuhmasse(23.5, 21.5)},
        {38, new Schuhmasse(24.0, 22.0)},
        {39, new Schuhmasse(24.5, 22.5)},
        {40, new Schuhmasse(25.0, 23.0)},
        {41, new Schuhmasse(25.5, 23.5)},
        {42, new Schuhmasse(26.0, 24.0)},
        {43, new Schuhmasse(26.5, 24.5)},
        {44, new Schuhmasse(27.0, 25.0)},
        {45, new Schuhmasse(27.5, 25.5)},
        {46, new Schuhmasse(28.0, 26.0)},
        {47, new Schuhmasse(28.5, 26.5)},
        {48, new Schuhmasse(29.0, 27.0)},
    };

    public static IEnumerable<int> AlleSchuhgroessen => SchuhgroessenMasse.Keys.OrderBy(x => x);

    public static Schuhmasse? MasseVonSchuhgroesse(int size)
    {
        return SchuhgroessenMasse.TryGetValue(size, out var masse) ? masse : null;
    }

    public static SockenErgebnis Berechnen(double maschenPro10cm, double reihenPro10cm, double fusslaenge, double ballenumfang, double schaftlaenge, bool mitBandspitze)
    {
        // Basic calculations for sock knitting pattern
        // This is a simplified implementation - real calculations would be more complex

        var ergebnis = new SockenErgebnis
        {
            MaschenPro10cm = maschenPro10cm,
            ReihenPro10cm = reihenPro10cm,
            Fusslaenge = fusslaenge,
            Ballenumfang = ballenumfang,
            Schaftlaenge = schaftlaenge,
            MitBandspitze = mitBandspitze,
        };

        // Calculate total stitches for cuff
        double schaftUmfang = ballenumfang * 0.9; // Slightly smaller than ball
        ergebnis.Gesamtmaschen = (int)Math.Round(schaftUmfang / 10.0 * maschenPro10cm);

        // Cuff rows
        ergebnis.SchaftReihen = (int)Math.Round(schaftlaenge / 10.0 * reihenPro10cm);

        // Heel calculations (simplified)
        ergebnis.Fersenmaschen = ergebnis.Gesamtmaschen / 2;
        ergebnis.FersenblattReihen = ergebnis.Fersenmaschen;
        ergebnis.FersenMittelmaschen = ergebnis.Fersenmaschen / 2;
        ergebnis.FersenSeitenmaschen = (ergebnis.Fersenmaschen - ergebnis.FersenMittelmaschen) / 2;
        ergebnis.WendReihenPaare = ergebnis.FersenMittelmaschen / 2;

        // Instep and toe
        ergebnis.Aufgenommenemaschen = ergebnis.FersenSeitenmaschen;
        double fussReihen = fusslaenge / 10.0 * reihenPro10cm;
        ergebnis.BlattReihen = (int)Math.Round(fussReihen - ergebnis.FersenblattReihen);
        ergebnis.BlattlaengeCm = fusslaenge - (ergebnis.FersenblattReihen / reihenPro10cm * 10.0);

        // Toe
        ergebnis.SpitzenlaengeCm = 5.0; // Approximate toe length
        ergebnis.SpitzenAbnahmeReihen = (int)Math.Round(ergebnis.SpitzenlaengeCm / 10.0 * reihenPro10cm / 2.0);

        return ergebnis;
    }
}