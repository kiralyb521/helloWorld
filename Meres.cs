using System;
using System.Globalization;

namespace idojaras
{
    internal class Meres
    {
        public string Datum { get; set; }
        public string Varos { get; set; }
        public double Homerseklet { get; set; }
        public double Csapadek { get; set; }

        public Meres(string line)
        {
            string[] adatok = line.Split(';');

            if (adatok.Length < 4)
            {
                throw new FormatException("A sor nem tartalmazza mind a 4 szükséges adatot.");
            }

            Datum = adatok[0].Trim();
            Varos = adatok[1].Trim();

            // Tizedesvessző és tizedespont kezelése is biztosítva van
            string homSzoveg = adatok[2].Trim().Replace(',', '.');
            string csapSzoveg = adatok[3].Trim().Replace(',', '.');

            if (!double.TryParse(homSzoveg, NumberStyles.Any, CultureInfo.InvariantCulture, out double hom) ||
                !double.TryParse(csapSzoveg, NumberStyles.Any, CultureInfo.InvariantCulture, out double csap))
            {
                throw new FormatException($"Érvénytelen számformátum a sorban: {line}");
            }

            Homerseklet = hom;
            Csapadek = csap;
        }

        public override string ToString()
        {
            // Fix oszlopszélesség (-15, -12, stb.), hogy ne csússzanak el az adatok
            return $"{Datum,-12} | {Varos,-16} | {Homerseklet,8:F1} °C | {Csapadek,8:F2} mm";
        }
    }
}