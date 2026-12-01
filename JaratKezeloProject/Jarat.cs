using System;
using System.Collections.Generic;
using System.Text;

namespace JaratKezeloProject
{
    internal class Jarat
    {
        string JaratSzam;
        string HonnanRepter;
        string HovaRepter;
        DateTime Indulas;
        int Keses;

        public Jarat(string jaratSzam, string honnanRepter, string hovaRepter, DateTime indulas, int keses)
        {
            JaratSzam = jaratSzam;
            HonnanRepter = honnanRepter;
            HovaRepter = hovaRepter;
            Indulas = indulas;
            Keses = keses;
        }

        public string JaratSzam1 { get => JaratSzam; set => JaratSzam = value; }
        public string HonnanRepter1 { get => HonnanRepter; set => HonnanRepter = value; }
        public string HovaRepter1 { get => HovaRepter; set => HovaRepter = value; }
        public DateTime Indulas1 { get => Indulas; set => Indulas = value; }
        public int Keses1 { get => Keses; set => Keses = value; }
    }
}
