using ExcelLibrary.SpreadSheet;
using NUnit.Framework;
using System;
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

            geoZones = new ABGeoZones("TZShapeFile\\tz_world");
        }

        [Test]
        public void GetIanaTZName1()
        {
            string expected = "";
            string actual = "";

            expected = "Europe/Rome";
            actual = geoZones.FindIanaTZName(45.63075, 8.71293); //MXP
            Assert.That(expected, Is.EqualTo(actual));

            expected = "Europe/London";
            actual = geoZones.FindIanaTZName(51.4775, -0.461389); //LHR
            Assert.That(expected, Is.EqualTo(actual));

            expected = "Asia/Kathmandu";
            actual = geoZones.FindIanaTZName(28.200881, 83.982056); //PKR
            Assert.That(expected, Is.EqualTo(actual));
        }

        [Test]
        public void GetIanaTZName2()
        {
            //load from test sheet
            Workbook db_airports = Workbook.Load("zonetests.xls");
            Worksheet sheetdb = db_airports.Worksheets[0];
            for (int rowIndex = sheetdb.Cells.FirstRowIndex; rowIndex <= sheetdb.Cells.LastRowIndex; rowIndex++)
            {
                //skip first column (header of sheet)
                if (rowIndex == 0)
                    continue;

                Row row = sheetdb.Cells.GetRow(rowIndex);
                double latitude = 0.0;
                double longitude = 0.0;
                try
                {
                    latitude = Convert.ToDouble(row.GetCell(0).Value);
                    longitude = Convert.ToDouble(row.GetCell(1).Value);
                }
                catch { }

                //do check
                string expected = row.GetCell(2).StringValue;
                string actual = geoZones.FindIanaTZName(latitude, longitude);
                Assert.That(expected, Is.EqualTo(actual));
            }
        }

    }
}
