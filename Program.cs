using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BibliotekaFilmow
{
    public class Film   //public na potrzeby testu
    {

        public string Tytul { get; private set; }
        public string Gatunek { get; private set; }
        public int RokProdukcji { get; private set; }
        public int LiczbaWypozyczen {  get; private set; }


        public Film(string tytul, string gatunek, int rokProd, int liczbaWyp)
        {
            Tytul = tytul;
            Gatunek = gatunek;
            RokProdukcji = rokProd;
            LiczbaWypozyczen = liczbaWyp;
        }

        public void Inkrementacja()
        {
            LiczbaWypozyczen++;
        }

        public void Pokaz()
        {
            Console.WriteLine($"Tytuł: {Tytul} Gatunek: {Gatunek} Rok produkcji: {RokProdukcji} Liczba wypożyczeń: {LiczbaWypozyczen}");
        }

        public void UstawFilm(string nowyTytul, string nowyGatunek, int nowyRokProd)
        {
            Tytul = nowyTytul;
            Gatunek = nowyGatunek;
            RokProdukcji = nowyRokProd;

            Console.WriteLine("Czy zresetować licznik wypożyczeń (t/n) ?: ");
            string odp = Console.ReadLine();

            if(odp == "t") 
            {
                LiczbaWypozyczen = 0;
            }

            Console.WriteLine($"Po zmianie: {Tytul} {Gatunek} {RokProdukcji}");
        }


        // ------- Dla testów MSTest - porównywanie obiektów ---------

        public override bool Equals(object obj)
        {
            if (obj is Film other)
            {
                return Tytul == other.Tytul &&
                       Gatunek == other.Gatunek &&
                       RokProdukcji == other.RokProdukcji &&
                       LiczbaWypozyczen == other.LiczbaWypozyczen;
            }
            return false;
        }


        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (Tytul?.GetHashCode() ?? 0);
                hash = hash * 23 + (Gatunek?.GetHashCode() ?? 0);
                hash = hash * 23 + RokProdukcji.GetHashCode();
                hash = hash * 23 + LiczbaWypozyczen.GetHashCode();
                return hash;
            }
        }
        //------------------------------------------------------------------


    }


    public class WypozyczalniaFilmow    //public dla testów
    {
       List<Film> listaFilmow = new List<Film>();

        public void DodajFilm(string tytul, string gatunek, int rok, int wypozyczenia)
        {
            listaFilmow.Add(new Film(tytul, gatunek, rok, wypozyczenia));
        }


        public Film ZnajdzTytul(string szukanyTytul)
        {

            return listaFilmow.FirstOrDefault(f => f.Tytul == szukanyTytul);    //zwraca obiekt.Tytul typu Film!
        }

        public Film ZnajdzGatunek(string szukanyGatunek)
        {
            return listaFilmow.Find(f => f.Gatunek == szukanyGatunek);
        }

        public void WypozyczFilm(string wypozyczanyTytul)
        {
            var f = ZnajdzTytul(wypozyczanyTytul);

            if (f != null)
            {
                f.Pokaz();
                Console.WriteLine("Wypożyczono!");

                Console.Write($"Liczba wypożyczeń: {f.LiczbaWypozyczen} -> ");
                f.Inkrementacja();
                Console.Write($"{f.LiczbaWypozyczen}");
            }
            else
            {
                Console.WriteLine("brak filmu");
            }
        }

        public void WyszukajFilm(string szukanyFilm)
        {
            var f = ZnajdzTytul(szukanyFilm);

            if(f != null)
            {
                Console.WriteLine("\nFilm znaleziony!");
                f.Pokaz();
            }
            else
            {
                Console.WriteLine("Brak filmu");
            }
        }

        public void UsunFilm(string usuwanyFilm)
        {
            var f = ZnajdzTytul(usuwanyFilm);

            if (f != null)
            {
                Console.Write("\nFilm znaleziony. Czy na pawno chcesz usunąć (t/n) ?: ");
                
                string odp = Console.ReadLine();
                
                if (odp == "t")
                {
                    listaFilmow.Remove(f);
                    Console.WriteLine($"Film {f.Tytul} został usunięty.\n");
                }
                else
                {
                    Console.WriteLine("Nie wprowadzono zmian.");
                }
            }
            else
            {
                Console.WriteLine("Brak filmu");
            }
        }

        //---------------------------- TEST ---------------------------- 
        //Dla testu usuwania
        //Test jednostkowe nie mogą odwoływać się do metod, w których wywoływane są opercje: Console., zapisu/odczytu na dysku.
        public void Test_UsunPlik(string usuwanyFilm)
        {
            var f = ZnajdzTytul(usuwanyFilm);

            if (f != null)
            {
                listaFilmow.Remove(f);
            }
        }
        // ---

        public void PokazGatunek(string szukanyGatunek)
        {
            foreach (var film in listaFilmow)
            {
                if (film.Gatunek == szukanyGatunek)
                {
                    film.Pokaz();
                }
            }
        }


        public void SortujLiczbaWypozyczen()
        {
           listaFilmow = listaFilmow.OrderBy(f => f.LiczbaWypozyczen).ToList();
        }

        public void SortujLiczbaWypozyczenSortBabelkowe()
        {
            for (int j = 0; j < listaFilmow.Count - 1; j++)
            {
                for (int i = 0; i < listaFilmow.Count - 1 - j; i++)
                {
                    if (listaFilmow[i].LiczbaWypozyczen > listaFilmow[i + 1].LiczbaWypozyczen)
                    {
                        var temp = listaFilmow[i+1];
                        listaFilmow[i + 1] = listaFilmow[i];
                        listaFilmow[i] = temp;
                    }
                }
            }
        }

        public void SortujRokProd()
        {
            listaFilmow = listaFilmow.OrderBy(f => f.RokProdukcji).ToList();
        }

        public void SzukajOdRoku(string odRoku)
        {
            int odRokuInt = int.Parse(odRoku);

           foreach(var film in listaFilmow)
            {
                if (film.RokProdukcji > odRokuInt)
                {
                    Console.WriteLine($"{film.Tytul} {film.Gatunek} {film.RokProdukcji} {film.LiczbaWypozyczen}");
                }
            }
        }

        public void ZmienDane(string zmianaTytul)
        {
            var f = ZnajdzTytul(zmianaTytul);

            Console.Write("Przed zmianą: ");
            f.Pokaz();
            
            if (f != null)
            {
                Console.Write("Podaj nowy tytuł: ");
                string nowyTytul = Console.ReadLine();

                Console.Write("Podaj nowy gatunek: ");
                string nowyGatunek = Console.ReadLine();

                Console.Write("Podaj nowy rok produkcji: ");
                int.TryParse(Console.ReadLine(), out int nowyRokProd);

                f.UstawFilm(nowyTytul, nowyGatunek, nowyRokProd);
            }
        }

        public void ZapisDoPliku()
        {
            string path = "C:\\Users\\ar\\bazafilmow.txt";


            using (StreamWriter sw = new StreamWriter(path))
            {
                foreach(var film in listaFilmow)
                {
                    sw.WriteLine($"{film.Tytul};{film.Gatunek};{film.RokProdukcji};{film.LiczbaWypozyczen}");
                }
                //w tym miejscu plik jest jeszcze otwarty, po wyjściu z bloku plik zostaje zamknięty

                //albo
                sw.Close();

                if (File.Exists(path) && new FileInfo(path).Length > 0)
                {
                    Console.WriteLine($"Baz filmów zapisana do pliku: {path}");
                }
                else
                {
                    Console.WriteLine($"Nie udało się zapisać bazy filmów.");
                }
            }
        }

        // ---------------------------- TEST ------------- bez Console. ---------------
        public void Test_ZapisDoPliku(string path)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                foreach (var film in listaFilmow)
                {
                    sw.WriteLine($"{film.Tytul};{film.Gatunek};{film.RokProdukcji};{film.LiczbaWypozyczen}");
                }
            }
        }
        //---

        public void ZaczytajDane()
        {
            string path = "C:\\Users\\ar\\bazafilmow.txt";

            listaFilmow.Clear();

            if (File.Exists(path))
            {
                using (StreamReader sr = new StreamReader(path))
                {
                    string linia;

                    while ((linia = sr.ReadLine()) != null)
                    {
                        string[] dane = linia.Split(';');

                        string tytul = dane[0];
                        string gatunek = dane[1];
                        int rokProd = int.Parse(dane[2]);
                        int liczbaWypoz = int.Parse(dane[3]);

                        listaFilmow.Add(new Film(tytul, gatunek, rokProd, liczbaWypoz));
                    }
                }
            }
            else
            {
                Console.WriteLine("Brak pliku!");
            }
        }

        public void PokazWszystko()
        {
            foreach(var film in listaFilmow)
            {
                film.Pokaz();
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {

            WypozyczalniaFilmow wypozyczalnia = new WypozyczalniaFilmow();

            wypozyczalnia.DodajFilm("Incepcja", "sci-fi", 2010, 42);
            wypozyczalnia.DodajFilm("Forrest Gump", "dramat", 1994, 37);
            wypozyczalnia.DodajFilm("Matrix", "sci-fi", 1999, 55);
            wypozyczalnia.DodajFilm("Gladiator", "akcja", 2000, 28);
            wypozyczalnia.DodajFilm("Shrek", "komedia", 2001, 61);
            wypozyczalnia.DodajFilm("Interstellar", "sci-fi", 2014, 48);
            wypozyczalnia.DodajFilm("Pulp Fiction", "kryminał", 1994, 33);
            wypozyczalnia.DodajFilm("Avatar", "sci-fi", 2009, 52);
            wypozyczalnia.DodajFilm("Joker", "dramat", 2019, 26);
            wypozyczalnia.DodajFilm("Mad Max: Fury Road", "akcja", 2015, 39);


            while (true)
            {
                Console.WriteLine("\n------ WYPOŻYCZALNIA FILMÓW ------\n");
                Console.WriteLine("\n0 - Zaczytaj bazę z pliku i wyświetl.");
                Console.WriteLine("\n1 - Pokaż wszystkie filmy");
                Console.WriteLine("\n2 - Wyszukaj filmy po tytule");
                Console.WriteLine("\n3 - Wypożycz film");
                Console.WriteLine("\n4 - Usuń film");
                Console.WriteLine("\n5 - Pokaż film po gatunku");
                Console.WriteLine("\n6 - Sortuj po liczbie wypożyczeń (Lambda)");
                Console.WriteLine("\n7 - Sortuj po liczbie wypozyczen (Sortowanie Bąbelkowe)");
                Console.WriteLine("\n8 - Sortuj po roku produkcji");
                Console.WriteLine("\n9 - Pokaż filmy od określonego roku produkcji.");
                Console.WriteLine("\n--- EDYCJA DANYCH --- ");
                Console.WriteLine("\n10 - Zmiana danych filmu");
                Console.WriteLine("\n---OPERACJE NA PLIKACH ---");
                Console.WriteLine("\n11 - Zapis bazy filmów do pliku");

                Console.WriteLine("\n");

                Console.Write("\nWybierz opcję: ");

                string wybor = Console.ReadLine();

                if (wybor == "0")
                {
                    wypozyczalnia.ZaczytajDane();
                }

                if (wybor == "1")
                {
                    wypozyczalnia.PokazWszystko();
                }

                if(wybor == "2")
                {
                    Console.Write("\nPodaj tytuł filmu: ");

                    string szukanyTytul = Console.ReadLine();

                    wypozyczalnia.WyszukajFilm(szukanyTytul);
                }

                if (wybor == "3")
                {
                    Console.Write("Podaj tytuł fimu, który chcesz wypożyczyć: ");

                    string wypozyczanyFilm = Console.ReadLine();

                    wypozyczalnia.WypozyczFilm(wypozyczanyFilm);
                }

                if (wybor == "4")
                {
                    Console.WriteLine("Podaj tytuł filmu,który chcesz usunąć: ");

                    string usuwanyFilm = Console.ReadLine();

                    wypozyczalnia.UsunFilm(usuwanyFilm);
                }

                if (wybor == "5")
                {
                    Console.Write("Podaj gatunek filmu, po którym chcesz filtrować filmy: ");

                    string szukanyGatunek = Console.ReadLine();

                    wypozyczalnia.PokazGatunek(szukanyGatunek);
                }

                if(wybor == "6")
                {
                    wypozyczalnia.SortujLiczbaWypozyczen();

                    Console.WriteLine("Posortowano po liczbie wypożyczeń: ");

                    wypozyczalnia.PokazWszystko();
                }

                if (wybor == "7")
                {
                    wypozyczalnia.SortujLiczbaWypozyczenSortBabelkowe();

                    Console.WriteLine("Posortowane bąbelkowo po liczbie wypozyczeń: ");

                    wypozyczalnia.PokazWszystko();
                }

                if (wybor == "8")
                {
                    wypozyczalnia.SortujRokProd();

                    Console.WriteLine("Posortowano po roku produkcji: ");

                    wypozyczalnia.PokazWszystko();
                }

                if (wybor == "9")
                {
                    Console.Write("\nOd którego roku produkcji chcesz wyświetlić filmy: ");

                    string odRoku = Console.ReadLine();

                    wypozyczalnia.SzukajOdRoku(odRoku);
                }


                if(wybor == "10")
                {
                    Console.Write("Podaj tytuł, którego dane chcesz zmienić: ");
                    string tytulFilmu = Console.ReadLine();

                    wypozyczalnia.ZmienDane(tytulFilmu);  
                }


                if (wybor == "11")
                {
                    wypozyczalnia.ZapisDoPliku();

                }


                Console.WriteLine("\nCzy chcesz kontynuuować (t/n)?: ");

                string odp = Console.ReadLine();

                if (odp == "n")
                {
                    Console.WriteLine("\nKONIEC");

                    break;
                }
            }
        }
    }
}
