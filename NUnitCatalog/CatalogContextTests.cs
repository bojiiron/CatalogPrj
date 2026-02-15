using NUnit.Framework;
using Catalog.Data.Models;
using System.Linq;

namespace NUnitCatalog
{
    [TestFixture]
    public class CatalogContextTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void CatalogContext_CanBeInstantiatedWithDefaultConstructor()
        {
            var context = new CatalogContext();

            Assert.That(context, Is.Not.Null);
        }

        [Test]
        public void CatalogContext_ActorsDbSet_IsNotNull()
        {
            var context = new CatalogContext();

            Assert.That(context.Actors, Is.Not.Null);
        }

        [Test]
        public void CatalogContext_FilmsDbSet_IsNotNull()
        {
            var context = new CatalogContext();

            Assert.That(context.Films, Is.Not.Null);
        }

        [Test]
        public void CatalogContext_FilmActorsDbSet_IsNotNull()
        {
            var context = new CatalogContext();

            Assert.That(context.FilmActors, Is.Not.Null);
        }

        [Test]
        public void CatalogContext_FilmGenresDbSet_IsNotNull()
        {
            var context = new CatalogContext();

            Assert.That(context.FilmGenres, Is.Not.Null);
        }

        [Test]
        public void CatalogContext_GenresDbSet_IsNotNull()
        {
            var context = new CatalogContext();

            Assert.That(context.Genres, Is.Not.Null);
        }

        [Test]
        public void CatalogContext_UserrsDbSet_IsNotNull()
        {
            var context = new CatalogContext();

            Assert.That(context.Userrs, Is.Not.Null);
        }
    }
}