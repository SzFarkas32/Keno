using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace KENO
{
    class Program
    {
        static int Szorzo(NapiKeno keno, List<int> tippek)
        {
            Dictionary<string, int> nyeroParok = new Dictionary<string, int>()
            {
                {"10-10",1000000}, {"10-9",8000}, {"10-8",350}, {"10-7",30}, {"10-6",3}, {"10-5",1}, {"10-0",2},
                {"9-9",100000}, {"9-8",1200}, {"9-7",100}, {"9-6",12}, {"9-5",3}, {"9-0",1},
                {"8-8",20000}, {"8-7",350}, {"8-6",25}, {"8-5",5}, {"8-0",1},
                {"7-7",5000}, {"7-6",60}, {"7-5",6}, {"7-4",1}, {"7-0",1},
                {"6-6",500}, {"6-5",20}, {"6-4",3}, {"6-0",1},
                {"5-5",200}, {"5-4",10}, {"5-3",2},
                {"4-4",100}, {"4-3",2},
                {"3-3",15}, {"3-2",1},
                {"2-2",6},
                {"1-1",2}
            };
            int jatekTipus = tippek.Count;
            int talalatokSzama = keno.TalalatSzam(tippek);
            string kulcs = jatekTipus + "-" + talalatokSzama;

            return nyeroParok.ContainsKey(kulcs) ? nyeroParok[kulcs] : 0;
        }

        static void Main(string[] args)
        {
            string fajlNev = "Huzasok.csv";
            if (!File.Exists(fajlNev))
                fajlNev = "johuzasok.csv";

            List<NapiKeno> huzasok = new List<NapiKeno>();
            string[] sorok = File.ReadAllLines(fajlNev, System.Text.Encoding.UTF8);

            for (int i = 1; i < sorok.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(sorok[i]))
                    huzasok.Add(new NapiKeno(sorok[i]));
            }

            Console.WriteLine("6. feladat: Allomany beolvasasa sikeres!");

            int hibas = huzasok.Count(h => !h.Helyes);
            Console.WriteLine("7. feladat: Hibas sorok szama:" + hibas);

            List<NapiKeno> hibatlan = huzasok.Where(h => h.Helyes).ToList();

            Console.WriteLine("9. feladat: Nyeremeny szamitasa");

            List<int> tippek = null;
            while (true)
            {
                Console.Write("Kerem a tippjet! Vesszővel elvalasztva sorolja fel a szamokat:");
                string szamok = Console.ReadLine();
                string[] reszek = szamok.Split(',');
                bool ervenyes = true;
                List<int> ujTippek = new List<int>();
                foreach (string r in reszek)
                {
                    if (int.TryParse(r.Trim(), out int sz))
                    {
                        ujTippek.Add(sz);
                    }
                        
                    else 
                    { 
                        ervenyes = false; break; 
                    }
                }
                if (!ervenyes || ujTippek.Count < 1 || ujTippek.Count > 10)
                {
                    Console.WriteLine("A játéktípus 1..10 lehet!");
                    continue;
                }
                tippek = ujTippek;
                break;
            }

            int fogadas = 0;
            while (true)
            {
                Console.Write("Kérem a fogadási összeget! :");
                string szamok = Console.ReadLine();
                if (!int.TryParse(szamok, out fogadas) || fogadas < 200 || fogadas > 1000 || fogadas % 200 != 0)
                {
                    Console.WriteLine("Hibás összeg!");
                    continue;
                }
                break;
            }

            int tet = fogadas / 200;
            NapiKeno utolso = hibatlan.OrderByDescending(h => h.HuzasDatum).First();
            int szorzo = Szorzo(utolso, tippek);
            if (szorzo == 0)
                Console.WriteLine("Sajnos nem nyert!");
            else
                Console.WriteLine("Nyereménye:" + (szorzo * fogadas));

            Console.WriteLine("10. feladat:");
            List<int> tippek10 = new List<int> { 17, 28, 32, 44, 54, 63, 72, 75 };
            int tet10 = 4;
            int ar10 = 200 * tet10;
            Console.WriteLine("8-as játek 2020-ban, tét:4X [17,28,32,44,54,63,72,75]");

            var huzasok2020 = hibatlan
                .Where(h => h.Ev == 2020)
                .OrderByDescending(h => h.HuzasDatum)
                .ToList();

            int osszesColt = 0;
            int osszesNyert = 0;

            foreach (NapiKeno nk in huzasok2020)
            {
                osszesColt += ar10;
                int sz = Szorzo(nk, tippek10);
                if (sz > 0)
                {
                    int nyeremeny = sz * ar10;
                    osszesNyert += nyeremeny;
                    Console.WriteLine(nk.HuzasDatum + " - " + nyeremeny);
                }
            }

            Console.WriteLine("Összesen " + osszesColt + " Ft-ot költött Kenóra");
            Console.WriteLine("Összesen " + osszesNyert + " Ft-ot nyert");
        }
    }
}
