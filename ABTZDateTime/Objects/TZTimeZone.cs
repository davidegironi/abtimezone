#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

namespace AB.TimeZone.Objects
{
    /// <summary>
    /// TimeZone object
    /// </summary>
    public class TZTimeZone
    {
        public string ianaTZName { get; set; }
        public string windowsTZName { get; set; }
        public string countryCode { get; set; }
        public string countryName { get; set; }
        public string comments { get; set; }
        public string offset { get; set; }
    }

}
