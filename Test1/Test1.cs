using BibliotekaFilmow;
using FluentAssertions;

namespace Test1
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {

            WypozyczalniaFilmow wypozyczalnia = new WypozyczalniaFilmow();

            //Arrange
            wypozyczalnia.DodajFilm("Matrix", "sci-fi", 1999, 55);
            wypozyczalnia.DodajFilm("JakiśFilm", "sci-fi", 2026, 5);
            
            //Act
            wypozyczalnia.Test_UsunPlik("Matrix");
            var film = wypozyczalnia.ZnajdzTytul("Matrix"); //zwraca null bo film usunięty
            var film2 = wypozyczalnia.ZnajdzTytul("JakiśFilm"); //zwraca objekt ("JakiśFilm","sci-fi",2026,5) typu Film

            Film wartoscOczekiwanaObj = null;

            string wartoscOczekiwanaStr = "JakiśFilm";

            
            //Assert

            //test porównania obiektów
            Assert.AreEqual(film, wartoscOczekiwanaObj);

            //test sprawdzenia czy obiekt jest null
            Assert.IsNull(film);

            //test czy obiekt !null
            Assert.IsNotNull(film2);

            //test czy tytuł = wartość oczekiwana
            Assert.AreEqual(wartoscOczekiwanaStr, film2.Tytul);



            //FluentAssertions

            //Przy porównywaniu obiektów łatwiejszym rozwiązaniem jest FluentAssertions
            film.Should().BeEquivalentTo(wartoscOczekiwanaObj); //nie stosowany do porównywania wartości null ale technicznie działa
            film.Should().BeNull();
            film2.Should().NotBeNull();
            film2.Tytul.Should().Be("JakiśFilm");



            //UWAGA!

            //Aby porównać obiekty poprzez Assert.AreEqual(object1,object2), trzeba dodać do class Film wpis:
            /*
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
            */

        }

    }
}