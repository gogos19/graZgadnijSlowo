using System.ComponentModel;
using System.Threading.Channels;
using System.Xml;

namespace ConsoleApp1
{
    public class Gra
    {
        private string wybor = string.Empty;
        private List<Slowo> slowa;
        public Gra()
        {
            slowa = Slowo.BazaSlow();
        }
        public void OdswiezBazeSlow()
        {
            slowa = Slowo.BazaSlow(slowa);
        }
        private void Zasady()
        {
            Console.WriteLine("Zasady gry:" +
                "\n1. Gra polega na odgadnięciu słowa odsłaniając pojedyncze litery." +
                "\n2. Gracz posiada 7 żyć, które traci poprzez nietrafienie litery." +
                "\n3. Po wykorzystaniu wszystkich żyć, gracz przegrywa." +
                "\n4. Istnieje możliwość wcześniejszego odgadnięcia słowa. W przypadku nieodgadnięcia słowa, gracz natychmiast przegrywa.");
        }
        private void Menu()
        {
            Console.WriteLine("\n\nMenu:" +
                "\n1. Wylosuj slowo" +
                "\n2. Pokaz Kategorie" +
                "\n3. Wyswietl zasady" +
                "\n4. Dodaj Kategorie" +
                "\n5. Dodaj Slowo" +
                "\n6. Wyjdz");
        }
        private void WyswietlKategorie(bool bezNumerkow)
        {
            Console.Clear();
            Console.WriteLine("Kategorie:");
            var wszystkieKategorie = Kategoria.WszystkieKategorie()
                .GroupBy(k => k.Nazwa, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .ToList();

            int o = 1;
            foreach (var kategoria in wszystkieKategorie)
            {
                if (bezNumerkow)
                {
                    Console.WriteLine(kategoria.Nazwa);
                }
                else
                {
                    Console.WriteLine(o + "." + kategoria.Nazwa);
                    o++;
                }
            }
        }
        private void wypiszSlowa()
        {
            Console.WriteLine("\x1b[3J");
            var wszystkieKategorie = Kategoria.WszystkieKategorie();
            foreach (var kat in wszystkieKategorie)
            {
                Console.WriteLine("Kategoria: " + kat.Nazwa);
                var lista = slowa.Where(s => s.Kategoria.Nazwa.Equals(kat.Nazwa, StringComparison.OrdinalIgnoreCase)).ToList();
                if (lista.Count == 0)
                {
                    Console.WriteLine("Brak słów w tej kategorii.\n");
                    continue;
                }
                for (int i = 0; i < lista.Count; i++)
                {
                    var slowo = lista[i];
                    Console.WriteLine($"{i + 1}. {(slowo.czyZgadniete ? slowo.Tekst : "?????")}");
                }

                Console.WriteLine();
            }
        }
        private void Graj(Slowo wylosowane)
        {
            string zgadywaneSlowo = wylosowane.Tekst;
            string kategoriaWylosowanegoSlowa = wylosowane.Kategoria.Nazwa;
            int maksZycia = 7;
            int zycia = maksZycia;

            bool czyWygrana = false;

            List<char> zgadnieteLitery = new List<char>();
            while (zycia > 0 && !czyWygrana)
            {
                Console.WriteLine("Kategoria: " + kategoriaWylosowanegoSlowa);
                foreach (char litera in zgadywaneSlowo)
                {
                    if (zgadnieteLitery.Contains(litera))
                    {
                        Console.Write(litera);
                    }
                    else
                    {
                        Console.Write("_");
                    }
                }
                Console.WriteLine("\nPozostało " + zycia + "/" + maksZycia + " prób");
                Console.WriteLine("\nZgadnij litere: ");

                string? zgaduj = Console.ReadLine();
                if (string.IsNullOrEmpty(zgaduj))
                {
                    Console.WriteLine("Podaj literę!");
                    continue;
                }
                zgaduj = zgaduj.ToUpper();
                if (zgaduj == zgadywaneSlowo)
                {
                    czyWygrana = true;
                    break;
                }
                else if (zgaduj.Length == 0 || (zgaduj.Length > 1 && zgaduj.Length < zgadywaneSlowo.Length) || zgaduj.Length > zgadywaneSlowo.Length)
                {
                    Console.WriteLine("Podaj literę!");
                    continue;
                }
                else if (zgaduj.Length == zgadywaneSlowo.Length && zgaduj != zgadywaneSlowo)
                {
                    czyWygrana = false;
                    break;
                }
                Console.Clear();
                char zgadujLitera = zgaduj[0];
                if (zgadywaneSlowo.Contains(zgadujLitera) && !zgadnieteLitery.Contains(zgadujLitera))
                {
                    Console.WriteLine("Poprawnie");
                }
                else
                {
                    Console.WriteLine("Błąd!");
                    zycia--;
                }
                zgadnieteLitery.Add(zgadujLitera);

                bool wszystkieZgadniete = true;

                foreach (char znak in zgadywaneSlowo)
                {
                    if (!zgadnieteLitery.Contains(znak))
                    {
                        wszystkieZgadniete = false;
                    }
                }
                czyWygrana = wszystkieZgadniete;
            }
            if (czyWygrana)
            {
                Console.WriteLine("Gratulacje! Odgadłeś słowo: " + zgadywaneSlowo);
                wylosowane.czyZgadniete = true;
                
            }
            else
            {
                Console.WriteLine("Niestety, nie udało się odgadnąć słowa.");
            }

        }
        public void losujSlowo(string nrKat)
        {
            if (int.TryParse(nrKat, out int numerKategorii))
            {
                var wszystkieKategorie = Kategoria.WszystkieKategorie().GroupBy(k => k.Nazwa, StringComparer.OrdinalIgnoreCase).Select(g => g.First()).ToList();

                if (numerKategorii >= 1 && numerKategorii <= wszystkieKategorie.Count)
                {
                    var wybranaKategoria = wszystkieKategorie[numerKategorii - 1];
                    var dostepneSlowa = slowa.Where(s => s.Kategoria.Nazwa.Trim().ToUpper() == wybranaKategoria.Nazwa.Trim().ToUpper() && !s.czyZgadniete).ToList();
                    if (dostepneSlowa.Count == 0)
                    {
                        Console.WriteLine("Wszystkie słowa z tej kategorii zostały już odgadnięte");
                    }
                    else
                    {
                        Random rand = new Random();
                        Slowo wylosowane = dostepneSlowa[rand.Next(dostepneSlowa.Count)];
                        Graj(wylosowane);
                    }
                }
                else
                {
                    Console.WriteLine("Nieprawidłowy numer kategorii.");
                }
            }
            else
            {
                Console.WriteLine("Podaj poprawny numer kategorii (liczbę).");
            }
        }
        public void dodajKategorie()
        {
            Console.Write("Podaj nazwę nowej kategorii: ");
            string? nazwaKategorii = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nazwaKategorii))
            {
                Console.WriteLine("Nazwa kategorii nie może być pusta.");
                return;
            }
            var kategorie = Kategoria.WszystkieKategorie();
            if (kategorie.Any(k => k.Nazwa.Equals(nazwaKategorii, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Kategoria o takiej nazwie już istnieje.");
                return;
            }
            using (StreamWriter sw = File.AppendText("kategorie.txt"))
            {
                sw.WriteLine(nazwaKategorii);
            }
            Console.WriteLine("Kategoria dodana pomyślnie.");
            OdswiezBazeSlow();
        }
        public void dodajSlowo()
        {
            Console.Write("Podaj nowe słowo: ");
            string? noweSlowoInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(noweSlowoInput))
            {
                Console.WriteLine("Słowo nie może być puste.");
                return;
            }
            string noweSlowo = noweSlowoInput.Trim().ToUpper();
            WyswietlKategorie(true);
            Console.Write("\nPodaj kategorię dla nowego słowa: ");
            string? nazwaKategoriiInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nazwaKategoriiInput))
            {
                Console.WriteLine("Nazwa kategorii nie może być pusta.");
                return;
            }
            string nazwaKategorii = nazwaKategoriiInput.Trim().ToUpper();
            var kategoria = Kategoria.Znajdz(nazwaKategorii);
            if (kategoria == null)
            {
                Console.WriteLine("Nie znaleziono kategorii o podanej nazwie.");
                return;
            }
            using (StreamWriter sw = File.AppendText("slowa.txt")) {
                sw.WriteLine($"{noweSlowo};{nazwaKategorii}");
            }
            Console.WriteLine("Słowo dodane pomyślnie.");
            OdswiezBazeSlow();
        }
        public void Start()
        {
            Console.WriteLine("Gra zgadnij słowo");
            Zasady();
            while (wybor != "6")
            {
                Menu();
                Console.Write("Wybierz opcję menu: ");
                var input = Console.ReadLine();
                wybor = input ?? string.Empty;
                if (wybor == "2")
                {
                    wypiszSlowa();
                }
                else if (wybor == "3")
                {
                    Console.Clear();
                    Zasady();
                }
                else if (wybor == "1")
                {
                    Console.Clear();
                    Console.WriteLine("Wybierz kategorie, z ktorej zostanie wylosowane slowo:");
                    WyswietlKategorie(false);
                    Console.Write("Podaj nr kategorii: ");
                    string? kategoriaWybor = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(kategoriaWybor))
                    {
                        Console.WriteLine("Nie podano numeru kategorii.");
                        continue;
                    }
                    losujSlowo(kategoriaWybor);
                }
                else if (wybor == "4")
                {
                    Console.Clear();
                    dodajKategorie();
                }
                else if (wybor == "5")
                {
                    Console.Clear();
                    dodajSlowo();
                }
            }
        }
    }
}