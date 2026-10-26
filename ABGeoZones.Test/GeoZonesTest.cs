using ExcelDataReader;
using ExcelDataReader;
using NUnit.Framework;
using System;
using System.Text;
using System.IO;

namespace AB.TimeZone.Test
{
    [TestFixture]
    public class GeoZonesTest
    {
        private ABGeoZones geoZones = null;

        public GeoZonesTest()
        {
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            geoZones = new ABGeoZones("TZShapeFile\\tz_world");
        }

        [Test]
        public void GetIanaTZName1()
        {
            string expected = "";
            string actual = "";

            expected = "Europe/Rome";
            actual = geoZones.FindIanaTZName(45.63075, 8.71293); //MXP
            Assert.That(actual, Is.EqualTo(expected));

            expected = "Europe/London";
            actual = geoZones.FindIanaTZName(51.4775, -0.461389); //LHR
            Assert.That(actual, Is.EqualTo(expected));

            expected = "Asia/Kathmandu";
            actual = geoZones.FindIanaTZName(28.200881, 83.982056); //PKR
            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void GetIanaTZName2()
        {
            using (FileStream stream = File.Open("zonetests.xls", FileMode.Open, FileAccess.Read))
            using (IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream))
            {
                reader.Read();
                while (reader.Read())
                {
                    double latitude = Convert.ToDouble(reader.GetValue(0));
                    double longitude = Convert.ToDouble(reader.GetValue(1));
                    string expected = Convert.ToString(reader.GetValue(2));
                    string actual = geoZones.FindIanaTZName(latitude, longitude);
                    Assert.That(actual, Is.EqualTo(expected));
                }
            }
        }

    }
}
