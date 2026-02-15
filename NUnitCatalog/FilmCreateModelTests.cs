using NUnit.Framework;
using Catalog.Pages_Films;
using Catalog.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace NUnitCatalog
{
    [TestFixture]
    public class FilmCreateModelTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void CreateModel_CanBeInstantiated()
        {
            var context = new CatalogContext();
            var pageModel = new CreateModel(context);

            Assert.That(pageModel, Is.Not.Null);
        }

        [Test]
        public void OnGet_ReturnsPageResult()
        {
            var context = new CatalogContext();
            var pageModel = new CreateModel(context);

            var result = pageModel.OnGet();

            Assert.That(result, Is.InstanceOf<PageResult>());
        }

        [Test]
        public async Task OnPostAsync_WithInvalidModel_ReturnsPageResult()
        {
            var context = new CatalogContext();
            var pageModel = new CreateModel(context);
            pageModel.ModelState.AddModelError("Film.Title", "Required");
            pageModel.Film = new Film();

            var result = await pageModel.OnPostAsync();

            Assert.That(result, Is.InstanceOf<PageResult>());
        }

        [Test]
        public void Film_Property_CanBeSet()
        {
            var context = new CatalogContext();
            var pageModel = new CreateModel(context);
            var film = new Film { Id = 1, Title = "Test Film" };

            pageModel.Film = film;

            Assert.That(pageModel.Film, Is.Not.Null);
            Assert.That(pageModel.Film.Title, Is.EqualTo("Test Film"));
        }
    }
}