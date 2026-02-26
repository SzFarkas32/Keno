using System;
using System.Collections.Generic;
using System.Linq;

namespace KenoGUI
{
    public class NapiKeno
    {
        public int Ev { get; private set; }
        public int Het { get; private set; }
        public int Nap { get; private set; }
        public string HuzasDatum { get; private set; }
        public List<int> HuzottSzamok { get; private set; }

        public NapiKeno(string sor)
        {
            HuzottSzamok = new List<int>();
            string[] reszek = sor.Split(';');
            if (reszek.Length < 5) return;

            Ev = int.Parse(reszek[0]);
            Het = int.Parse(reszek[1]);
            Nap = int.Parse(reszek[2]);
            HuzasDatum = reszek[3];

            for (int i = 4; i < reszek.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(reszek[i]) && int.TryParse(reszek[i].Trim(), out int szam))
                    HuzottSzamok.Add(szam);
            }
        }

        public int TalalatSzam(List<int> tippek)
        {
            int db = 0;
            foreach (int t in tippek)
                if (HuzottSzamok.Contains(t)) db++;
            return db;
        }

        public bool Helyes
        {
            get
            {
                if (HuzottSzamok.Count != 20) return false;
                return HuzottSzamok.Distinct().Count() == 20;
            }
        }
    }
}
