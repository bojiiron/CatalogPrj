using NUnit.Framework;
using Catalog.Data.Models;
using System;

namespace NUnitCatalog
{
    [TestFixture]
    public class UserrTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Userr_FirstName_CanBeSetAndRetrieved()
        {
            var user = new Userr();
            var expectedFirstName = "John";

            user.FirstName = expectedFirstName;

            Assert.That(user.FirstName, Is.EqualTo(expectedFirstName));
        }

        [Test]
        public void Userr_FirstName_CanBeNull()
        {
            var user = new Userr();

            user.FirstName = null;

            Assert.That(user.FirstName, Is.Null);
        }

        [Test]
        public void Userr_LastName_CanBeSetAndRetrieved()
        {
            var user = new Userr();
            var expectedLastName = "Doe";

            user.LastName = expectedLastName;

            Assert.That(user.LastName, Is.EqualTo(expectedLastName));
        }

        [Test]
        public void Userr_LastName_CanBeNull()
        {
            var user = new Userr();

            user.LastName = null;

            Assert.That(user.LastName, Is.Null);
        }

        [Test]
        public void Userr_CreatedAt_IsInitializedToCurrentTime()
        {
            var beforeCreation = DateTime.UtcNow;
            var user = new Userr();
            var afterCreation = DateTime.UtcNow;

            Assert.That(user.CreatedAt, Is.GreaterThanOrEqualTo(beforeCreation));
            Assert.That(user.CreatedAt, Is.LessThanOrEqualTo(afterCreation));
        }

        [Test]
        public void Userr_CreatedAt_CanBeSetAndRetrieved()
        {
            var user = new Userr();
            var expectedDate = new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc);

            user.CreatedAt = expectedDate;

            Assert.That(user.CreatedAt, Is.EqualTo(expectedDate));
        }

        [Test]
        public void Userr_InheritsFromIdentityUser()
        {
            var user = new Userr();

            Assert.That(user, Is.InstanceOf<Microsoft.AspNetCore.Identity.IdentityUser>());
        }

        [Test]
        public void Userr_CanSetIdentityUserProperties()
        {
            var user = new Userr
            {
                UserName = "johndoe",
                Email = "john@example.com"
            };

            Assert.That(user.UserName, Is.EqualTo("johndoe"));
            Assert.That(user.Email, Is.EqualTo("john@example.com"));
        }

        [Test]
        public void Userr_AllProperties_CanBeSetTogether()
        {
            var expectedDate = new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc);
            var user = new Userr
            {
                FirstName = "Jane",
                LastName = "Smith",
                CreatedAt = expectedDate,
                UserName = "janesmith",
                Email = "jane@example.com"
            };

            Assert.That(user.FirstName, Is.EqualTo("Jane"));
            Assert.That(user.LastName, Is.EqualTo("Smith"));
            Assert.That(user.CreatedAt, Is.EqualTo(expectedDate));
            Assert.That(user.UserName, Is.EqualTo("janesmith"));
            Assert.That(user.Email, Is.EqualTo("jane@example.com"));
        }
    }
}