using NUnit.Framework;
using Catalog.ViewModels;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;

namespace NUnitCatalog
{
    [TestFixture]
    public class RegisterViewModelTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void RegisterViewModel_CanBeInstantiated()
        {
            var viewModel = new RegisterViewModel();

            Assert.That(viewModel, Is.Not.Null);
        }

        [Test]
        public void Email_Property_CanBeSetAndRetrieved()
        {
            var viewModel = new RegisterViewModel();
            var expectedEmail = "test@example.com";

            viewModel.Email = expectedEmail;

            Assert.That(viewModel.Email, Is.EqualTo(expectedEmail));
        }

        [Test]
        public void Password_Property_CanBeSetAndRetrieved()
        {
            var viewModel = new RegisterViewModel();
            var expectedPassword = "Password123";

            viewModel.Password = expectedPassword;

            Assert.That(viewModel.Password, Is.EqualTo(expectedPassword));
        }

        [Test]
        public void ConfirmPassword_Property_CanBeSetAndRetrieved()
        {
            var viewModel = new RegisterViewModel();
            var expectedConfirmPassword = "Password123";

            viewModel.ConfirmPassword = expectedConfirmPassword;

            Assert.That(viewModel.ConfirmPassword, Is.EqualTo(expectedConfirmPassword));
        }

        [Test]
        public void Role_Property_CanBeSetAndRetrieved()
        {
            var viewModel = new RegisterViewModel();
            var expectedRole = "User";

            viewModel.Role = expectedRole;

            Assert.That(viewModel.Role, Is.EqualTo(expectedRole));
        }

        [Test]
        public void AllProperties_CanBeSetTogether()
        {
            var viewModel = new RegisterViewModel
            {
                Email = "user@example.com",
                Password = "SecurePass123",
                ConfirmPassword = "SecurePass123",
                Role = "Manager"
            };

            Assert.That(viewModel.Email, Is.EqualTo("user@example.com"));
            Assert.That(viewModel.Password, Is.EqualTo("SecurePass123"));
            Assert.That(viewModel.ConfirmPassword, Is.EqualTo("SecurePass123"));
            Assert.That(viewModel.Role, Is.EqualTo("Manager"));
        }

        [Test]
        public void Email_WithNullValue_FailsValidation()
        {
            var viewModel = new RegisterViewModel
            {
                Email = null,
                Password = "Password123",
                ConfirmPassword = "Password123",
                Role = "User"
            };

            var validationResults = ValidateModel(viewModel);

            Assert.That(validationResults.Any(v => v.MemberNames.Contains("Email")), Is.True);
        }

        [Test]
        public void Password_WithNullValue_FailsValidation()
        {
            var viewModel = new RegisterViewModel
            {
                Email = "test@example.com",
                Password = null,
                ConfirmPassword = "Password123",
                Role = "User"
            };

            var validationResults = ValidateModel(viewModel);

            Assert.That(validationResults.Any(v => v.MemberNames.Contains("Password")), Is.True);
        }

        [Test]
        public void ConfirmPassword_WithNullValue_FailsValidation()
        {
            var viewModel = new RegisterViewModel
            {
                Email = "test@example.com",
                Password = "Password123",
                ConfirmPassword = null,
                Role = "User"
            };

            var validationResults = ValidateModel(viewModel);

            Assert.That(validationResults.Any(v => v.MemberNames.Contains("ConfirmPassword")), Is.True);
        }

        [Test]
        public void Role_WithNullValue_FailsValidation()
        {
            var viewModel = new RegisterViewModel
            {
                Email = "test@example.com",
                Password = "Password123",
                ConfirmPassword = "Password123",
                Role = null
            };

            var validationResults = ValidateModel(viewModel);

            Assert.That(validationResults.Any(v => v.MemberNames.Contains("Role")), Is.True);
        }

        [Test]
        public void Password_WithLessThan6Characters_FailsValidation()
        {
            var viewModel = new RegisterViewModel
            {
                Email = "test@example.com",
                Password = "Pass1",
                ConfirmPassword = "Pass1",
                Role = "User"
            };

            var validationResults = ValidateModel(viewModel);

            Assert.That(validationResults.Any(v => v.MemberNames.Contains("Password")), Is.True);
        }

        [Test]
        public void ConfirmPassword_NotMatchingPassword_FailsValidation()
        {
            var viewModel = new RegisterViewModel
            {
                Email = "test@example.com",
                Password = "Password123",
                ConfirmPassword = "DifferentPassword123",
                Role = "User"
            };

            var validationResults = ValidateModel(viewModel);

            Assert.That(validationResults.Any(v => v.MemberNames.Contains("ConfirmPassword")), Is.True);
        }

        [Test]
        public void Email_WithInvalidFormat_FailsValidation()
        {
            var viewModel = new RegisterViewModel
            {
                Email = "invalidemail",
                Password = "Password123",
                ConfirmPassword = "Password123",
                Role = "User"
            };

            var validationResults = ValidateModel(viewModel);

            Assert.That(validationResults.Any(v => v.MemberNames.Contains("Email")), Is.True);
        }

        [Test]
        public void ValidModel_PassesValidation()
        {
            var viewModel = new RegisterViewModel
            {
                Email = "valid@example.com",
                Password = "ValidPassword123",
                ConfirmPassword = "ValidPassword123",
                Role = "User"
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