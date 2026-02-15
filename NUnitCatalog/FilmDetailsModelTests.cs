using NUnit.Framework;
using Catalog.Pages_Films;
using Catalog.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace NUnitCatalog
{
    [TestFixture]
    public class FilmDetailsModelTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void DetailsModel_CanBeInstantiated()
        {
            var context = new CatalogContext();
            var pageModel = new DetailsModel(context);

            Assert.That(pageModel, Is.Not.Null);
        }

        [Test]
        public async Task OnGetAsync_WithNullId_ReturnsNotFound()
        {
            var context = new CatalogContext();
            var pageModel = new DetailsModel(context);

            var result = await pageModel.OnGetAsync(null);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public void Film_Property_CanBeSet()
        {
            var context = new CatalogContext();
            var pageModel = new DetailsModel(context);
            var film = new Film { Id = 1, Title = "Test Film" };

            pageModel.Film = film;

            Assert.That(pageModel.Film, Is.Not.Null);
            Assert.That(pageModel.Film.Title, Is.EqualTo("Test Film"));
        }
    }
}