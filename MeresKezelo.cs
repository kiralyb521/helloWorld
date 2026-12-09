using System;
using System.Collections.Generic;

namespace idojaras
{
    internal class MeresKezelo
    {
        public static void OsszesMeresiAdatKi(List<Meres> meresiAdatok)
        {
            if (meresiAdatok.Count == 0)
            {
                Console.WriteLine("Nincs megjeleníthető mérési adat.");
                return;
            }

            Console.WriteLine($"{"Dátum",-12} | {"Város",-16} | {"Hőmérséklet",11} | {"Csapadék",11}");
            Console.WriteLine(new string('-', 60));

            foreach (Meres meres in meresiAdatok)
            {
                Console.WriteLine(meres.ToString());
            }
        }

        public static int FagyosNapok(List<Meres> meresiAdatok)
        {
            int napokSzama = 0;
            foreach (Meres meres in meresiAdatok)
            {
                if (meres.Homerseklet < 0)
                {
                    napokSzama++;
                }
            }
            return napokSzama;
        }

        public static void Kereses(List<Meres> meresiAdatok)
        {
            Console.Write("Add meg a keresendő város nevét: ");
            string keresettVaros = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(keresettVaros))
            {
                Console.WriteLine("Nem adtál meg városnevet!");
                return;
            }

            bool vanTalalat = false;
            Console.WriteLine();

            foreach (Meres meres in meresiAdatok)
            {
                // Kis- és nagybetűktől független összehasonlítás
                if (meres.Varos.Equals(keresettVaros, StringComparison.OrdinalIgnoreCase))
                {
                    if (!vanTalalat)
                    {
                        Console.WriteLine($"{"Dátum",-12} | {"Város",-16} | {"Hőmérséklet",11} | {"Csapadék",11}");
                        Console.WriteLine(new string('-', 60));
                        vanTalalat = true;
                    }
                    Console.WriteLine(meres.ToString());
                }
            }

            if (!vanTalalat)
            {
                Console.WriteLine($"Nincs találat a következő városra: {keresettVaros}");
            }
        }
    }
}