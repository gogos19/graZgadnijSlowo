using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ConsoleApp1
{
    public class Kategoria
    {
        public string Nazwa;

        public Kategoria(string nazwa)
        {
            Nazwa = nazwa.ToUpper();
        }

        public static Kategoria? Znajdz(string nazwa)
        {
            return WszystkieKategorie().FirstOrDefault(k => k.Nazwa == nazwa);
        }

        public static List<Kategoria> WszystkieKategorie()
        {
            var kategorie = new List<Kategoria>();
            string sciezka = "kategorie.txt";

            foreach (var linia in File.ReadLines(sciezka))
            {
                string nazwa = linia.Trim().ToUpper();
                if (string.IsNullOrWhiteSpace(nazwa))
                    continue;

                kategorie.Add(new Kategoria(nazwa));
            }

            return kategorie;
        }
    }
}
