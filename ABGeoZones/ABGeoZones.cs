#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Collections.Generic;
using System.Linq;

namespace AB.TimeZone
{
    public class ABGeoZones
    {
        private List<GetTimeZones> _geotimezones = new List<GetTimeZones>();

        /// <summary>
        /// Contains all geometries for every timezone
        /// </summary>
        private class GetTimeZones
        {
            public string timezone { get; set; }
            public GeoAPI.Geometries.IGeometry[] geometry { get; set; }
        }

        /// <summary>
        /// Load timezones using the Iana shapefile of the timezones of the world (tz_world)
        /// </summary>
        /// <param name="shapeFileName"></param>
        public ABGeoZones(string shapeFileName)
        {
            try
            {
                List<NetTopologySuite.Features.Feature> featureCollection = new List<NetTopologySuite.Features.Feature>();

                //built feature collection from shapefile
                NetTopologySuite.IO.ShapefileDataReader dataReader = new NetTopologySuite.IO.ShapefileDataReader(shapeFileName, new NetTopologySuite.Geometries.GeometryFactory());
                while (dataReader.Read())
                {
                    //read current feature
                    NetTopologySuite.Features.Feature feature = new NetTopologySuite.Features.Feature();
                    feature.Geometry = dataReader.Geometry;
                    //get feature keys
                    int length = dataReader.DbaseHeader.NumFields;
                    string[] keys = new string[length];
                    for (int i = 0; i < length; i++)
                        keys[i] = dataReader.DbaseHeader.Fields[i].Name;
                    //get features attributes
                    feature.Attributes = new NetTopologySuite.Features.AttributesTable();
                    for (int i = 0; i < length; i++)
                    {
                        object val = dataReader.GetValue(i);
                        feature.Attributes.AddAttribute(keys[i], val);
                    }
                    //add feature to collection
                    featureCollection.Add(feature);
                }
                
                GeoAPI.Geometries.IGeometryFactory gf = GeoAPI.GeometryServiceProvider.Instance.CreateGeometryFactory();
                //built timezones array
                foreach (NetTopologySuite.Features.Feature feature in featureCollection)
                {
                    try
                    {
                        //get timezone
                        NetTopologySuite.Features.AttributesTable table = (NetTopologySuite.Features.AttributesTable)feature.Attributes;
                        string timezone = table["TZID"].ToString();

                        //set getometry
                        GeoAPI.Geometries.IGeometry geometry = feature.Geometry;

                        bool addnew = true;
                        foreach (GetTimeZones geotimezone in _geotimezones)
                        {
                            //add geometry to existing timezone
                            if (geotimezone.timezone.CompareTo(timezone) == 0)
                            {
                                addnew = false;
                                geotimezone.geometry = geotimezone.geometry.Concat<GeoAPI.Geometries.IGeometry>(new[] { geometry }).ToArray();
                            }
                        }
                        //add a new timezone and his first geometry
                        if (addnew)
                        {
                            GetTimeZones _geotimezone = new GetTimeZones();
                            _geotimezone.timezone = timezone;
                            _geotimezone.geometry = new[] { geometry };
                            _geotimezones.Add(_geotimezone);
                        }
                    }
                    catch { }
                }            
            }
            catch { }
            
        }        

        /// <summary>
        /// Find the Iana timezone name for a given a geographic location
        /// </summary>
        /// <param name="latitude"></param>
        /// <param name="longitude"></param>
        /// <returns></returns>
        public string FindIanaTZName(double latitude, double longitude)
        {
            string ret = "";

            //make search point
            GeoAPI.Geometries.Coordinate point = new GeoAPI.Geometries.Coordinate(longitude, latitude);

            //loop through zones and search for a point insize the zone
            foreach (GetTimeZones geotimezone in _geotimezones)
            {
                foreach (GeoAPI.Geometries.IGeometry geometry in geotimezone.geometry)
                {
                    try
                    {
                        if(NetTopologySuite.Algorithm.Locate.SimplePointInAreaLocator.Locate(point, geometry).Equals(GeoAPI.Geometries.Location.Interior))
                        {
                            ret = geotimezone.timezone;
                            return ret;
                        }
                    }
                    catch { }
                }
            }
            
            double distance = 0;
            //set search distance for unfound point
            distance = 0.01;
            if (ret == "")
            {
                foreach (GetTimeZones geotimezone in _geotimezones)
                {
                    foreach (GeoAPI.Geometries.IGeometry geometry in geotimezone.geometry)
                    {
                        try
                        {
                            NetTopologySuite.Algorithm.Distance.PointPairDistance ptdist = new NetTopologySuite.Algorithm.Distance.PointPairDistance();
                            NetTopologySuite.Algorithm.Distance.DistanceToPoint.ComputeDistance(geometry, point, ptdist);
                            if (ptdist.Distance < distance)
                            {
                                ret = geotimezone.timezone;
                                return ret;
                            }
                        }
                        catch { }
                    }
                }
            }

            return ret;
        }
    }
}
