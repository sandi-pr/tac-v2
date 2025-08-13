using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace MoltenCore.Data.DTO.Geo
{
    public class LatLng
    {

        public bool IsInPolygon(List<LatLng> poly)
        {
            var point = this;
            int i, j;
            bool c = false;
            for (i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
            {
                if ((((poly[i].Latitude <= point.Latitude) && (point.Latitude < poly[j].Latitude)) |
                    ((poly[j].Latitude <= point.Latitude) && (point.Latitude < poly[i].Latitude))) &&
                    (point.Longitude < (poly[j].Longitude - poly[i].Longitude) * (point.Latitude - poly[i].Latitude) / (poly[j].Latitude - poly[i].Latitude) + poly[i].Longitude))
                    c = !c;
            }
            return c;
        }

        public LatLng() { }
        public LatLng(double lat, double lon)
        {
            Latitude = lat;
            Longitude = lon;
        }

        public string ToGoogleString()
        {
            return Latitude + "," + Longitude;
        }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool IsDefault
        {
            get
            {
                return Latitude == 0 && Longitude == 0;
            }
        }

        public double DistanceFromInKM(double lat2, double lon2)
        {
            return DistanceFromInKM(new LatLng(lat2, lon2));
        }


        public double DistanceFromInKM(LatLng from)
        {
            //returns km
            double theta = Longitude - from.Longitude;
            double dist = Math.Sin(deg2rad(Latitude)) * Math.Sin(deg2rad(from.Latitude)) + Math.Cos(deg2rad(Latitude)) * Math.Cos(deg2rad(from.Latitude)) * Math.Cos(deg2rad(theta));
            dist = Math.Acos(dist);
            dist = rad2deg(dist);
            dist = dist * 60 * 1.1515;

            dist = dist * 1.609344;

            return (dist);
        }

        private double deg2rad(double deg)
        {
            return (deg * Math.PI / 180.0);
        }

        private double rad2deg(double rad)
        {
            return (rad / Math.PI * 180.0);
        }
    }

    public class GeoBound
    {
        public class MapPoint
        {
            public double Longitude { get; set; } // In Degrees
            public double Latitude { get; set; } // In Degrees
        }

        public class BoundingBox
        {
            public MapPoint MinPoint { get; set; }
            public MapPoint MaxPoint { get; set; }
        }

        // Semi-axes of WGS-84 geoidal reference
        private const double WGS84_a = 6378137.0; // Major semiaxis [m]
        private const double WGS84_b = 6356752.3; // Minor semiaxis [m]

        // 'halfSideInKm' is the half length of the bounding box you want in kilometers.
        public static BoundingBox GetBoundingBox(MapPoint point, double halfSideInKm)
        {
            // Bounding box surrounding the point at given coordinates,
            // assuming local approximation of Earth surface as a sphere
            // of radius given by WGS84
            var lat = Deg2rad(point.Latitude);
            var lon = Deg2rad(point.Longitude);
            var halfSide = 1000 * halfSideInKm;

            // Radius of Earth at given latitude
            var radius = WGS84EarthRadius(lat);
            // Radius of the parallel at given latitude
            var pradius = radius * Math.Cos(lat);

            var latMin = lat - halfSide / radius;
            var latMax = lat + halfSide / radius;
            var lonMin = lon - halfSide / pradius;
            var lonMax = lon + halfSide / pradius;

            return new BoundingBox
            {
                MinPoint = new MapPoint { Latitude = Rad2deg(latMin), Longitude = Rad2deg(lonMin) },
                MaxPoint = new MapPoint { Latitude = Rad2deg(latMax), Longitude = Rad2deg(lonMax) }
            };
        }

        public static BoundingBox FromPoints(List<LatLng> locations)
        {
            var points = locations.Select(s => new PointF((float)s.Latitude, (float)s.Longitude));
            var x_query = from PointF p in points select p.X;
            float xmin = x_query.Min();
            float xmax = x_query.Max();

            var y_query = from PointF p in points select p.Y;
            float ymin = y_query.Min();
            float ymax = y_query.Max();

            return new BoundingBox() { 
                MinPoint = new MapPoint() { Latitude = xmin, Longitude = ymin },
                 MaxPoint = new MapPoint() { Latitude = xmax, Longitude = ymax }
            };
        }

        public static BoundingBox GetBoundingBox(LatLng a, LatLng b)
        {
            return new BoundingBox
            {
                MinPoint = new MapPoint { Latitude = a.Latitude, Longitude = a.Longitude },
                MaxPoint = new MapPoint { Latitude = b.Latitude, Longitude = b.Longitude }
            };
        }

        // degrees to radians
        private static double Deg2rad(double degrees)
        {
            return Math.PI * degrees / 180.0;
        }

        // radians to degrees
        private static double Rad2deg(double radians)
        {
            return 180.0 * radians / Math.PI;
        }

        // Earth radius at a given latitude, according to the WGS-84 ellipsoid [m]
        private static double WGS84EarthRadius(double lat)
        {
            // http://en.wikipedia.org/wiki/Earth_radius
            var An = WGS84_a * WGS84_a * Math.Cos(lat);
            var Bn = WGS84_b * WGS84_b * Math.Sin(lat);
            var Ad = WGS84_a * Math.Cos(lat);
            var Bd = WGS84_b * Math.Sin(lat);
            return Math.Sqrt((An * An + Bn * Bn) / (Ad * Ad + Bd * Bd));
        }
    }
}
