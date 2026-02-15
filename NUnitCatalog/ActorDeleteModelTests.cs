using NUnit.Framework;
using Catalog.Pages_Actor;
using Catalog.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace NUnitCatalog
{
    [TestFixture]
    public class ActorDeleteModelTests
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
        public void Actor_Property_CanBeSet()
        {
            var context = new CatalogContext();
            var pageModel = new DeleteModel(context);
            var actor = new Actor { Id = 1, Name = "Test Actor" };

            pageModel.Actor = actor;

            Assert.That(pageModel.Actor, Is.Not.Null);
            Assert.That(pageModel.Actor.Name, Is.EqualTo("Test Actor"));
        }
    }
}