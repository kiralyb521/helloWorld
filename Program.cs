using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace idojaras
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ékezetes karakterek helyes megjelenítése a konzolon
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            string filenev = "idojaras.csv";
            string homeDir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string filepath = Path.Combine(homeDir, filenev);

            if (!File.Exists(filepath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Hiba: A megadott fájl nem létezik: {filepath}");
                Console.WriteLine($"A program nem működik a {filenev} nélkül.");
                Console.ResetColor();
                Console.WriteLine("Nyomj Entert a kilépéshez...");
                Console.ReadLine();
                return;
            }

            List<Meres> meresiAdatok = new List<Meres>();

            try
            {
                string[] idojarasAdatok = File.ReadAllLines(filepath, Encoding.UTF8);

                foreach (string line in idojarasAdatok.Skip(1))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    try
                    {
                        meresiAdatok.Add(new Meres(line));
                    }
                    catch (FormatException ex)
                    {
                        // Ha egy sor hibás a CSV-ben, nem omlik össze a program, csak jelzi és átugorja
                        Console.WriteLine($"Figyelmeztetés (hibás sor kihagyva): {ex.Message}");
                    }
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Fájlbeolvasási hiba (lehet, hogy meg van nyitva Excelben?): {ex.Message}");
                Console.ReadLine();
                return;
            }

            int menupont = -1;

            do
            {
                Console.Clear();
                Console.WriteLine("=== IDŐJÁRÁS MÉRÉSEK ELEMZÉSE ===");
                Console.WriteLine("1 - Összes mérés kiírása");
                Console.WriteLine("2 - Fagyos mérések megszámlálása (< 0 °C)");
                Console.WriteLine("3 - Keresés városnév alapján");
                Console.WriteLine("0 - Kilépés");
                Console.Write("\nVálassz egy menüpontot: ");

                string bemenet = Console.ReadLine();

                // Kivételkezelés: ha nem számot ír be a felhasználó
                if (!int.TryParse(bemenet, out menupont))
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Hibás bevitel! Kérlek, csak a felsorolt számok közül válassz.");
                    Console.ResetColor();
                    VisszaAMenube();
                    menupont = -1; // Ne lépjen ki véletlenül (mert a TryParse 0-t ad vissza hiba esetén)
                    continue;
                }

                Console.Clear();

                switch (menupont)
                {
                    case 0:
                        break;

                    case 1:
                        MeresKezelo.OsszesMeresiAdatKi(meresiAdatok);
                        VisszaAMenube();
                        break;

                    case 2:
                        int fagyosDb = MeresKezelo.FagyosNapok(meresiAdatok);
                        Console.WriteLine($"A fagyos mérések (< 0 °C) száma összesen: {fagyosDb} db");
                        VisszaAMenube();
                        break;

                    case 3:
                        MeresKezelo.Kereses(meresiAdatok);
                        VisszaAMenube();
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Nincs ilyen menüpont! (0, 1, 2 vagy 3 választható)");
                        Console.ResetColor();
                        VisszaAMenube();
                        break;
                }
            }
            while (menupont != 0);

            Console.WriteLine("Kilépés, program bezárása...");
        }

        // Segédmetódus, hogy ne kelljen mindenhol ismételni a várakoztatást
        private static void VisszaAMenube()
        {
            Console.WriteLine("\nNyomj Entert a menübe való visszatéréshez...");
            Console.ReadLine();
        }
    }
}