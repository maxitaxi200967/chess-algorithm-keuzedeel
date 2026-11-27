using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Schaakspel
{
    public partial class Form1 : Form
    {
        private readonly Button[,] _knoppen = new Button[8, 8];
        private readonly SchaakBord _bord = new SchaakBord();

        private int _geselecteerdeRij = -1;
        private int _geselecteerdeKolom = -1;
        private List<Zet> _beschikbareZetten = new List<Zet>();
        private Zet _laatsteEngineZet;
        private bool _computerDenkt;
        private int _spelVersie;

        // Kleuren voor het schaakbord
        private readonly Color _kleurLicht = Color.FromArgb(240, 217, 181);
        private readonly Color _kleurDonker = Color.FromArgb(181, 136, 99);
        private readonly Color _kleurLaatsteZetLicht = Color.FromArgb(247, 223, 118);
        private readonly Color _kleurLaatsteZetDonker = Color.FromArgb(214, 178, 72);
        private readonly Color _kleurSelectie = Color.FromArgb(186, 202, 68);
        private readonly Color _kleurOptie = Color.FromArgb(129, 182, 76);
        private readonly Color _kleurSchaak = Color.FromArgb(235, 97, 80);

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MaakBordKnoppen();
            UpdateBordWeergave();
        }

        private void MaakBordKnoppen()
        {
            pnlBord.Controls.Clear();
            int knopGrootte = 60; // 8 * 60 = 480 pixels

            for (int r = 0; r < 8; r++)
            {
                for (int k = 0; k < 8; k++)
                {
                    Button btn = new Button
                    {
                        Size = new Size(knopGrootte, knopGrootte),
                        Location = new Point(k * knopGrootte, r * knopGrootte),
                        Font = new Font("Segoe UI Symbol", 24F, FontStyle.Bold),
                        FlatStyle = FlatStyle.Flat,
                        Margin = new Padding(0),
                        Tag = new Point(r, k)
                    };
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Click += VeldKnop_Click;

                    _knoppen[r, k] = btn;
                    pnlBord.Controls.Add(btn);
                }
            }
        }

        private void VeldKnop_Click(object sender, EventArgs e)
        {
            if (_computerDenkt || _bord.AanDeBeurt != Kleur.Wit)
            {
                return;
            }

            Button geklikteKnop = (Button)sender;
            Point punt = (Point)geklikteKnop.Tag;
            int r = punt.X;
            int k = punt.Y;

            SchaakStuk gekliktStuk = _bord.Veld[r, k];

            // 1. Er was al een stuk geselecteerd: kijken of we hiernaartoe kunnen zetten
            if (_geselecteerdeRij != -1)
            {
                Zet gekozenZet = _beschikbareZetten.Find(z => z.NaarRij == r && z.NaarKolom == k);

                if (gekozenZet != null)
                {
                    // Geldige zet uitvoeren
                    DeselecteerZonderUpdate();
                    VoerZetUit(gekozenZet);
                    return;
                }
                else if (gekliktStuk != null && gekliktStuk.Kleur == _bord.AanDeBeurt)
                {
                    // Klikken op een ander eigen stuk: wissel selectie
                    SelecteerStuk(r, k);
                    return;
                }
                else
                {
                    // Klikken op een leeg veld of ongeldig veld: deselecteer
                    Deselecteer();
                    return;
                }
            }

            // 2. Er was nog niks geselecteerd: selecteer als het een eigen stuk is
            if (gekliktStuk != null && gekliktStuk.Kleur == _bord.AanDeBeurt)
            {
                SelecteerStuk(r, k);
            }
        }

        private void SelecteerStuk(int r, int k)
        {
            _geselecteerdeRij = r;
            _geselecteerdeKolom = k;

            // Zoek alle legale zetten voor specifiek dit geselecteerde stuk
            List<Zet> alleLegale = _bord.GeefLegaleZetten();
            _beschikbareZetten = alleLegale.FindAll(z => z.VanRij == r && z.VanKolom == k);

            UpdateBordWeergave();
        }

        private void Deselecteer()
        {
            DeselecteerZonderUpdate();
            UpdateBordWeergave();
        }

        private void DeselecteerZonderUpdate()
        {
            _geselecteerdeRij = -1;
            _geselecteerdeKolom = -1;
            _beschikbareZetten.Clear();
        }

        private async void VoerZetUit(Zet zet)
        {
            PasZetToeInUi(zet);
            ControleerSpelstatus();

            if (_bord.AanDeBeurt == Kleur.Zwart && !_bord.IsSchaakmat() && !_bord.IsPat())
            {
                _computerDenkt = true;
                int huidigeVersie = _spelVersie;
                lblStatus.ForeColor = Color.DarkBlue;
                lblStatus.Text = "Engine denkt...";
                pnlBord.Refresh();

                SchaakBord kopie = _bord.Kloon();
                Zet computerZet = await Task.Run(() => algoritme.KiesZet(kopie));

                if (IsDisposed || huidigeVersie != _spelVersie)
                {
                    return;
                }

                _computerDenkt = false;

                if (computerZet != null)
                {
                    PasZetToeInUi(computerZet);
                    bool isSchaak = _bord.StaatSchaak(_bord.AanDeBeurt);
                    GeluidSpeler.SpeelEngineZetGeluid(computerZet, isSchaak);
                    ControleerSpelstatus();
                }
            }
        }

        private void PasZetToeInUi(Zet zet)
        {
            string speler = _bord.AanDeBeurt == Kleur.Wit ? "Wit" : "Zwart";
            _bord.DoeZet(zet);

            if (zet.VerplaatstStuk.Kleur == Kleur.Zwart)
            {
                _laatsteEngineZet = zet;
            }

            lstGeschiedenis.Items.Add($"{lstGeschiedenis.Items.Count + 1}. {speler}: {zet}");
            lstGeschiedenis.TopIndex = lstGeschiedenis.Items.Count - 1;

            UpdateBordWeergave();
        }

        private void UpdateBordWeergave()
        {
            Zet laatsteZet = _bord.LaatsteZet;

            for (int r = 0; r < 8; r++)
            {
                for (int k = 0; k < 8; k++)
                {
                    Button btn = _knoppen[r, k];
                    SchaakStuk stuk = _bord.Veld[r, k];

                    // Basiskleur van het veld (schaakbord patroon)
                    bool isLicht = (r + k) % 2 == 0;
                    btn.BackColor = isLicht ? _kleurLicht : _kleurDonker;

                    // Highlight voor laatst gespeelde zet (van- en naar-veld)
                    if (laatsteZet != null &&
                        ((r == laatsteZet.VanRij && k == laatsteZet.VanKolom) ||
                         (r == laatsteZet.NaarRij && k == laatsteZet.NaarKolom)))
                    {
                        btn.BackColor = isLicht ? _kleurLaatsteZetLicht : _kleurLaatsteZetDonker;
                    }

                    // Stuk symbool en tekstkleur
                    if (stuk != null)
                    {
                        btn.Text = stuk.Symbool;
                        btn.ForeColor = (stuk.Kleur == Kleur.Wit) ? Color.White : Color.Black;
                    }
                    else
                    {
                        btn.Text = "";
                    }

                    // Highlight voor geselecteerd stuk
                    if (r == _geselecteerdeRij && k == _geselecteerdeKolom)
                    {
                        btn.BackColor = _kleurSelectie;
                    }

                    // Highlight voor mogelijke zet-bestemmingen
                    if (_beschikbareZetten.Exists(z => z.NaarRij == r && z.NaarKolom == k))
                    {
                        btn.BackColor = _kleurOptie;
                    }

                    // Schaak highlight op de koning
                    if (stuk != null && stuk.Type == StukType.Koning && stuk.Kleur == _bord.AanDeBeurt && _bord.StaatSchaak(_bord.AanDeBeurt))
                    {
                        btn.BackColor = _kleurSchaak;
                    }
                }
            }

            // Labels bijwerken
            string spelerTekst = _bord.AanDeBeurt == Kleur.Wit ? "Wit" : "Zwart";
            lblBeurt.Text = $"Beurt: {spelerTekst}";

            int score = _bord.Evalueer();
            string scoreTekst = score > 0 ? $"+{score}" : $"{score}";
            lblScore.Text = $"Materiaal score: {scoreTekst}";

            lblLaatsteZet.Text = FormateerEngineZet(_laatsteEngineZet);
        }

        private static string FormateerEngineZet(Zet zet)
        {
            if (zet == null)
            {
                return "Engine zet: nog geen";
            }

            string symbool = zet.VerplaatstStuk != null ? zet.VerplaatstStuk.Symbool : "";
            string stukNaam = StukNaam(zet.VerplaatstStuk);

            if (zet.IsRokade)
            {
                string soort = zet.NaarKolom > zet.VanKolom ? "Korte rokade (O-O)" : "Lange rokade (O-O-O)";
                return $"Engine: {symbool} {soort}";
            }

            string van = VeldNaam(zet.VanRij, zet.VanKolom);
            string naar = VeldNaam(zet.NaarRij, zet.NaarKolom);
            string pijl = zet.GeslagenStuk != null ? "x" : "→";
            string extra = zet.IsEnPassant ? " (e.p.)" : (zet.IsPromotie ? " =Dame" : "");

            return $"Engine: {symbool} {stukNaam} {van} {pijl} {naar}{extra}";
        }

        private static string VeldNaam(int rij, int kolom)
        {
            char letter = (char)('a' + kolom);
            int cijfer = 8 - rij;
            return $"{letter}{cijfer}";
        }

        private static string StukNaam(SchaakStuk stuk)
        {
            if (stuk == null) return "";
            switch (stuk.Type)
            {
                case StukType.Pion: return "Pion";
                case StukType.Paard: return "Paard";
                case StukType.Loper: return "Loper";
                case StukType.Toren: return "Toren";
                case StukType.Dame: return "Dame";
                case StukType.Koning: return "Koning";
                default: return "";
            }
        }

        private void ControleerSpelstatus()
        {
            if (_bord.IsSchaakmat())
            {
                Kleur winnaar = (_bord.AanDeBeurt == Kleur.Wit) ? Kleur.Zwart : Kleur.Wit;
                string resultaat = PgnExporter.BepaalResultaat(_bord);
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = $"SCHAAKMAT! {winnaar} wint!";
                ToonPgnVenster("Spel Afgelopen - PGN", $"Schaakmat! {winnaar} heeft gewonnen ({resultaat}).");
            }
            else if (_bord.IsPat())
            {
                lblStatus.ForeColor = Color.Orange;
                lblStatus.Text = "PAT (Remise)!";
                ToonPgnVenster("Remise - PGN", "Remise door pat (1/2-1/2). Er zijn geen legale zetten meer.");
            }
            else if (_bord.StaatSchaak(_bord.AanDeBeurt))
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = $"{_bord.AanDeBeurt} staat SCHAAK!";
            }
            else
            {
                lblStatus.ForeColor = Color.DarkGreen;
                lblStatus.Text = "Spel bezig";
            }
        }

        private void ToonPgnVenster(string titel, string samenvatting)
        {
            string pgn = PgnExporter.GenereerPgn(_bord);
            using (var dialoog = new PgnDialoog(titel, samenvatting, pgn))
            {
                dialoog.ShowDialog(this);
            }
        }

        private void btnPgn_Click(object sender, EventArgs e)
        {
            string resultaat = PgnExporter.BepaalResultaat(_bord);
            string samenvatting = _bord.IsSchaakmat() || _bord.IsPat()
                ? $"Partij afgelopen ({resultaat})."
                : "Huidige partij (nog bezig):";
            ToonPgnVenster("Partij PGN", samenvatting);
        }

        private void btnNieuwSpel_Click(object sender, EventArgs e)
        {
            _spelVersie++;
            _computerDenkt = false;
            _bord.ResetBord();
            _geselecteerdeRij = -1;
            _geselecteerdeKolom = -1;
            _beschikbareZetten.Clear();
            _laatsteEngineZet = null;
            lstGeschiedenis.Items.Clear();
            lblStatus.ForeColor = Color.DarkGreen;
            lblStatus.Text = "Nieuw spel gestart";
            UpdateBordWeergave();
        }

        private void btnOngedaanMaken_Click(object sender, EventArgs e)
        {
            if (_computerDenkt)
            {
                return;
            }

            // Als Wit aan de beurt is na een engine-zet, draai zowel de engine-zet als de speler-zet terug
            int aantalTerug = (_bord.AanDeBeurt == Kleur.Wit && lstGeschiedenis.Items.Count >= 2) ? 2 : 1;
            for (int i = 0; i < aantalTerug; i++)
            {
                if (_bord.MaakZetOngedaan() && lstGeschiedenis.Items.Count > 0)
                {
                    lstGeschiedenis.Items.RemoveAt(lstGeschiedenis.Items.Count - 1);
                }
            }

            _laatsteEngineZet = (_bord.LaatsteZet != null && _bord.LaatsteZet.VerplaatstStuk.Kleur == Kleur.Zwart)
                ? _bord.LaatsteZet
                : null;

            Deselecteer();
            ControleerSpelstatus();
        }
    }
}
