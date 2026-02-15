using NUnit.Framework;
using Catalog.Pages_Genre;
using Catalog.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace NUnitCatalog
{
    [TestFixture]
    public class GenreCreateModelTests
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
            pageModel.ModelState.AddModelError("Genre.Name", "Required");
            pageModel.Genre = new Genre();

            var result = await pageModel.OnPostAsync();

            Assert.That(result, Is.InstanceOf<PageResult>());
        }

        [Test]
        public void Genre_Property_CanBeSet()
        {
            var context = new CatalogContext();
            var pageModel = new CreateModel(context);
            var genre = new Genre { Id = 1, Name = "Test Genre" };

            pageModel.Genre = genre;

            Assert.That(pageModel.Genre, Is.Not.Null);
            Assert.That(pageModel.Genre.Name, Is.EqualTo("Test Genre"));
        }
    }
}