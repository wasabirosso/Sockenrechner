namespace Sockenrechner;

public class MainForm : Form
{
    // ── Farben & Fonts (angelehnt an die Homepage) ─────────────────────────
    private static readonly Color FarbeHintergrund  = Color.FromArgb(255, 255, 255);
    private static readonly Color FarbeWeiss        = Color.White;
    private static readonly Color FarbeAkzent       = Color.FromArgb(180, 60, 40);    // Dunkelrot wie Überschriften
    private static readonly Color FarbeTrenn        = Color.FromArgb(210, 200, 195);
    private static readonly Color FarbeText         = Color.FromArgb(40, 40, 40);
    private static readonly Color FarbeGrau         = Color.FromArgb(110, 110, 110);
    private static readonly Color FarbeErgebnisHG   = Color.FromArgb(240, 255, 245);
    private static readonly Color FarbeErgebnisRand = Color.FromArgb(100, 170, 120);
    private static readonly Color FarbeErgebnisText = Color.FromArgb(30, 110, 60);
    private static readonly Color FarbeButtonHG     = Color.FromArgb(180, 60, 40);

    private static readonly Font FontSeitenTitel  = new("Segoe UI", 22, FontStyle.Bold);
    private static readonly Font FontAbschnitt    = new("Segoe UI", 13, FontStyle.Bold);
    private static readonly Font FontFett         = new("Segoe UI", 10, FontStyle.Bold);
    private static readonly Font FontNormal       = new("Segoe UI", 10);
    private static readonly Font FontKlein        = new("Segoe UI", 9);
    private static readonly Font FontKleinKursiv  = new("Segoe UI", 9, FontStyle.Italic);
    private static readonly Font FontButton       = new("Segoe UI", 11, FontStyle.Bold);
    private static readonly Font FontErgebnisTitel= new("Segoe UI", 12, FontStyle.Bold);
    private static readonly Font FontErgebnisWert = new("Segoe UI", 10, FontStyle.Bold);

    // ── Eingabe-Controls ───────────────────────────────────────────────────
    private NumericUpDown nudMaschen  = null!;
    private NumericUpDown nudReihen   = null!;
    private RadioButton   rbFussmass = null!;
    private RadioButton   rbSchuh    = null!;
    private NumericUpDown nudFuss    = null!;
    private NumericUpDown nudBallen  = null!;
    private ComboBox      cmbSchuh   = null!;
    private NumericUpDown nudSchaft  = null!;
    private RadioButton   rbBand     = null!;
    private RadioButton   rbBumerang = null!;
    private Button        btnCalc    = null!;
    private Panel         pnlErgebnis= null!;

    public MainForm()
    {
        Text          = "Sockenrechner";
        Size          = new Size(900, 1000);
        MinimumSize   = new Size(820, 700);
        BackColor     = FarbeHintergrund;
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;

        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = FarbeHintergrund };
        Controls.Add(scroll);

        // Haupt-Container
        var main = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents  = false,
            AutoSize      = true,
            AutoSizeMode  = AutoSizeMode.GrowAndShrink,
            Padding       = new Padding(30, 20, 30, 40),
            Width         = 860,
            BackColor     = FarbeHintergrund,
        };
        scroll.Controls.Add(main);

        int breite = 790; // Breite aller Boxen

        // ══════════════════════════════════════════════════════════════
        // TITEL
        // ══════════════════════════════════════════════════════════════
        main.Controls.Add(Label("Sockenrechner", FontSeitenTitel, FarbeAkzent, unten: 4));
        main.Controls.Add(Trennlinie(breite, 2, FarbeAkzent, unten: 8));
        main.Controls.Add(Label(
            "Berechnen Sie einfach alle notwendigen Angaben für Ihre perfekt sitzende Socke.",
            FontNormal, FarbeGrau, unten: 20));

        // ══════════════════════════════════════════════════════════════
        // ABSCHNITT: Ihre Angaben
        // ══════════════════════════════════════════════════════════════
        main.Controls.Add(AbschnittTitel("Ihre Angaben", breite));

        // ── Maschenprobe ────────────────────────────────────────────
        var boxMaschen = Weissbox(breite);
        boxMaschen.Controls.Add(Label("Geben Sie Ihre Maschenprobe ein", FontFett, FarbeText, unten: 10));
        var tM = EingabeTabelle(boxMaschen);
        Zeile(tM, 0, "10 cm  =", ref nudMaschen, 1, 99, 1, 30, 0, "Maschen");
        Zeile(tM, 1, "10 cm  =", ref nudReihen,  1, 99, 1, 40, 0, "Reihen");
        main.Controls.Add(boxMaschen);

        // ── Fußmaß / Schuhgröße ─────────────────────────────────────
        var boxFuss = Weissbox(breite);
        boxFuss.Controls.Add(Label("Wählen Sie die Berechnungsgrundlage", FontFett, FarbeText, unten: 12));

        // Radio: Fußmaß
        rbFussmass = new RadioButton
        {
            Text    = "Geben Sie entweder Ihre Fußlänge und Ihren gemessenen Ballenumfang an",
            Checked = true, AutoSize = true, Font = FontFett,
            Margin  = new Padding(0, 0, 0, 8), ForeColor = FarbeText,
        };
        rbFussmass.CheckedChanged += (_, _) => FeldAktivieren();
        boxFuss.Controls.Add(rbFussmass);

        var tFuss = EingabeTabelle(boxFuss);
        Zeile(tFuss, 0, "Ihre Fußlänge:",               ref nudFuss,   10, 40, 0.5m, 26, 1, "cm");
        Zeile(tFuss, 1, "Ihr gemessener Ballenumfang:",  ref nudBallen, 10, 45, 0.5m, 24, 1, "cm");

        boxFuss.Controls.Add(Trennlinie(740, 1, FarbeTrenn, oben: 14, unten: 14));

        // Radio: Schuhgröße
        rbSchuh = new RadioButton
        {
            Text   = "Oder geben Sie einfach nur Ihre Schuhgröße an",
            AutoSize = true, Font = FontFett,
            Margin = new Padding(0, 0, 0, 8), ForeColor = FarbeText,
        };
        rbSchuh.CheckedChanged += (_, _) => FeldAktivieren();
        boxFuss.Controls.Add(rbSchuh);

        var tSchuh = EingabeTabelle(boxFuss);
        tSchuh.Controls.Add(Label("Ihre Schuhgröße:", FontNormal, FarbeText, 0), 0, 0);
        cmbSchuh = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = FontNormal, Width = 90,
            Enabled = false,
            Margin = new Padding(0, 3, 0, 3),
        };
        foreach (var s in SockenBerechnung.AlleSchuhgroessen)
            cmbSchuh.Items.Add(s);
        cmbSchuh.SelectedItem = 38;
        cmbSchuh.SelectedIndexChanged += SchuhGeaendert;
        tSchuh.Controls.Add(cmbSchuh, 1, 0);

        main.Controls.Add(boxFuss);

        // ── Schaftlänge ─────────────────────────────────────────────
        var boxSchaft = Weissbox(breite);
        boxSchaft.Controls.Add(Label("Wie lang soll der Schaft Ihrer Socke werden?", FontFett, FarbeText, unten: 10));
        var tSchaft = EingabeTabelle(boxSchaft);
        Zeile(tSchaft, 0, "Ihre gewünschte Schaftlänge:", ref nudSchaft, 5, 80, 1, 20, 0, "cm");
        boxSchaft.Controls.Add(Label(
            "Bitte beachten Sie: Bei der Schaftlänge handelt es sich um Ca.-Angaben,\n" +
            "denn für das Bündchen wäre sonst eine eigene Maschenprobe erforderlich.",
            FontKleinKursiv, FarbeGrau, unten: 0));
        main.Controls.Add(boxSchaft);

        // ── Spitzenart ───────────────────────────────────────────────
        var boxSpitze = Weissbox(breite);
        boxSpitze.Controls.Add(Label("Welche Art Spitze möchten Sie arbeiten?", FontFett, FarbeText, unten: 10));
        rbBand = new RadioButton
        {
            Text = "Socke mit Bandspitze", Checked = true,
            AutoSize = true, Font = FontNormal,
            Margin = new Padding(0, 2, 0, 4), ForeColor = FarbeText,
        };
        rbBumerang = new RadioButton
        {
            Text = "Socke mit Bumerangspitze",
            AutoSize = true, Font = FontNormal,
            Margin = new Padding(0, 2, 0, 2), ForeColor = FarbeText,
        };
        boxSpitze.Controls.Add(rbBand);
        boxSpitze.Controls.Add(rbBumerang);
        main.Controls.Add(boxSpitze);

        // ── Berechnen-Button ────────────────────────────────────────
        btnCalc = new Button
        {
            Text      = "Berechnen",
            Font      = FontButton,
            ForeColor = FarbeWeiss,
            BackColor = FarbeButtonHG,
            FlatStyle = FlatStyle.Flat,
            Size      = new Size(160, 44),
            Margin    = new Padding(0, 16, 0, 16),
            Cursor    = Cursors.Hand,
        };
        btnCalc.FlatAppearance.BorderSize = 0;
        btnCalc.Click += BtnCalc_Click;
        main.Controls.Add(btnCalc);

        // ── Ergebnis-Panel (anfangs versteckt) ──────────────────────
        pnlErgebnis = new Panel
        {
            AutoSize     = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor    = FarbeErgebnisHG,
            BorderStyle  = BorderStyle.FixedSingle,
            Padding      = new Padding(20),
            Visible      = false,
            Width        = breite,
            Margin       = new Padding(0, 0, 0, 20),
        };
        main.Controls.Add(pnlErgebnis);

        // ══════════════════════════════════════════════════════════════
        // ABSCHNITT: So verwenden Sie den Sockenrechner
        // ══════════════════════════════════════════════════════════════
        main.Controls.Add(AbschnittTitel("So verwenden Sie den Sockenrechner", breite));

        var boxAnleitung = Weissbox(breite);
        var anleitung = new[]
        {
            ("1.", "Geben Sie Ihre Maschenprobe ein."),
            ("2.", "Wählen Sie zwischen Ihrem individuellen Fußmaß oder Ihrer Schuhgröße."),
            ("3.", "Fußmaß: Geben Sie Ihre Fußlänge und Ihren Ballenumfang ein.\n    Schuhgröße: Geben Sie Ihre Schuhgröße ein – das Ballenmaß korrigiert sich automatisch."),
            ("4.", "Geben Sie Ihre gewünschte Schaftlänge ein.\n    Hinweis: Bei der Schaftlänge handelt es sich um Ca.-Angaben, da für das Bündchen\n    eine eigene Maschenprobe erforderlich wäre."),
            ("5.", "Wählen Sie die Art der Sockenspitze."),
            ("6.", "Bestätigen Sie den Button Berechnen und lesen Sie alle notwendigen Angaben ab."),
        };
        var tAnl = new TableLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2, RowCount = anleitung.Length,
            Padding = new Padding(0), Margin = new Padding(0),
        };
        tAnl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 30));
        tAnl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        for (int i = 0; i < anleitung.Length; i++)
        {
            var (nr, txt) = anleitung[i];
            tAnl.Controls.Add(new Label { Text = nr, Font = FontFett, AutoSize = true,
                Margin = new Padding(0, 3, 6, 6), ForeColor = FarbeAkzent }, 0, i);
            tAnl.Controls.Add(new Label { Text = txt, Font = FontNormal, AutoSize = true,
                Margin = new Padding(0, 3, 0, 6), ForeColor = FarbeText }, 1, i);
        }
        boxAnleitung.Controls.Add(tAnl);
        main.Controls.Add(boxAnleitung);

        // ══════════════════════════════════════════════════════════════
        // ABSCHNITT: So vermessen Sie Ihre Füße
        // ══════════════════════════════════════════════════════════════
        main.Controls.Add(AbschnittTitel("So vermessen Sie Ihre Füße", breite));

        var boxFoto = Weissbox(breite);
        boxFoto.Controls.Add(Label(
            "Den Ballenumfang messen Sie an der breitesten Stelle Ihres vorderen Fußballens.",
            FontNormal, FarbeText, unten: 14));

        // Bilder nebeneinander
        var picRow = new FlowLayoutPanel
        {
            AutoSize      = true,
            AutoSizeMode  = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents  = false,
            Margin        = new Padding(0, 0, 0, 14),
        };

        // Bild 1: Seitenansicht
        var pic1 = LadeBild("g_fuesse_s-min.jpg", 340, 200, "Seitenansicht – Fußlänge messen");
        picRow.Controls.Add(pic1);

        // Abstand
        picRow.Controls.Add(new Panel { Width = 20, Height = 1, BackColor = Color.Transparent });

        // Bild 2: Aufsicht / Ballenumfang
        var pic2 = LadeBild("g_fuesse_ou-min.jpg", 340, 200, "Aufsicht – Ballenumfang messen");
        picRow.Controls.Add(pic2);

        boxFoto.Controls.Add(picRow);

        boxFoto.Controls.Add(Label(
            "Um Ihre Gesamtfußlänge zu messen, legen Sie ein Blatt Papier an eine Wand.\n" +
            "Stellen Sie Ihren Fuß mit der Ferse locker an die Wand auf das Blatt.\n" +
            "Nun setzen Sie mit einem Stift am großen Zeh, möglichst im 90°-Winkel, eine Markierung.\n" +
            "Messen Sie den Abstand von der Markierung bis zur Blattkante.",
            FontNormal, FarbeText, unten: 0));

        main.Controls.Add(boxFoto);
    }

    // ══════════════════════════════════════════════════════════════════════
    // Bild laden mit Tooltip als Fallback
    // ══════════════════════════════════════════════════════════════════════
    private static Panel LadeBild(string dateiname, int w, int h, string beschreibung)
    {
        var container = new Panel
        {
            Width       = w,
            Height      = h,
            BorderStyle = BorderStyle.None,
            BackColor   = Color.White,
            Margin      = new Padding(0),
        };

        // Bildpfad: erst neben der .exe, dann im Projektordner
        string? pfad = null;
        var kandidaten = new[]
        {
            Path.Combine(AppContext.BaseDirectory, dateiname),
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", dateiname),
            Path.Combine(Directory.GetCurrentDirectory(), dateiname),
        };
        foreach (var k in kandidaten)
        {
            if (File.Exists(k)) { pfad = k; break; }
        }

        if (pfad != null)
        {
            try
            {
                var img = Image.FromFile(pfad);
                var pb  = new PictureBox
                {
                    Image    = img,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Dock     = DockStyle.Fill,
                };
                container.Controls.Add(pb);
                return container;
            }
            catch { /* Fallback unten */ }
        }

        // Fallback: Beschriftung falls Bild nicht gefunden
        var lbl = new Label
        {
            Text      = $"📷\n{beschreibung}\n\n(Bild: {dateiname})",
            TextAlign = ContentAlignment.MiddleCenter,
            Dock      = DockStyle.Fill,
            Font      = new Font("Segoe UI", 9, FontStyle.Italic),
            ForeColor = Color.FromArgb(150, 130, 120),
        };
        container.Controls.Add(lbl);
        return container;
    }

    // ══════════════════════════════════════════════════════════════════════
    // Berechnen
    // ══════════════════════════════════════════════════════════════════════
    private void BtnCalc_Click(object? sender, EventArgs e)
    {
        var erg = SockenBerechnung.Berechnen(
            (double)nudMaschen.Value,
            (double)nudReihen.Value,
            (double)nudFuss.Value,
            (double)nudBallen.Value,
            (double)nudSchaft.Value,
            rbBand.Checked);

        ZeigeErgebnis(erg);
    }

    private void ZeigeErgebnis(SockenErgebnis e)
    {
        pnlErgebnis.Controls.Clear();

        var flp = new FlowLayoutPanel
        {
            AutoSize      = true,
            AutoSizeMode  = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents  = false,
            Width         = 740,
        };
        pnlErgebnis.Controls.Add(flp);

        flp.Controls.Add(new Label
        {
            Text      = "Ihr Strickplan",
            Font      = FontErgebnisTitel,
            ForeColor = FarbeErgebnisText,
            AutoSize  = true,
            Margin    = new Padding(0, 0, 0, 10),
        });

        ErgebnisBlock(flp, "Schaft",
            ("Gesamtmaschen anschlagen:",          $"{e.Gesamtmaschen} Maschen"),
            ("Schaft stricken:",                   $"{e.SchaftReihen} Reihen  (≈ {e.Schaftlaenge:0.#} cm)")
        );

        ErgebnisBlock(flp, "Ferse – Fersenblatt",
            ("Fersenmaschen (halbe Maschen):",     $"{e.Fersenmaschen} Maschen"),
            ("Fersenblatt stricken:",              $"{e.FersenblattReihen} Reihen"),
            ("Mittelmaschen (Wendepunkt):",        $"{e.FersenMittelmaschen} Maschen"),
            ("Seitenmaschen je Seite:",            $"{e.FersenSeitenmaschen} Maschen"),
            ("Wendreihen-Paare:",                  $"{e.WendReihenPaare}× wenden")
        );

        ErgebnisBlock(flp, "Käppchen & Blatt",
            ("Maschen aufnehmen je Seite:",        $"{e.Aufgenommenemaschen} Maschen"),
            ("Blatt stricken:",                    $"{e.BlattReihen} Reihen  (≈ {e.BlattlaengeCm:0.#} cm)")
        );

        string spTyp = e.MitBandspitze ? "Bandspitze" : "Bumerangspitze";
        ErgebnisBlock(flp, $"Spitze ({spTyp})",
            ("Spitzenlänge gesamt:",               $"≈ {e.SpitzenlaengeCm:0.#} cm"),
            ("Abnahme-Reihenpaare:",               $"{e.SpitzenAbnahmeReihen}× (alle 2 Reihen 4 Maschen abnehmen)")
        );

        flp.Controls.Add(new Label
        {
            Text = $"Maschenprobe: {e.MaschenPro10cm} M / {e.ReihenPro10cm} R pro 10 cm  ·  " +
                   $"Fuß: {e.Fusslaenge} cm  ·  Ballen: {e.Ballenumfang} cm  ·  Schaft: {e.Schaftlaenge} cm",
            Font = FontKleinKursiv, ForeColor = Color.Gray,
            AutoSize = true, Margin = new Padding(0, 12, 0, 0),
        });

        pnlErgebnis.Visible = true;
        pnlErgebnis.BringToFront();
    }

    private void ErgebnisBlock(FlowLayoutPanel flp, string titel, params (string Key, string Value)[] zeilen)
    {
        flp.Controls.Add(new Label
        {
            Text      = titel,
            Font      = FontFett,
            ForeColor = FarbeErgebnisText,
            AutoSize  = true,
            Margin    = new Padding(0, 8, 0, 2),
        });
        flp.Controls.Add(Trennlinie(700, 1, FarbeErgebnisRand, unten: 4));

        foreach (var (key, val) in zeilen)
        {
            var row = new TableLayoutPanel
            {
                ColumnCount = 2, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Width = 700, Margin = new Padding(0, 1, 0, 1),
            };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            row.Controls.Add(new Label { Text = key, Font = FontNormal, AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            row.Controls.Add(new Label { Text = val, Font = FontErgebnisWert, AutoSize = true, Anchor = AnchorStyles.Left, ForeColor = FarbeErgebnisText }, 1, 0);
            flp.Controls.Add(row);
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    // Eingabe-Interaktion
    // ══════════════════════════════════════════════════════════════════════
    private void FeldAktivieren()
    {
        bool fm = rbFussmass.Checked;
        nudFuss.Enabled   = fm;
        nudBallen.Enabled = fm;
        cmbSchuh.Enabled  = !fm;
        if (!fm) SchuhGeaendert(null, EventArgs.Empty);
    }

    private void SchuhGeaendert(object? sender, EventArgs e)
    {
        if (cmbSchuh.SelectedItem is int sz)
        {
            var m = SockenBerechnung.MasseVonSchuhgroesse(sz);
            if (m.HasValue)
            {
                nudFuss.Value   = (decimal)m.Value.Fusslaenge;
                nudBallen.Value = (decimal)m.Value.Ballenumfang;
            }
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    // UI-Hilfsmethoden
    // ══════════════════════════════════════════════════════════════════════

    private static Label AbschnittTitel(string text, int breite)
    {
        return new Label
        {
            Text      = text,
            Font      = FontAbschnitt,
            ForeColor = FarbeAkzent,
            Width     = breite,
            AutoSize  = false,
            Height    = 40,  // Erhöht für bessere Sichtbarkeit
            TextAlign = ContentAlignment.BottomLeft,
            Margin    = new Padding(0, 24, 0, 12),  // Mehr Abstand oben und unten
            BorderStyle = BorderStyle.None,
        };
    }

    private static FlowLayoutPanel Weissbox(int breite)
    {
        return new FlowLayoutPanel
        {
            FlowDirection  = FlowDirection.TopDown,
            WrapContents   = false,
            BackColor      = FarbeWeiss,
            AutoSize       = true,
            AutoSizeMode   = AutoSizeMode.GrowAndShrink,
            Width          = breite,
            MinimumSize    = new Size(breite, 80),  // Mindesthöhe für konsistente Größe
            Padding        = new Padding(18, 14, 18, 16),
            Margin         = new Padding(0, 0, 0, 15),  // Mehr Abstand unten
            BorderStyle    = BorderStyle.FixedSingle,
        };
    }

    private static Label Label(string text, Font font, Color farbe, int unten = 0, int oben = 0)
    {
        return new Label
        {
            Text      = text,
            Font      = font,
            ForeColor = farbe,
            AutoSize  = true,
            Margin    = new Padding(0, oben, 0, unten),
        };
    }

    private static Panel Trennlinie(int breite, int hoehe, Color farbe, int oben = 0, int unten = 0)
    {
        return new Panel
        {
            Width     = breite,
            Height    = hoehe,
            BackColor = farbe,
            Margin    = new Padding(0, oben, 0, unten),
        };
    }

    private static TableLayoutPanel EingabeTabelle(Panel parent)
    {
        var tbl = new TableLayoutPanel
        {
            AutoSize     = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount  = 3,
            Padding      = new Padding(0),
            Margin       = new Padding(0, 0, 0, 6),
        };
        tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 290));
        tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        tbl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        parent.Controls.Add(tbl);
        return tbl;
    }

    private static void Zeile(TableLayoutPanel tbl, int row, string lblText,
        ref NumericUpDown nud,
        decimal min, decimal max, decimal inc, decimal val, int dec, string einheit)
    {
        tbl.RowCount = Math.Max(tbl.RowCount, row + 1);
        tbl.Controls.Add(new Label
        {
            Text      = lblText,
            Font      = FontNormal,
            ForeColor = FarbeText,
            AutoSize  = true,
            Anchor    = AnchorStyles.Left | AnchorStyles.Top,
            Margin    = new Padding(0, 5, 10, 4),
        }, 0, row);

        nud = new NumericUpDown
        {
            Minimum       = min,
            Maximum       = max,
            Increment     = inc,
            Value         = val,
            DecimalPlaces = dec,
            Font          = FontNormal,
            Width         = 100,
            Margin        = new Padding(0, 3, 8, 4),
        };
        tbl.Controls.Add(nud, 1, row);

        tbl.Controls.Add(new Label
        {
            Text      = einheit,
            Font      = FontNormal,
            ForeColor = FarbeText,
            AutoSize  = true,
            Anchor    = AnchorStyles.Left | AnchorStyles.Top,
            Margin    = new Padding(0, 5, 0, 4),
        }, 2, row);
    }
}
