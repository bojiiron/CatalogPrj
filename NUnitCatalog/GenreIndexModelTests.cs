using NUnit.Framework;
using Catalog.Pages_Genre;
using Catalog.Data.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NUnitCatalog
{
    [TestFixture]
    public class GenreIndexModelTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void IndexModel_CanBeInstantiated()
        {
            var context = new CatalogContext();
            var pageModel = new IndexModel(context);

            Assert.That(pageModel, Is.Not.Null);
        }

        [Test]
        public void Genres_Property_CanBeSet()
        {
            var context = new CatalogContext();
            var pageModel = new IndexModel(context);
            var genres = new List<Genre>
            {
                new Genre { Id = 1, Name = "Action" },
                new Genre { Id = 2, Name = "Drama" }
            };

            pageModel.Genres = genres;

            Assert.That(pageModel.Genres, Is.Not.Null);
            Assert.That(pageModel.Genres.Count, Is.EqualTo(2));
        }

        [Test]
        public void Genres_Property_IsInitializedAsNonNull()
        {
            var context = new CatalogContext();
            var pageModel = new IndexModel(context);

            Assert.That(pageModel.Genres, Is.Not.Null);
        }
    }
}