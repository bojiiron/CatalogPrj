using NUnit.Framework;
using Catalog.Data.Models;
using System.Linq;

namespace NUnitCatalog
{
    [TestFixture]
    public class GenreTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Genre_Constructor_InitializesFilmGenresCollection()
        {
            var genre = new Genre();

            Assert.That(genre.FilmGenres, Is.Not.Null);
            Assert.That(genre.FilmGenres, Is.Empty);
        }

        [Test]
        public void Genre_Id_CanBeSetAndRetrieved()
        {
            var genre = new Genre();
            var expectedId = 1;

            genre.Id = expectedId;

            Assert.That(genre.Id, Is.EqualTo(expectedId));
        }

        [Test]
        public void Genre_Name_CanBeSetAndRetrieved()
        {
            var genre = new Genre();
            var expectedName = "Action";

            genre.Name = expectedName;

            Assert.That(genre.Name, Is.EqualTo(expectedName));
        }

        [Test]
        public void Genre_Name_CanBeNull()
        {
            var genre = new Genre();

            genre.Name = null;

            Assert.That(genre.Name, Is.Null);
        }

        [Test]
        public void Genre_Description_CanBeSetAndRetrieved()
        {
            var genre = new Genre();
            var expectedDescription = "Fast-paced films with intense sequences";

            genre.Description = expectedDescription;

            Assert.That(genre.Description, Is.EqualTo(expectedDescription));
        }

        [Test]
        public void Genre_Description_CanBeNull()
        {
            var genre = new Genre();

            genre.Description = null;

            Assert.That(genre.Description, Is.Null);
        }

        [Test]
        public void Genre_FilmGenres_CanAddItems()
        {
            var genre = new Genre();
            var filmGenre = new FilmGenre { Id = 1, FilmId = 1, GenreId = 1 };

            genre.FilmGenres.Add(filmGenre);

            Assert.That(genre.FilmGenres.Count, Is.EqualTo(1));
            Assert.That(genre.FilmGenres.First(), Is.EqualTo(filmGenre));
        }

        [Test]
        public void Genre_AllProperties_CanBeSetTogether()
        {
            var genre = new Genre
            {
                Id = 1,
                Name = "Drama",
                Description = "Serious, plot-driven presentations"
            };

            Assert.That(genre.Id, Is.EqualTo(1));
            Assert.That(genre.Name, Is.EqualTo("Drama"));
            Assert.That(genre.Description, Is.EqualTo("Serious, plot-driven presentations"));
            Assert.That(genre.FilmGenres, Is.Not.Null);
        }
    }
}