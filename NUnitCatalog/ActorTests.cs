using NUnit.Framework;
using Catalog.Data.Models;
using System.Collections.Generic;
using System.Linq;

namespace NUnitCatalog
{
    [TestFixture]
    public class ActorTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Actor_Constructor_InitializesFilmActorsCollection()
        {
            var actor = new Actor();

            Assert.That(actor.FilmActors, Is.Not.Null);
            Assert.That(actor.FilmActors, Is.Empty);
        }

        [Test]
        public void Actor_Id_CanBeSetAndRetrieved()
        {
            var actor = new Actor();
            var expectedId = 1;

            actor.Id = expectedId;

            Assert.That(actor.Id, Is.EqualTo(expectedId));
        }

        [Test]
        public void Actor_Name_CanBeSetAndRetrieved()
        {
            var actor = new Actor();
            var expectedName = "Tom Hanks";

            actor.Name = expectedName;

            Assert.That(actor.Name, Is.EqualTo(expectedName));
        }

        [Test]
        public void Actor_Name_CanBeNull()
        {
            var actor = new Actor();

            actor.Name = null;

            Assert.That(actor.Name, Is.Null);
        }

        [Test]
        public void Actor_Age_CanBeSetAndRetrieved()
        {
            var actor = new Actor();
            var expectedAge = 45;

            actor.Age = expectedAge;

            Assert.That(actor.Age, Is.EqualTo(expectedAge));
        }

        [Test]
        public void Actor_Age_CanBeNull()
        {
            var actor = new Actor();

            actor.Age = null;

            Assert.That(actor.Age, Is.Null);
        }

        [Test]
        public void Actor_Nationality_CanBeSetAndRetrieved()
        {
            var actor = new Actor();
            var expectedNationality = "American";

            actor.Nationality = expectedNationality;

            Assert.That(actor.Nationality, Is.EqualTo(expectedNationality));
        }

        [Test]
        public void Actor_Nationality_CanBeNull()
        {
            var actor = new Actor();

            actor.Nationality = null;

            Assert.That(actor.Nationality, Is.Null);
        }

        [Test]
        public void Actor_FilmActors_CanAddItems()
        {
            var actor = new Actor();
            var filmActor = new FilmActor { ActorId = 1, FilmId = 1 };

            actor.FilmActors.Add(filmActor);

            Assert.That(actor.FilmActors.Count, Is.EqualTo(1));
            Assert.That(actor.FilmActors.First(), Is.EqualTo(filmActor));
        }

        [Test]
        public void Actor_AllProperties_CanBeSetTogether()
        {
            var actor = new Actor
            {
                Id = 1,
                Name = "Meryl Streep",
                Age = 74,
                Nationality = "American"
            };

            Assert.That(actor.Id, Is.EqualTo(1));
            Assert.That(actor.Name, Is.EqualTo("Meryl Streep"));
            Assert.That(actor.Age, Is.EqualTo(74));
            Assert.That(actor.Nationality, Is.EqualTo("American"));
            Assert.That(actor.FilmActors, Is.Not.Null);
        }
    }
}