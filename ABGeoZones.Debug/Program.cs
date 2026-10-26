using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
#if NETFRAMEWORK
using ExcelLibrary.SpreadSheet;
#endif
using Npgsql;
using NpgsqlTypes;

namespace AB.TimeZone.Test
{
    class Program
    {
        class Airport
        {
            public string Name { get; set; }
            public string Iata { get; set; }
            public double Latitude { get; set; }
            public double Longitude { get; set; }
            public TimeSpan Sheet_TimeZoneOffset { get; set; }
            public string Test_TimeZoneID { get; set; }
            public double Test_TimeZoneOffset { get; set; }
            public string Lib_TimeZoneID { get; set; }
            public double Lib_TimeZoneOffset { get; set; }
        }

        /// <summary>
        /// run a simple test
        /// </summary>
        private static void SimpleTest()
        {
            ABGeoZones geoZones = new ABGeoZones("TZShapeFile\\tz_world");
            Console.WriteLine("MXP (45.63075, 8.71293) TimeZone is: " + geoZones.FindIanaTZName(45.63075, 8.71293));
            Console.WriteLine("LHR (51.4775, -0.461389) TimeZone is: " + geoZones.FindIanaTZName(51.4775, -0.461389));
            Console.WriteLine("PKR (28.200881, 83.982056) TimeZone is: " + geoZones.FindIanaTZName(28.200881, 83.982056));
            Console.WriteLine("THU (76.531203, -68.703161) TimeZone is: " + geoZones.FindIanaTZName(76.531203, -68.703161));
        }

#if NETFRAMEWORK
        /// <summary>
        /// connect to a postress instance and use postgre to check timezonedefault
        /// </summary>
        /// <param name="airports"></param>
        private void build_postgrestimezonesheet(string connectionString, List<Airport> airports)
        {
            NpgsqlConnection conn = new NpgsqlConnection(connectionString);
            conn.Open();
            foreach (Airport airport in airports)
            {
                try
                {
                    NpgsqlCommand pgsql_cmd = new NpgsqlCommand("SELECT tzid FROM tz_world WHERE ST_Contains(the_geom, ST_MakePoint(:long, :lat));", conn);
                    pgsql_cmd.Parameters.Add(new NpgsqlParameter("long", NpgsqlDbType.Double));
                    pgsql_cmd.Parameters.Add(new NpgsqlParameter("lat", NpgsqlDbType.Double));
                    pgsql_cmd.Parameters[0].Value = airport.Longitude;
                    pgsql_cmd.Parameters[1].Value = airport.Latitude;
                    try
                    {
                        airport.Test_TimeZoneID = (String)pgsql_cmd.ExecuteScalar();
                    }
                    catch
                    {
                        airport.Test_TimeZoneID = "";
                    }
                }
                catch
                {
                    airport.Test_TimeZoneID = "";
                }
            }
            conn.Close();

            //output PGSQL airport
            Workbook workbookout = new Workbook();
            Worksheet worksheetout = new Worksheet("First Sheet");
            int rownum = 0;
            rownum++;
            foreach (Airport s in airports)
            {
                worksheetout.Cells[rownum, 0] = new Cell(s.Iata);
                worksheetout.Cells[rownum, 1] = new Cell(s.Test_TimeZoneID);
                rownum++;
            }
            workbookout.Worksheets.Add(worksheetout);
            workbookout.Save("airportspgsql.xls");
        }
#endif

#if NETFRAMEWORK
        /// <summary>
        /// run a extended test
        /// </summary>
        private static void ExtendedTest()
        {
            List<Airport> airports = new List<Airport>();

            //load airports from database
            Workbook db_airports = Workbook.Load("airports.xls");
            Worksheet sheetdb = db_airports.Worksheets[0];
            for (int rowIndex = sheetdb.Cells.FirstRowIndex; rowIndex <= sheetdb.Cells.LastRowIndex; rowIndex++)
            {
                double outd = 0.0;

                Row row = sheetdb.Cells.GetRow(rowIndex);

                if (row.GetCell(4).StringValue != "")
                {
                    Airport airport = new Airport();
                    airport.Name = row.GetCell(1).StringValue;
                    airport.Iata = row.GetCell(4).StringValue;
                    outd = 0.0;
                    double.TryParse(row.GetCell(6).StringValue, NumberStyles.Any, CultureInfo.InvariantCulture, out outd);
                    airport.Latitude = outd;
                    outd = 0.0;
                    double.TryParse(row.GetCell(7).StringValue, NumberStyles.Any, CultureInfo.InvariantCulture, out outd);
                    airport.Longitude = Convert.ToDouble(outd);
                    outd = 0.0;
                    double.TryParse(row.GetCell(9).StringValue, NumberStyles.Any, CultureInfo.InvariantCulture, out outd);
                    airport.Sheet_TimeZoneOffset = TimeSpan.FromHours(outd);

                    airports.Add(airport);
                }
            }

            //build_postgrestimezonesheet("Server=192.168.1.104;Port=5432;User Id=postgres;Password=123456;Database=tz_world;", airports);

            //load airports from database
            Workbook test_airports = Workbook.Load("airportstest.xls");
            Worksheet sheettest = test_airports.Worksheets[0];
            for (int rowIndex = sheettest.Cells.FirstRowIndex; rowIndex <= sheettest.Cells.LastRowIndex; rowIndex++)
            {
                Row row = sheettest.Cells.GetRow(rowIndex);

                string iata = row.GetCell(0).StringValue;
                string timezone = row.GetCell(1).StringValue;

                try
                {
                    airports.Where(a => a.Iata == iata).FirstOrDefault().Test_TimeZoneID = timezone;
                    airports.Where(a => a.Iata == iata).FirstOrDefault().Test_TimeZoneOffset = ((TimeSpan)ABTZDateTime.GetTimeZoneOffset(timezone)).TotalHours;
                }
                catch { }
            }

            //load airports from lib
            ABGeoZones geoZones = new ABGeoZones("DataFiles\\tz_world");
            foreach (Airport airport in airports)
            {
                try
                {
                    airport.Lib_TimeZoneID = geoZones.FindIanaTZName(airport.Latitude, airport.Longitude);
                    airport.Lib_TimeZoneOffset = ((TimeSpan)ABTZDateTime.GetTimeZoneOffset(airport.Lib_TimeZoneID)).TotalHours;
                }
                catch { }
            }

            //build the discrepancy files, which will contains files with errors
            Workbook workbookout = new Workbook();
            Worksheet worksheetout = new Worksheet("First Sheet");
            int rownum = 0;
            worksheetout.Cells[rownum, 0] = new Cell("Name");
            worksheetout.Cells[rownum, 1] = new Cell("Iata");
            worksheetout.Cells[rownum, 2] = new Cell("Latitude");
            worksheetout.Cells[rownum, 3] = new Cell("Longitude");
            worksheetout.Cells[rownum, 4] = new Cell("Lib TimeZoneID");
            worksheetout.Cells[rownum, 5] = new Cell("Test TimeZoneID");
            rownum++;
            foreach (Airport s in airports)
            {
                if (s.Lib_TimeZoneID == "" || s.Lib_TimeZoneID != s.Test_TimeZoneID)
                {
                    worksheetout.Cells[rownum, 0] = new Cell(s.Name);
                    worksheetout.Cells[rownum, 1] = new Cell(s.Iata);
                    worksheetout.Cells[rownum, 2] = new Cell(s.Latitude);
                    worksheetout.Cells[rownum, 3] = new Cell(s.Longitude);
                    worksheetout.Cells[rownum, 4] = new Cell(s.Lib_TimeZoneID);
                    worksheetout.Cells[rownum, 5] = new Cell(s.Test_TimeZoneID);
                    rownum++;
                }
            }
            workbookout.Worksheets.Add(worksheetout);
            workbookout.Save("airportsdiscrepancy.xls");

            Console.WriteLine("done");
        }
#endif

        static void Main(string[] args)
        {
            SimpleTest();

            //ExtendedTest();

            Console.ReadKey();
        }
    }
}
