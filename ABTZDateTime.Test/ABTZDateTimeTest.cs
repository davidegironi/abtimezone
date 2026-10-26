using System;
using NUnit.Framework;

namespace AB.TimeZone.Test
{
    [TestFixture]
    public class ABTZDateTimeTest
    {
        [Test]
        public void GetCurrentUtcDateTime1()
        {
            DateTime expected = DateTime.UtcNow;
            DateTime actual = ABTZDateTime.GetCurrentUtcDateTime();
            Assert.That(expected, Is.EqualTo(actual).Within(1).Seconds);
        }

        [Test]
        public void GetCurrentZonedDateTime1()
        {
            DateTime expected = DateTime.Now;
            DateTime actual = ABTZDateTime.GetCurrentZonedDateTime();
            Assert.That(expected, Is.EqualTo(actual).Within(1).Seconds);
        }
        
        [Test]
        public void GetCurrentZonedDateTime2()
        {
            DateTime expected = TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time"));
            DateTime actual = (DateTime)ABTZDateTime.GetCurrentZonedDateTime("Europe/Rome");
            Assert.That(expected, Is.EqualTo(actual).Within(1).Seconds);
        }
        
        [Test]
        public void ConvertUtcToZonedDateTime1()
        {
            DateTime expected = new DateTime(2011, 08, 18, 19, 15, 00);
            DateTime actual = (DateTime)ABTZDateTime.ConvertUtcToZonedDateTime(new DateTime(2011, 08, 18, 17, 15, 00), "Europe/Rome");
            Assert.That(expected, Is.EqualTo(actual).Within(1).Seconds);
        }
        [Test]
        public void ConvertUtcToZonedDateTime2()
        {
            DateTime expected = new DateTime(2011, 01, 18, 18, 15, 00);
            DateTime actual = (DateTime)ABTZDateTime.ConvertUtcToZonedDateTime(new DateTime(2011, 01, 18, 17, 15, 00), "Europe/Rome");
            Assert.That(expected, Is.EqualTo(actual).Within(1).Seconds);
        }

        [Test]
        public void ConvertZonedToUtcDateTime1()
        {
            DateTime expected = new DateTime(2011, 08, 18, 18, 15, 00);
            DateTime actual = (DateTime)ABTZDateTime.ConvertZonedToUtcDateTime(new DateTime(2011, 08, 18, 20, 15, 00), "Europe/Rome");
            Assert.That(expected, Is.EqualTo(actual).Within(1).Seconds);
        }
        [Test]
        public void ConvertZonedToUtcDateTime2()
        {
            DateTime expected = new DateTime(2011, 01, 18, 19, 15, 00);
            DateTime actual = (DateTime)ABTZDateTime.ConvertZonedToUtcDateTime(new DateTime(2011, 01, 18, 20, 15, 00), "Europe/Rome");
            Assert.That(expected, Is.EqualTo(actual).Within(1).Seconds);
        }

        [Test]
        public void ConvertZonedToZonedDateTime1()
        {
            DateTime expected = new DateTime(2011, 08, 18, 15, 15, 00);
            DateTime actual = (DateTime)ABTZDateTime.ConvertZonedToZonedDateTime(new DateTime(2011, 08, 18, 20, 15, 00), "Europe/Rome", "America/Fortaleza");
            Assert.That(expected, Is.EqualTo(actual).Within(1).Seconds);
        }

        [Test]
        public void FindIanaByWindowsTZName1()
        {
            bool contains = ABTZDateTime.FindIanaByWindowsTZName("W. Europe Standard Time").Contains("Europe/Rome");
            Assert.That(contains, Is.True);
        }

        [Test]
        public void FindWindowsByIanaTZName1()
        {
            bool equal = ABTZDateTime.FindWindowsByIanaTZName("Europe/Rome").Equals("W. Europe Standard Time");
            Assert.That(equal, Is.True);
        }
        
        [Test]
        public void GetTimeZones1()
        {
            bool hasitems = ABTZDateTime.GetTimeZones().Count > 0;
            Assert.That(hasitems, Is.True);
        }

        [Test]
        public void GetTimeZoneOffset1()
        {
            TimeSpan expected = new TimeSpan(5, 30, 00);
            TimeSpan actual = (TimeSpan)ABTZDateTime.GetTimeZoneOffset("Asia/Colombo");
            Assert.That(expected, Is.EqualTo(actual).Within(1).Seconds);
        }

        [Test]
        public void GetIanaTimeZones1()
        {
            bool hasitems = ABTZDateTime.GetIanaTimeZones().Count > 0;
            Assert.That(hasitems, Is.True);
        }

        [Test]
        public void IsValidIanaTimeZones1()
        {
            Assert.That(ABTZDateTime.IsValidIanaTimeZones("Europe/Romea"), Is.False);
            Assert.That(ABTZDateTime.IsValidIanaTimeZones("Europe/Rome"), Is.True);
        }

        
    }
}
