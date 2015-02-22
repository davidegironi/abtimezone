using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AB.TimeZone.Objects;

namespace AB.TimeZone.Test
{
    class Program
    {
        private void ExportTimeZoneTableToCSV()
        {
            List<TZTimeZone> timezonedb = ABTZDateTime.GetTimeZones().ToList();
            StringBuilder csv = new StringBuilder();
            string firstLine = string.Format("\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\"{6}", "IANA TIMEZONE ID", "WINDOWS TIMEZONE ID", "COUNTRY CODE", "COUNTRY NAME", "UTC OFFSET", "COMMENTS", Environment.NewLine);
            csv.Append(firstLine);
            foreach (TZTimeZone s in timezonedb)
            {
                string newLine = string.Format("\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\"{6}", s.ianaTZName, s.windowsTZName, s.countryCode, s.countryName, s.offset, s.comments, Environment.NewLine);
                csv.Append(newLine);
            }
            System.IO.File.WriteAllText("timezonedb.csv", csv.ToString());
        }

        static void Main(string[] args)
        {
            //ExportTimeZoneTableToCSV();
                       
            Console.WriteLine("Windows timezone given Iana timezones \"Europe/Rome\":");
            Console.WriteLine("  " + ABTZDateTime.FindWindowsByIanaTZName("Europe/Rome"));
            Console.WriteLine("Primary Iana timezones given Windows timezonedefault \"W. Europe Standard Time\":");
            Console.WriteLine("  " + ABTZDateTime.FindIanaByWindowsTZName("W. Europe Standard Time"));
            Console.WriteLine();
            Console.WriteLine("Now:");
            Console.WriteLine("  " + ABTZDateTime.GetCurrentZonedDateTime());
            Console.WriteLine("UtcNow:");
            Console.WriteLine("  " + ABTZDateTime.GetCurrentUtcDateTime());
            Console.WriteLine("Zoned Now \"America/Lima\":");
            Console.WriteLine("  " + ABTZDateTime.GetCurrentZonedDateTime("America/Lima"));
            Console.WriteLine("Zoned from UtcNow \"America/Lima\":");
            Console.WriteLine("  " + ABTZDateTime.ConvertUtcToZonedDateTime(ABTZDateTime.GetCurrentUtcDateTime(), "America/Lima"));
            Console.WriteLine("Utc from Zoned \"America/Lima\":");
            Console.WriteLine("  " + ABTZDateTime.ConvertZonedToUtcDateTime((DateTime)ABTZDateTime.GetCurrentZonedDateTime("America/Lima"), "America/Lima"));
            Console.WriteLine("Zoned from Zoned \"America/Lima\" to \"Europe/Rome\":");
            Console.WriteLine("  " + ABTZDateTime.ConvertZonedToZonedDateTime((DateTime)ABTZDateTime.GetCurrentZonedDateTime("America/Lima"), "America/Lima", "Europe/Rome"));
            Console.WriteLine("TimeZone \"Asia/Colombo\" Offset:");
            Console.WriteLine("  " + ABTZDateTime.GetTimeZoneOffset("Asia/Colombo").ToString());

            Console.ReadKey();
        }
    }
}
