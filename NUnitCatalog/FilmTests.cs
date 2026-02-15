using NUnit.Framework;
using Catalog.Data.Models;
using System.Linq;

namespace NUnitCatalog
{
    [TestFixture]
    public class FilmTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Film_Constructor_InitializesFilmActorsCollection()
        {
            var film = new Film();

            Assert.That(film.FilmActors, Is.Not.Null);
            Assert.That(film.FilmActors, Is.Empty);
        }

        [Test]
        public void Film_Constructor_InitializesFilmGenresCollection()
        {
            var film = new Film();

            Assert.That(film.FilmGenres, Is.Not.Null);
            Assert.That(film.FilmGenres, Is.Empty);
        }

        [Test]
        public void Film_Id_CanBeSetAndRetrieved()
        {
            var film = new Film();
            var expectedId = 1;

            film.Id = expectedId;

            Assert.That(film.Id, Is.EqualTo(expectedId));
        }

        [Test]
        public void Film_Title_CanBeSetAndRetrieved()
        {
            var film = new Film();
            var expectedTitle = "The Shawshank Redemption";

            film.Title = expectedTitle;

            Assert.That(film.Title, Is.EqualTo(expectedTitle));
        }

        [Test]
        public void Film_Title_CanBeNull()
        {
            var film = new Film();

            film.Title = null;

            Assert.That(film.Title, Is.Null);
        }

        [Test]
        public void Film_Year_CanBeSetAndRetrieved()
        {
            var film = new Film();
            var expectedYear = 1994;

            film.Year = expectedYear;

            Assert.That(film.Year, Is.EqualTo(expectedYear));
        }

        [Test]
        public void Film_Year_CanBeNull()
        {
            var film = new Film();

            film.Year = null;

            Assert.That(film.Year, Is.Null);
        }

        [Test]
        public void Film_Director_CanBeSetAndRetrieved()
        {
            var film = new Film();
            var expectedDirector = "Frank Darabont";

            film.Director = expectedDirector;

            Assert.That(film.Director, Is.EqualTo(expectedDirector));
        }

        [Test]
        public void Film_Director_CanBeNull()
        {
            var film = new Film();

            film.Director = null;

            Assert.That(film.Director, Is.Null);
        }

        [Test]
        public void Film_Description_CanBeSetAndRetrieved()
        {
            var film = new Film();
            var expectedDescription = "Two imprisoned men bond over years";

            film.Description = expectedDescription;

            Assert.That(film.Description, Is.EqualTo(expectedDescription));
        }

        [Test]
        public void Film_Description_CanBeNull()
        {
            var film = new Film();

            film.Description = null;

            Assert.That(film.Description, Is.Null);
        }

        [Test]
        public void Film_Rating_CanBeSetAndRetrieved()
        {
            var film = new Film();
            var expectedRating = 9;

            film.Rating = expectedRating;

            Assert.That(film.Rating, Is.EqualTo(expectedRating));
        }

        [Test]
        public void Film_Rating_CanBeNull()
        {
            var film = new Film();

            film.Rating = null;

            Assert.That(film.Rating, Is.Null);
        }

        [Test]
        public void Film_FilmActors_CanAddItems()
        {
            var film = new Film();
            var filmActor = new FilmActor { Id = 1, FilmId = 1, ActorId = 1 };

            film.FilmActors.Add(filmActor);

            Assert.That(film.FilmActors.Count, Is.EqualTo(1));
            Assert.That(film.FilmActors.First(), Is.EqualTo(filmActor));
        }

        [Test]
        public void Film_FilmGenres_CanAddItems()
        {
            var film = new Film();
            var filmGenre = new FilmGenre { Id = 1, FilmId = 1, GenreId = 1 };

            film.FilmGenres.Add(filmGenre);

            Assert.That(film.FilmGenres.Count, Is.EqualTo(1));
            Assert.That(film.FilmGenres.First(), Is.EqualTo(filmGenre));
        }

        [Test]
        public void Film_AllProperties_CanBeSetTogether()
        {
            var film = new Film
            {
                Id = 1,
                Title = "The Godfather",
                Year = 1972,
                Director = "Francis Ford Coppola",
                Description = "The aging patriarch of an organized crime dynasty",
                Rating = 10
            };

            Assert.That(film.Id, Is.EqualTo(1));
            Assert.That(film.Title, Is.EqualTo("The Godfather"));
            Assert.That(film.Year, Is.EqualTo(1972));
            Assert.That(film.Director, Is.EqualTo("Francis Ford Coppola"));
            Assert.That(film.Description, Is.EqualTo("The aging patriarch of an organized crime dynasty"));
            Assert.That(film.Rating, Is.EqualTo(10));
            Assert.That(film.FilmActors, Is.Not.Null);
            Assert.That(film.FilmGenres, Is.Not.Null);
        }
    }
}