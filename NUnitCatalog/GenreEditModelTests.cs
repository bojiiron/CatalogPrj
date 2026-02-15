using NUnit.Framework;
using Catalog.Pages_Genre;
using Catalog.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace NUnitCatalog
{
    [TestFixture]
    public class GenreEditModelTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void EditModel_CanBeInstantiated()
        {
            var context = new CatalogContext();
            var pageModel = new EditModel(context);

            Assert.That(pageModel, Is.Not.Null);
        }

        [Test]
        public async Task OnGetAsync_WithNullId_ReturnsNotFound()
        {
            var context = new CatalogContext();
            var pageModel = new EditModel(context);

            var result = await pageModel.OnGetAsync(null);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task OnPostAsync_WithInvalidModel_ReturnsPageResult()
        {
            var context = new CatalogContext();
            var pageModel = new EditModel(context);
            pageModel.ModelState.AddModelError("Genre.Name", "Required");
            pageModel.Genre = new Genre();

            var result = await pageModel.OnPostAsync();

            Assert.That(result, Is.InstanceOf<PageResult>());
        }

        [Test]
        public void Genre_Property_CanBeSet()
        {
            var context = new CatalogContext();
            var pageModel = new EditModel(context);
            var genre = new Genre { Id = 1, Name = "Test Genre" };

            pageModel.Genre = genre;

            Assert.That(pageModel.Genre, Is.Not.Null);
            Assert.That(pageModel.Genre.Name, Is.EqualTo("Test Genre"));
        }
    }
}