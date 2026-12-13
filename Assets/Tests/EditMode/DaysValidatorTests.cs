using System.Collections.Generic;
using NUnit.Framework;
using SirIsaac.Core;
using SirIsaac.Game;

namespace SirIsaac.Tests
{
    public class DaysValidatorTests
    {
        static Dictionary<string, object> Texts() => new Dictionary<string, object> { { "es", "a" }, { "en", "b" }, { "fr", "c" } };

        static Dictionary<string, object> ValidDay(string id) => new Dictionary<string, object>
        {
            { "id", id }, { "customers", 4 }, { "time", 180 }, { "lives", 4 }, { "max_lives", 4 },
            { "ingredients_pool_size", 20 }, { "movement", "conveyor" }, { "title", Texts() }, { "description", Texts() },
        };

        static Dictionary<string, object> File(params Dictionary<string, object>[] days) =>
            new Dictionary<string, object> { { "days", new List<object>(days) } };

        [Test]
        public void ShippedDaysAreValid()
        {
            CollectionAssert.IsEmpty(DaysValidator.ValidateShipped());
        }

        [Test]
        public void AMinimalDayIsValid()
        {
            CollectionAssert.IsEmpty(DaysValidator.Validate(File(ValidDay("d1"))));
        }

        [Test]
        public void MissingDaysListIsReported()
        {
            Assert.IsNotEmpty(DaysValidator.Validate(new Dictionary<string, object>()));
        }

        [Test]
        public void DuplicateIdsAreReported()
        {
            var errors = DaysValidator.Validate(File(ValidDay("d1"), ValidDay("d1")));
            Assert.IsTrue(errors.Exists(e => e.Contains("duplicate id")));
        }

        [Test]
        public void UnknownMovementIsReported()
        {
            var day = ValidDay("d1");
            day["movement"] = "teleport";
            Assert.IsTrue(DaysValidator.Validate(File(day)).Exists(e => e.Contains("unknown movement")));
        }

        [Test]
        public void MixDayWithoutMovementsIsReported()
        {
            var day = ValidDay("d1");
            day["movement"] = "mix";
            Assert.IsTrue(DaysValidator.Validate(File(day)).Exists(e => e.Contains("movements")));
        }

        [Test]
        public void MissingTranslationIsReported()
        {
            var day = ValidDay("d1");
            day.Dict("title").Remove("fr");
            Assert.IsTrue(DaysValidator.Validate(File(day)).Exists(e => e.Contains("missing fr")));
        }

        [Test]
        public void MoreLivesThanTheMaximumIsReported()
        {
            var day = ValidDay("d1");
            day["lives"] = 5;
            Assert.IsTrue(DaysValidator.Validate(File(day)).Exists(e => e.Contains("max_lives")));
        }

        [Test]
        public void ZeroCustomersIsReported()
        {
            var day = ValidDay("d1");
            day["customers"] = 0;
            Assert.IsTrue(DaysValidator.Validate(File(day)).Exists(e => e.Contains("customers")));
        }

        [Test]
        public void BadTintIsReported()
        {
            var day = ValidDay("d1");
            day["tint"] = "not-a-color";
            Assert.IsTrue(DaysValidator.Validate(File(day)).Exists(e => e.Contains("tint")));
        }

        [Test]
        public void MissingIconIsReportedWhenChecked()
        {
            var day = ValidDay("d1");
            day["icon"] = "ing_999";
            var errors = DaysValidator.Validate(File(day), id => id != "ing_999");
            Assert.IsTrue(errors.Exists(e => e.Contains("icon")));
        }
    }
}
