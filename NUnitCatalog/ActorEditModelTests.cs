using NUnit.Framework;
using Catalog.Pages_Actor;
using Catalog.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace NUnitCatalog
{
    [TestFixture]
    public class ActorEditModelTests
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
            pageModel.ModelState.AddModelError("Actor.Name", "Required");
            pageModel.Actor = new Actor();

            var result = await pageModel.OnPostAsync();

            Assert.That(result, Is.InstanceOf<PageResult>());
        }

        [Test]
        public void Actor_Property_CanBeSet()
        {
            var context = new CatalogContext();
            var pageModel = new EditModel(context);
            var actor = new Actor { Id = 1, Name = "Test Actor" };

            pageModel.Actor = actor;

            Assert.That(pageModel.Actor, Is.Not.Null);
            Assert.That(pageModel.Actor.Name, Is.EqualTo("Test Actor"));
        }
    }
}