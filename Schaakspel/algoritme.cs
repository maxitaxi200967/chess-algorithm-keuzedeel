using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace Schaakspel
{
    public static class algoritme
    {        

        public static Zet KiesZet(SchaakBord bord)
        {

            List<Zet> mogelijkeZetten = bord.GeefLegaleZetten();
            if (mogelijkeZetten.Count == 0)
            {
                return null;
            }

            Zet besteZet = mogelijkeZetten[0];
            int besteScore = int.MaxValue;
            int alpha = int.MinValue;
            int beta = int.MaxValue;
            int zoekDiepte = 5;

            foreach (Zet zet in mogelijkeZetten)
            {
                bord.DoeZet(zet);
                // Na de zet van Zwart is Wit aan de beurt, dus isMaximizing = true:
                int eval = minimax(bord, zoekDiepte - 1, alpha, beta, true);
                bord.MaakZetOngedaan();
                // Zwart zoekt de laagste score:
                if (eval < besteScore)
                {
                    besteScore = eval;
                    besteZet = zet;
                }
                beta = Math.Min(beta, eval);
            }
            return besteZet;
        }
        

        public static int minimax(SchaakBord bord, int diepte, int alpha, int beta, bool isMaximizing)
        {
            if (diepte == 0)
            {
                return bord.Evalueer();
            }

            if (isMaximizing)
            {
                var maxEval = int.MinValue;
                foreach (Zet zet in bord.GeefLegaleZetten())
                {
                    bord.DoeZet(zet);
                    int eval = minimax(bord, diepte - 1, alpha, beta, false);
                    bord.MaakZetOngedaan();
                    maxEval = Math.Max(maxEval, eval);
                    alpha = Math.Max(alpha, eval);
                    if (beta <= alpha)
                    {
                        break;
                    }
                }
                return maxEval;
            }
            else
            {
                var minEval = int.MaxValue;
                foreach (Zet zet in bord.GeefLegaleZetten())
                {
                    bord.DoeZet(zet);
                    int eval = minimax(bord, diepte - 1, alpha, beta, true);
                    bord.MaakZetOngedaan();
                    minEval = Math.Min(minEval, eval);
                    beta = Math.Min(beta, eval);
                    if (beta <= alpha)
                    {
                        break;
                    }
                }
                return minEval;

            }

        }
    }
}