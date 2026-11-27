using System;
using System.Collections.Generic;
using System.Text;

namespace Schaakspel
{
    public static class PgnExporter
    {
        public static string GenereerPgn(SchaakBord bord, DateTime? datum = null)
        {
            if (bord == null) throw new ArgumentNullException(nameof(bord));

            string resultaat = BepaalResultaat(bord);
            DateTime gebruikteDatum = datum ?? DateTime.Now;

            var sb = new StringBuilder();
            sb.AppendLine("[Event \"Schaakspel\"]");
            sb.AppendLine("[Site \"Lokaal\"]");
            sb.AppendLine($"[Date \"{gebruikteDatum:yyyy.MM.dd}\"]");
            sb.AppendLine("[Round \"1\"]");
            sb.AppendLine("[White \"Speler\"]");
            sb.AppendLine("[Black \"Engine\"]");
            sb.AppendLine($"[Result \"{resultaat}\"]");
            sb.AppendLine();

            List<Zet> zetten = bord.GeefZetGeschiedenis();
            SchaakBord simulatie = new SchaakBord();
            var tokens = new List<string>();

            for (int i = 0; i < zetten.Count; i++)
            {
                string san = ZetNaarSan(simulatie, zetten[i]);
                if (i % 2 == 0)
                {
                    tokens.Add($"{(i / 2) + 1}.");
                }
                tokens.Add(san);
            }

            tokens.Add(resultaat);

            int regelLengte = 0;
            foreach (string token in tokens)
            {
                if (regelLengte == 0)
                {
                    sb.Append(token);
                    regelLengte = token.Length;
                }
                else if (regelLengte + 1 + token.Length > 79)
                {
                    sb.AppendLine();
                    sb.Append(token);
                    regelLengte = token.Length;
                }
                else
                {
                    sb.Append(' ');
                    sb.Append(token);
                    regelLengte += 1 + token.Length;
                }
            }

            sb.AppendLine();
            return sb.ToString();
        }

        public static string BepaalResultaat(SchaakBord bord)
        {
            if (bord.IsSchaakmat())
            {
                return (bord.AanDeBeurt == Kleur.Wit) ? "0-1" : "1-0";
            }
            if (bord.IsPat())
            {
                return "1/2-1/2";
            }
            return "*";
        }

        private static string ZetNaarSan(SchaakBord bord, Zet zet)
        {
            List<Zet> legaleZetten = bord.GeefLegaleZetten();
            var san = new StringBuilder();

            if (zet.IsRokade)
            {
                san.Append(zet.NaarKolom > zet.VanKolom ? "O-O" : "O-O-O");
            }
            else if (zet.VerplaatstStuk.Type == StukType.Pion)
            {
                string doel = VeldNaam(zet.NaarRij, zet.NaarKolom);
                if (zet.GeslagenStuk != null || zet.IsEnPassant)
                {
                    san.Append((char)('a' + zet.VanKolom));
                    san.Append('x');
                }
                san.Append(doel);

                if (zet.IsPromotie)
                {
                    san.Append("=Q");
                }
            }
            else
            {
                san.Append(StukLetter(zet.VerplaatstStuk.Type));

                if (zet.VerplaatstStuk.Type != StukType.Koning)
                {
                    List<Zet> dubbel = legaleZetten.FindAll(z =>
                        z.VerplaatstStuk.Type == zet.VerplaatstStuk.Type &&
                        z.NaarRij == zet.NaarRij &&
                        z.NaarKolom == zet.NaarKolom &&
                        (z.VanRij != zet.VanRij || z.VanKolom != zet.VanKolom));

                    if (dubbel.Count > 0)
                    {
                        bool zelfdeKolom = dubbel.Exists(z => z.VanKolom == zet.VanKolom);
                        bool zelfdeRij = dubbel.Exists(z => z.VanRij == zet.VanRij);

                        if (!zelfdeKolom)
                        {
                            san.Append((char)('a' + zet.VanKolom));
                        }
                        else if (!zelfdeRij)
                        {
                            san.Append(8 - zet.VanRij);
                        }
                        else
                        {
                            san.Append((char)('a' + zet.VanKolom));
                            san.Append(8 - zet.VanRij);
                        }
                    }
                }

                if (zet.GeslagenStuk != null)
                {
                    san.Append('x');
                }

                san.Append(VeldNaam(zet.NaarRij, zet.NaarKolom));
            }

            bord.DoeZet(zet);

            if (bord.IsSchaakmat())
            {
                san.Append('#');
            }
            else if (bord.StaatSchaak(bord.AanDeBeurt))
            {
                san.Append('+');
            }

            return san.ToString();
        }

        private static string VeldNaam(int rij, int kolom)
        {
            return $"{(char)('a' + kolom)}{8 - rij}";
        }

        private static string StukLetter(StukType type)
        {
            switch (type)
            {
                case StukType.Paard: return "N";
                case StukType.Loper: return "B";
                case StukType.Toren: return "R";
                case StukType.Dame: return "Q";
                case StukType.Koning: return "K";
                default: return "";
            }
        }
    }
}

