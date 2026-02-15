using NUnit.Framework;
using Catalog.Pages_Films;
using Catalog.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace NUnitCatalog
{
    [TestFixture]
    public class FilmDeleteModelTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void DeleteModel_CanBeInstantiated()
        {
            var context = new CatalogContext();
            var pageModel = new DeleteModel(context);

            Assert.That(pageModel, Is.Not.Null);
        }

        [Test]
        public async Task OnGetAsync_WithNullId_ReturnsNotFound()
        {
            var context = new CatalogContext();
            var pageModel = new DeleteModel(context);

            var result = await pageModel.OnGetAsync(null);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task OnPostAsync_WithNullId_ReturnsNotFound()
        {
            var context = new CatalogContext();
            var pageModel = new DeleteModel(context);

            var result = await pageModel.OnPostAsync(null);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public void Film_Property_CanBeSet()
        {
            var context = new CatalogContext();
            var pageModel = new DeleteModel(context);
            var film = new Film { Id = 1, Title = "Test Film" };

            pageModel.Film = film;

            Assert.That(pageModel.Film, Is.Not.Null);
            Assert.That(pageModel.Film.Title, Is.EqualTo("Test Film"));
        }
    }
}