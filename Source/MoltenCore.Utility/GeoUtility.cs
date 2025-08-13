using MoltenCore.Data;
using MoltenCore.Data.DTO.Geo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace MoltenCore.Utility
{
    public class GeoUtility
    {
        public static class Directions
        {
            public static GoogleDirectionsResponse GetDirections(string from, string to, DateTime departing, string mode)
            {
                try
                {
                    var url = "https://maps.googleapis.com/maps/api/directions/json?key=" + Settings.Current().Platform.GoogleMapsApiKey;
                    url += "&origin=" + from;
                    url += "&destination=" + to;
                    url += "&mode=" + mode;

                    url += "&departure_time=" + departing.ConvertToUnixTimestamp().ToString();
                    url += "&alternatives=true";


                    var json = MakeRequest(url);
                    return JsonConvert.DeserializeObject<GoogleDirectionsResponse>(json);
                }
                catch (Exception e)
                {
                    return null;
                }
            }

            private static string MakeRequest(string url)
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                using (WebResponse resp = req.GetResponse())
                using (Stream respStream = resp.GetResponseStream())
                using (StreamReader reader = new StreamReader(respStream))
                {
                    return reader.ReadToEnd();
                }
            }


            public class ArrivalTime
            {
                public string text { get; set; }
                public string time_zone { get; set; }
                public double value { get; set; }
            }

            public class DepartureTime
            {
                public string text { get; set; }
                public string time_zone { get; set; }
                public double value { get; set; }
            }

            public class Distance
            {
                public string text { get; set; }
                public int value { get; set; }
            }

            public class Duration
            {
                public string text { get; set; }
                public int value { get; set; }
            }

            public class EndLocation
            {
                public double lat { get; set; }
                public double lng { get; set; }
            }

            public class StartLocation
            {
                public double lat { get; set; }
                public double lng { get; set; }
            }

            public class Polyline
            {
                public string points { get; set; }
            }



            public class Step
            {
                public Distance distance { get; set; }
                public Duration duration { get; set; }
                public EndLocation end_location { get; set; }
                public string html_instructions { get; set; }
                public Polyline polyline { get; set; }
                public StartLocation start_location { get; set; }
                public IList<Step> steps { get; set; }
                public string travel_mode { get; set; }
                public TransitDetails transit_details { get; set; }
                public string maneuver { get; set; }

                public override string ToString()
                {
                    var extra = "";
                    if (transit_details != null)
                    {
                        var agancy = "";
                        var name = transit_details.line.name;
                        if (name == null)
                        {
                            name = "";
                            if (transit_details.line.short_name != null)
                            {
                                name = transit_details.line.short_name;
                            }
                        }
                        if (transit_details.line.agencies != null && transit_details.line.agencies.Count > 0)
                        {
                            agancy = transit_details.line.agencies.First().name + " - ";
                        }
                        extra = transit_details.headsign + "(" + agancy + name + ")";
                    }
                    return html_instructions + extra;
                }
            }

            public class Location
            {
                public double lat { get; set; }
                public double lng { get; set; }
            }

            public class ArrivalStop
            {
                public Location location { get; set; }
                public string name { get; set; }
            }

            public class DepartureStop
            {
                public Location location { get; set; }
                public string name { get; set; }
            }

            public class Agency
            {
                public string name { get; set; }
                public string url { get; set; }
                public string phone { get; set; }
            }

            public class Vehicle
            {
                public string icon { get; set; }
                public string name { get; set; }
                public string type { get; set; }
                public string local_icon { get; set; }
            }

            public class Line
            {
                public IList<Agency> agencies { get; set; }
                public string color { get; set; }
                public string short_name { get; set; }
                public string text_color { get; set; }
                public Vehicle vehicle { get; set; }
                public string name { get; set; }
            }

            public class TransitDetails
            {
                public ArrivalStop arrival_stop { get; set; }
                public ArrivalTime arrival_time { get; set; }
                public DepartureStop departure_stop { get; set; }
                public DepartureTime departure_time { get; set; }
                public string headsign { get; set; }
                public Line line { get; set; }
                public int num_stops { get; set; }
            }


            public class Leg
            {
                public ArrivalTime arrival_time { get; set; }
                public DepartureTime departure_time { get; set; }
                public Distance distance { get; set; }
                public Duration duration { get; set; }
                public string end_address { get; set; }
                public EndLocation end_location { get; set; }
                public string start_address { get; set; }
                public StartLocation start_location { get; set; }
                public IList<Step> steps { get; set; }
                public IList<object> traffic_speed_entry { get; set; }
                public IList<object> via_waypoint { get; set; }
            }

            public class OverviewPolyline
            {
                public string points { get; set; }
            }
            public class GeocodedWaypoint
            {
                public string geocoder_status { get; set; }
                public string place_id { get; set; }
                public IList<string> types { get; set; }
            }

            public class Bounds
            {
                public Northeast northeast { get; set; }
                public Southwest southwest { get; set; }
            }
            public class Route
            {
                public Bounds bounds { get; set; }
                public string copyrights { get; set; }
                public IList<Leg> legs { get; set; }
                public OverviewPolyline overview_polyline { get; set; }
                public string summary { get; set; }
                public List<string> warnings { get; set; }
                public IList<object> waypoint_order { get; set; }
            }
            public class Northeast
            {
                public double lat { get; set; }
                public double lng { get; set; }
            }

            public class Southwest
            {
                public double lat { get; set; }
                public double lng { get; set; }
            }
            public class GoogleDirectionsResponse
            {
                public IList<GeocodedWaypoint> geocoded_waypoints { get; set; }
                public IList<Route> routes { get; set; }
                public string status { get; set; }


            }
        }
        public static class Places
        {
            public static LocationSearchModel PlaceSearch(double lat, double lng, string query)
            {
                try
                {
                    var url = "https://maps.googleapis.com/maps/api/place/textsearch/json?key=" + Settings.Current().Platform.GoogleMapsApiKey;

                    url += "&query=" + query;
                    url += "&location=" + lat + "," + lng;
                    url += "&language=en&region=UK";

                    var json = MakeRequest(url);
                    return JsonConvert.DeserializeObject<LocationSearchModel>(json);
                }
                catch
                {
                    return null;
                }
            }

            public static GeocodeResponse ReverseGeocode(LatLng location)
            {

                var url = string.Format("https://maps.googleapis.com/maps/api/geocode/json?latlng={0},{1}&key={2}", location.Latitude, location.Longitude, Settings.Current().Platform.GoogleMapsApiKey);
                var json = MakeRequest(url);
                return JsonConvert.DeserializeObject<GeocodeResponse>(json);
            }

            private static string MakeRequest(string url)
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                using (WebResponse resp = req.GetResponse())
                using (Stream respStream = resp.GetResponseStream())
                using (StreamReader reader = new StreamReader(respStream))
                {
                    return reader.ReadToEnd();
                }
            }

            public class LocationSearchModel
            {
                public IList<object> html_attributions { get; set; }
                public IList<LocationSearchResult> results { get; set; }
                public string status { get; set; }
            }

            public class Location
            {
                public double lat { get; set; }
                public double lng { get; set; }
            }

            public class OpeningHours
            {
                public bool open_now { get; set; }
            }

            public class Photo
            {
                public int height { get; set; }
                public IList<object> html_attributions { get; set; }
                public string photo_reference { get; set; }
                public int width { get; set; }
            }

            public class AltId
            {
                public string place_id { get; set; }
                public string scope { get; set; }
            }


            public class LocationSearchResult
            {
                public string formatted_address { get; set; }
                public Geometry geometry { get; set; }
                public string icon { get; set; }
                public string id { get; set; }
                public string name { get; set; }
                public OpeningHours opening_hours { get; set; }
                public IList<Photo> photos { get; set; }
                public string place_id { get; set; }
                public string scope { get; set; }
                public IList<AltId> alt_ids { get; set; }
                public string reference { get; set; }
                public IList<string> types { get; set; }
                public string vicinity { get; set; }
            }


            public class AddressComponent
            {
                public string long_name { get; set; }
                public string short_name { get; set; }
                public IList<string> types { get; set; }
            }

            public class Northeast
            {
                public double lat { get; set; }
                public double lng { get; set; }
            }

            public class Southwest
            {
                public double lat { get; set; }
                public double lng { get; set; }
            }

            public class Viewport
            {
                public Northeast northeast { get; set; }
                public Southwest southwest { get; set; }
            }

            public class Geometry
            {
                public Location location { get; set; }
                public string location_type { get; set; }
                public Viewport viewport { get; set; }
            }

            public class Result
            {
                public IList<AddressComponent> address_components { get; set; }
                public string formatted_address { get; set; }
                public Geometry geometry { get; set; }
                public string place_id { get; set; }
                public IList<string> types { get; set; }
            }

            public class GeocodeResponse
            {
                public IList<Result> results { get; set; }
                public string status { get; set; }
            }
        }
    }
}
