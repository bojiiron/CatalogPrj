using NUnit.Framework;
using Catalog.Pages_Films;
using Catalog.Data.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NUnitCatalog
{
    [TestFixture]
    public class FilmIndexModelTests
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
        public void Film_Property_CanBeSet()
        {
            var context = new CatalogContext();
            var pageModel = new IndexModel(context);
            var films = new List<Film>
            {
                new Film { Id = 1, Title = "Film 1" },
                new Film { Id = 2, Title = "Film 2" }
            };

            pageModel.Film = films;

            Assert.That(pageModel.Film, Is.Not.Null);
            Assert.That(pageModel.Film.Count, Is.EqualTo(2));
        }

    }
}