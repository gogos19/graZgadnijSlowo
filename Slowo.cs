using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1 { 
    public class Slowo { 
        public string Tekst { get; set; } 
        public Kategoria Kategoria { get; set; } 
        public bool czyZgadniete { get; set; }
        public Slowo(string tekst,Kategoria kategoria,bool czyZgadniete) {
            Tekst = tekst; 
            Kategoria = kategoria; 
            this.czyZgadniete = czyZgadniete; 
        }
        public static List<Slowo> BazaSlow(List<Slowo>? istniejaceSlowa = null)
        {
            string sciezka = "slowa.txt";
            var slowa = istniejaceSlowa ?? new List<Slowo>();
            var noweSlowa = new List<Slowo>();

            foreach (var linia in File.ReadLines(sciezka))
            {
                if (string.IsNullOrWhiteSpace(linia)) continue;

                var czesci = linia.Split(';');
                string slowoTxt = czesci[0].Trim().ToUpper();
                string nazwaKategorii = czesci[1].Trim().ToUpper();

                var kategoria = Kategoria.Znajdz(nazwaKategorii);
                if (kategoria == null) continue;

                var istniejace = slowa.FirstOrDefault(s => s.Tekst == slowoTxt);
                if (istniejace != null)
                {
                    noweSlowa.Add(istniejace);
                }
                else
                {
                    noweSlowa.Add(new Slowo(slowoTxt, kategoria, false));
                }
            }

            return noweSlowa;
        }
    } 
}