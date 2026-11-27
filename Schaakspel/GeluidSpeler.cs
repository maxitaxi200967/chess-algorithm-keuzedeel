using System;
using System.IO;
using System.Media;

namespace Schaakspel
{
    public static class GeluidSpeler
    {
        private const int SampleRate = 22050;

        private static readonly SoundPlayer _zetSpeler = MaakSpeler(GenereerKlikWav(0.075, 210, 620, 0.55));
        private static readonly SoundPlayer _slagSpeler = MaakSpeler(GenereerKlikWav(0.095, 160, 920, 0.75));
        private static readonly SoundPlayer _rokadeSpeler = MaakSpeler(GenereerDubbeleKlikWav());
        private static readonly SoundPlayer _schaakSpeler = MaakSpeler(GenereerSchaakWav());

        public static void SpeelEngineZetGeluid(Zet zet, bool isSchaak)
        {
            try
            {
                if (isSchaak)
                {
                    _schaakSpeler?.Play();
                }
                else if (zet != null && zet.IsRokade)
                {
                    _rokadeSpeler?.Play();
                }
                else if (zet != null && zet.GeslagenStuk != null)
                {
                    _slagSpeler?.Play();
                }
                else
                {
                    _zetSpeler?.Play();
                }
            }
            catch
            {
                // Negeer audiofouten op systemen zonder geluidsapparaat
            }
        }

        private static SoundPlayer MaakSpeler(byte[] wavBytes)
        {
            try
            {
                var stream = new MemoryStream(wavBytes, writable: false);
                var speler = new SoundPlayer(stream);
                speler.Load();
                return speler;
            }
            catch
            {
                return null;
            }
        }

        private static byte[] GenereerKlikWav(double duurSec, double lageFreq, double hogeFreq, double volume)
        {
            int aantalSamples = (int)(SampleRate * duurSec);
            short[] samples = new short[aantalSamples];
            VulKlikSamples(samples, 0, aantalSamples, lageFreq, hogeFreq, volume);
            return BouwWavBytes(samples);
        }

        private static byte[] GenereerDubbeleKlikWav()
        {
            int duur1 = (int)(SampleRate * 0.065);
            int pauze = (int)(SampleRate * 0.055);
            int duur2 = (int)(SampleRate * 0.070);
            short[] samples = new short[duur1 + pauze + duur2];

            VulKlikSamples(samples, 0, duur1, 200, 620, 0.55);
            VulKlikSamples(samples, duur1 + pauze, duur2, 230, 680, 0.55);
            return BouwWavBytes(samples);
        }

        private static byte[] GenereerSchaakWav()
        {
            int aantalSamples = (int)(SampleRate * 0.16);
            short[] samples = new short[aantalSamples];
            for (int i = 0; i < aantalSamples; i++)
            {
                double t = (double)i / SampleRate;
                double env = Math.Exp(-t * 22.0);
                double toon = 0.65 * Math.Sin(2.0 * Math.PI * 587.33 * t)
                            + 0.35 * Math.Sin(2.0 * Math.PI * 880.0 * t);
                double klik = t < 0.025 ? Math.Exp(-t * 140.0) * Math.Sin(2.0 * Math.PI * 240.0 * t) : 0.0;
                double waarde = (toon * env * 0.45) + (klik * 0.35);
                samples[i] = ClampSample(waarde);
            }
            return BouwWavBytes(samples);
        }

        private static void VulKlikSamples(short[] doel, int offset, int lengte, double lageFreq, double hogeFreq, double volume)
        {
            for (int i = 0; i < lengte; i++)
            {
                double t = (double)i / SampleRate;
                double envLaag = Math.Exp(-t * 55.0);
                double envHoog = Math.Exp(-t * 160.0);
                double golf = 0.65 * Math.Sin(2.0 * Math.PI * lageFreq * t) * envLaag
                            + 0.35 * Math.Sin(2.0 * Math.PI * hogeFreq * t) * envHoog;
                doel[offset + i] = ClampSample(golf * volume);
            }
        }

        private static short ClampSample(double waarde)
        {
            int s = (int)(waarde * short.MaxValue);
            if (s > short.MaxValue) return short.MaxValue;
            if (s < short.MinValue) return short.MinValue;
            return (short)s;
        }

        private static byte[] BouwWavBytes(short[] samples)
        {
            int dataBytes = samples.Length * 2;
            using (var ms = new MemoryStream(44 + dataBytes))
            using (var bw = new BinaryWriter(ms))
            {
                bw.Write(new[] { 'R', 'I', 'F', 'F' });
                bw.Write(36 + dataBytes);
                bw.Write(new[] { 'W', 'A', 'V', 'E' });
                bw.Write(new[] { 'f', 'm', 't', ' ' });
                bw.Write(16);
                bw.Write((short)1); // PCM
                bw.Write((short)1); // Mono
                bw.Write(SampleRate);
                bw.Write(SampleRate * 2);
                bw.Write((short)2);
                bw.Write((short)16);
                bw.Write(new[] { 'd', 'a', 't', 'a' });
                bw.Write(dataBytes);
                for (int i = 0; i < samples.Length; i++)
                {
                    bw.Write(samples[i]);
                }
                return ms.ToArray();
            }
        }
    }
}

