using NUnit.Framework;
using Catalog.Pages_Actor;
using Catalog.Data.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NUnitCatalog
{
    [TestFixture]
    public class ActorIndexModelTests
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
        public void Actor_Property_CanBeSet()
        {
            var context = new CatalogContext();
            var pageModel = new IndexModel(context);
            var actors = new List<Actor>
            {
                new Actor { Id = 1, Name = "Actor 1" },
                new Actor { Id = 2, Name = "Actor 2" }
            };

            pageModel.Actor = actors;

            Assert.That(pageModel.Actor, Is.Not.Null);
            Assert.That(pageModel.Actor.Count, Is.EqualTo(2));
        }
    }
}