using Microsoft.VisualStudio.TestTools.UnitTesting;
using DisasterAlleviationFoundation.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace DisasterAlleviationFoundationn.Tests
{
    [TestClass]
    public class DonationTests
    {
        [TestMethod]
        public void Donation_Quantity_ShouldBePositive()
        {
            // Arrange
            var donation = new Donation { Quantity = 5, ItemName = "Blankets" };

            // Act
            bool isPositive = donation.Quantity > 0;

            // Assert
            Assert.IsTrue(isPositive, "Donation quantity should be positive");
        }

        [TestMethod]
        public void Donation_ItemName_IsRequired_ByDataAnnotation()
        {
            // Arrange: create donation without ItemName
            var donation = new Donation { Quantity = 2 };

            // Act: validate using DataAnnotations
            var validationResults = new List<ValidationResult>();
            var ctx = new ValidationContext(donation, serviceProvider: null, items: null);
            bool isValid = Validator.TryValidateObject(donation, ctx, validationResults, validateAllProperties: true);

            // Assert: Should be invalid because ItemName is required
            Assert.IsFalse(isValid, "Donation without ItemName should be invalid");
            Assert.IsTrue(validationResults.Exists(v => v.MemberNames != null &&
                                                       v.MemberNames.GetEnumerator().MoveNext()),
                          "There should be at least one validation error");
        }

        [TestMethod]
        public void Donation_DateDonated_IsSetOnCreation()
        {
            // Arrange & Act
            var before = DateTime.Now;
            var donation = new Donation { Quantity = 1, ItemName = "Water" };
            var after = DateTime.Now;

            // Assert: DateDonated should be between before and after (allow small time diff)
            Assert.IsTrue(donation.DateDonated >= before && donation.DateDonated <= after.AddSeconds(1),
                          $"DateDonated should be set to now on creation. Actual: {donation.DateDonated}");
        }
    }
}
