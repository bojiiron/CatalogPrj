using NUnit.Framework;
using Catalog.ViewModels;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;

namespace NUnitCatalog
{
    [TestFixture]
    public class LoginViewModelTests
    {
        [SetUp]
        public void Setup()
        {
        }


        [Test]
        public void LoginViewModel_CanBeInstantiated()
        {
            var viewModel = new LoginViewModel();

            Assert.That(viewModel, Is.Not.Null);
        }

        [Test]
        public void Email_Property_CanBeSetAndRetrieved()
        {
            var viewModel = new LoginViewModel();
            var expectedEmail = "test@example.com";

            viewModel.Email = expectedEmail;

            Assert.That(viewModel.Email, Is.EqualTo(expectedEmail));
        }

        [Test]
        public void Password_Property_CanBeSetAndRetrieved()
        {
            var viewModel = new LoginViewModel();
            var expectedPassword = "Password123";

            viewModel.Password = expectedPassword;

            Assert.That(viewModel.Password, Is.EqualTo(expectedPassword));
        }

        [Test]
        public void RememberMe_Property_CanBeSetAndRetrieved()
        {
            var viewModel = new LoginViewModel();

            viewModel.RememberMe = true;

            Assert.That(viewModel.RememberMe, Is.True);
        }

        [Test]
        public void RememberMe_DefaultsToFalse()
        {
            var viewModel = new LoginViewModel();

            Assert.That(viewModel.RememberMe, Is.False);
        }

        [Test]
        public void AllProperties_CanBeSetTogether()
        {
            var viewModel = new LoginViewModel
            {
                Email = "user@example.com",
                Password = "SecurePass123",
                RememberMe = true
            };

            Assert.That(viewModel.Email, Is.EqualTo("user@example.com"));
            Assert.That(viewModel.Password, Is.EqualTo("SecurePass123"));
            Assert.That(viewModel.RememberMe, Is.True);
        }

        [Test]
        public void Email_WithNullValue_FailsValidation()
        {
            var viewModel = new LoginViewModel
            {
                Email = null,
                Password = "Password123"
            };

            var validationResults = ValidateModel(viewModel);

            Assert.That(validationResults.Any(v => v.MemberNames.Contains("Email")), Is.True);
        }

        [Test]
        public void Password_WithNullValue_FailsValidation()
        {
            var viewModel = new LoginViewModel
            {
                Email = "test@example.com",
                Password = null
            };

            var validationResults = ValidateModel(viewModel);

            Assert.That(validationResults.Any(v => v.MemberNames.Contains("Password")), Is.True);
        }

        [Test]
        public void Email_WithInvalidFormat_FailsValidation()
        {
            var viewModel = new LoginViewModel
            {
                Email = "invalidemail",
                Password = "Password123"
            };

            var validationResults = ValidateModel(viewModel);

            Assert.That(validationResults.Any(v => v.MemberNames.Contains("Email")), Is.True);
        }

        [Test]
        public void ValidModel_PassesValidation()
        {
            var viewModel = new LoginViewModel
            {
                Email = "valid@example.com",
                Password = "ValidPassword123"
            };

            var validationResults = ValidateModel(viewModel);

            Assert.That(validationResults.Count, Is.EqualTo(0));
        }

        [Test]
        public void ValidModel_WithRememberMe_PassesValidation()
        {
            var viewModel = new LoginViewModel
            {
                Email = "valid@example.com",
                Password = "ValidPassword123",
                RememberMe = true
            };

            var validationResults = ValidateModel(viewModel);

            Assert.That(validationResults.Count, Is.EqualTo(0));
        }

        private IList<ValidationResult> ValidateModel(object model)
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, validationContext, validationResults, true);
            return validationResults;
        }
    }
}