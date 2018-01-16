#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.TimeZone.Objects;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AB.TimeZone
{
    public class ABTZDateTime
    {
        /// <summary>
        /// Get the Utc offset for a Iana timezone name
        /// </summary>
        /// <param name="ianaTZName"></param>
        /// <returns></returns>
        public static Nullable<TimeSpan> GetTimeZoneOffset(string ianaTZName)
        {
            TimeSpan ret = new TimeSpan(0, 0, 0);

            Instant now = SystemClock.Instance.GetCurrentInstant();
            var tzdatetimedb = DateTimeZoneProviders.Tzdb;

            try
            {
                Offset offset = tzdatetimedb[ianaTZName].GetZoneInterval(now).StandardOffset;
                ret = offset.ToTimeSpan();
            }
            catch
            {
                return null;
            }

            return ret;
        }

        /// <summary>
        /// Get all the iana timezone in the current database
        /// </summary>
        /// <returns></returns>
        public static IList<string> GetIanaTimeZones()
        {
            return NodaTime.TimeZones.TzdbDateTimeZoneSource.Default.ZoneLocations.Select(r => r.ZoneId).ToList();
        }

        /// <summary>
        /// Check if a timezone name is valid
        /// </summary>
        /// <param name="ianaTZName"></param>
        /// <returns></returns>
        public static bool IsValidIanaTimeZones(string ianaTZName)
        {
            if (GetIanaTimeZones().ToList().Contains(ianaTZName))
                return true;
            else
                return false;
        }

        /// <summary>
        /// Get all the timezones objects in the current database
        /// </summary>
        /// <returns></returns>
        public static IList<TZTimeZone> GetTimeZones()
        {
            Instant now = SystemClock.Instance.GetCurrentInstant();
            var tzdatetimedb = DateTimeZoneProviders.Tzdb;
            NodaTime.TimeZones.TzdbDateTimeZoneSource tzdb = NodaTime.TimeZones.TzdbDateTimeZoneSource.Default;

            List<TZTimeZone> ret = NodaTime.TimeZones.TzdbDateTimeZoneSource.Default.ZoneLocations.Select(
                r => new TZTimeZone
                {
                    ianaTZName = r.ZoneId,
                    windowsTZName = FindWindowsByIanaTZName(r.ZoneId),
                    countryCode = r.CountryCode,
                    countryName = r.CountryName,
                    comments = r.Comment,
                    offset = tzdatetimedb[r.ZoneId].GetZoneInterval(now).StandardOffset.ToString()
                }).ToList();

            return ret;
        }

        /// <summary>
        /// Find the Windows timezone name that matches the given Iana timezone name
        /// </summary>
        /// <param name="ianaTZName"></param>
        /// <returns></returns>
        public static string FindWindowsByIanaTZName(string ianaTZName)
        {
            NodaTime.TimeZones.TzdbDateTimeZoneSource tzdb = NodaTime.TimeZones.TzdbDateTimeZoneSource.Default;
            IList<NodaTime.TimeZones.Cldr.MapZone> mappings = tzdb.WindowsMapping.MapZones;
            NodaTime.TimeZones.Cldr.MapZone item = mappings.FirstOrDefault(x => x.TzdbIds.Contains(ianaTZName));
            if (item == null)
                return "";
            return item.WindowsId;
        }

        /// <summary>
        /// Find the primary Iana timezone name that matches a Windows timezone name
        /// </summary>
        /// <param name="windowsTZName"></param>
        /// <returns></returns>
        public static IList<string> FindIanaByWindowsTZName(string windowsTZName)
        {
            List<string> ret = new List<string>();

            NodaTime.TimeZones.TzdbDateTimeZoneSource tzdb = NodaTime.TimeZones.TzdbDateTimeZoneSource.Default;
            IList<NodaTime.TimeZones.Cldr.MapZone> mappings = tzdb.WindowsMapping.MapZones;
            try
            {
                List<string> timezones = new List<string>();
                List<NodaTime.TimeZones.Cldr.MapZone> mappingswindows = mappings.Where(s => s.WindowsId.Equals(windowsTZName, StringComparison.OrdinalIgnoreCase)).ToList();
                mappingswindows.ToList().ForEach(q => q.TzdbIds.ToList().ForEach(s => ret.Add(s)));
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Convert a Zoned DateTime for a Iana timezone to Zoned DateTime for another Iana timezone
        /// </summary>
        /// <param name="zonedDateTimeOrigin"></param>
        /// <param name="ianaTZNameOrigin"></param>
        /// <param name="ianaTZNameDestination"></param>
        /// <returns></returns>
        public static Nullable<DateTime> ConvertZonedToZonedDateTime(DateTime zonedDateTimeOrigin, string ianaTZNameOrigin, string ianaTZNameDestination)
        {
            Nullable<DateTime> ret = null;

            try
            {
                //get utc time time for a timezonedefault
                DateTime originutcdatetime = (DateTime)ConvertZonedToUtcDateTime(zonedDateTimeOrigin, ianaTZNameOrigin);

                //get selected timezonedefault
                DateTimeZone timezoneiana = DateTimeZoneProviders.Tzdb.GetZoneOrNull(ianaTZNameDestination);
                //get current system time from utc time
                Instant now = Instant.FromDateTimeUtc(originutcdatetime);
                //zone the instant time
                ret = now.InZone(timezoneiana).ToDateTimeUnspecified();
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Convert a UTC DateTime to Zoned DateTime for a Iana timezonedefault
        /// </summary>
        /// <param name="utcDateTime"></param>
        /// <param name="timezonedefault"></param>
        /// <returns></returns>
        public static Nullable<DateTime> ConvertUtcToZonedDateTime(DateTime utcDateTime, string ianaTZName)
        {
            Nullable<DateTime> ret = null;

            try
            {
                //get selected timezonedefault
                DateTimeZone timezoneiana = DateTimeZoneProviders.Tzdb.GetZoneOrNull(ianaTZName);

                //get instant from datetime
                DateTime utcdatetime = DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);
                Instant datetime = Instant.FromDateTimeUtc(utcdatetime);
                //zone the instant time
                ret = datetime.InZone(timezoneiana).ToDateTimeUnspecified();
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Convert a Zoned DateTime for a Iana timezonedefault name to an Utc DateTime
        /// </summary>
        /// <param name="zonedDateTimeOrigin"></param>
        /// <param name="ianaTZName"></param>
        /// <returns></returns>
        public static Nullable<DateTime> ConvertZonedToUtcDateTime(DateTime zonedDateTime, string ianaTZName)
        {
            Nullable<DateTime> ret = null;

            try
            {
                //get selected timezonedefault
                DateTimeZone timezoneiana = DateTimeZoneProviders.Tzdb.GetZoneOrNull(ianaTZName);
                //get current system time from zoned time
                LocalDateTime datetime = LocalDateTime.FromDateTime(zonedDateTime);
                //utc the instant time
                ret = datetime.InZoneStrictly(timezoneiana).ToDateTimeUtc();
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Get current Zoned DateTime for a Iana timezone
        /// </summary>
        /// <param name="ianaTZName"></param>
        /// <returns></returns>
        public static Nullable<DateTime> GetCurrentZonedDateTime(string ianaTZName)
        {
            Nullable<DateTime> ret = null;

            try
            {
                //get selected timezonedefault
                DateTimeZone timezoneiana = DateTimeZoneProviders.Tzdb.GetZoneOrNull(ianaTZName);
                //get current system time
                Instant now = SystemClock.Instance.GetCurrentInstant();
                //zone the instant time
                ret = now.InZone(timezoneiana).ToDateTimeUnspecified();
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Get current Zoned DateTime based on the system timezonedefault
        /// </summary>
        /// <returns></returns>
        public static DateTime GetCurrentZonedDateTime()
        {
            //get current timezonedefault
            DateTimeZone timezonedefault = DateTimeZoneProviders.Tzdb.GetSystemDefault();
            //get current system time
            Instant now = SystemClock.Instance.GetCurrentInstant();
            //zone the instant time
            return now.InZone(timezonedefault).ToDateTimeUnspecified();
        }

        /// <summary>
        /// Get current UTC DateTime
        /// </summary>
        /// <returns></returns>
        public static DateTime GetCurrentUtcDateTime()
        {
            //utc the instant time
            return SystemClock.Instance.GetCurrentInstant().ToDateTimeUtc();
        }
    }

}
