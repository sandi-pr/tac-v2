using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Geo
{
    public class GeoLineLayer
    {
        public GeoLineLayer() { Id = Guid.NewGuid().ToString(); }
        public GeoLineLayer(List<LatLng> points) { Points = points; Id = Guid.NewGuid().ToString(); }
        public string Color { get; set; } = "#3498db";
        public int Thickness { get; set; } = 3;
        public decimal Opacity { get; set; } = (decimal)1.0;
        public string Name { get; set; }
        public List<LatLng> Points { get; set; } = new List<LatLng>();
        public string Id { get; set; }

        public static GeoLineLayer FromEncodedString(string polylineString)
        {
            if (string.IsNullOrEmpty(polylineString)) throw new ArgumentNullException(nameof(polylineString));

            var polylineChars = polylineString.ToCharArray();
            var index = 0;

            var currentLat = 0;
            var currentLng = 0;
            var ret = new GeoLineLayer();
            while (index < polylineChars.Length)
            {
                // Next lat
                var sum = 0;
                var shifter = 0;
                int nextFiveBits;
                do
                {
                    nextFiveBits = polylineChars[index++] - 63;
                    sum |= (nextFiveBits & 31) << shifter;
                    shifter += 5;
                } while (nextFiveBits >= 32 && index < polylineChars.Length);

                if (index >= polylineChars.Length)
                    break;

                currentLat += (sum & 1) == 1 ? ~(sum >> 1) : (sum >> 1);

                // Next lng
                sum = 0;
                shifter = 0;
                do
                {
                    nextFiveBits = polylineChars[index++] - 63;
                    sum |= (nextFiveBits & 31) << shifter;
                    shifter += 5;
                } while (nextFiveBits >= 32 && index < polylineChars.Length);

                if (index >= polylineChars.Length && nextFiveBits >= 32)
                    break;

                currentLng += (sum & 1) == 1 ? ~(sum >> 1) : (sum >> 1);

                ret.Points.Add(new LatLng
                {
                    Longitude = Convert.ToDouble(currentLat) / 1E5,
                    Latitude = Convert.ToDouble(currentLng) / 1E5
                });
            }
            return ret;
        }

        public string ToEncodedString()
        {
            var str = new StringBuilder();

            var encodeDiff = (Action<int>)(diff =>
            {
                var shifted = diff << 1;
                if (diff < 0)
                    shifted = ~shifted;

                var rem = shifted;

                while (rem >= 0x20)
                {
                    str.Append((char)((0x20 | (rem & 0x1f)) + 63));

                    rem >>= 5;
                }

                str.Append((char)(rem + 63));
            });

            var lastLat = 0;
            var lastLng = 0;

            foreach (var point in Points)
            {
                var lat = (int)Math.Round(point.Latitude * 1E5);
                var lng = (int)Math.Round(point.Longitude * 1E5);

                encodeDiff(lat - lastLat);
                encodeDiff(lng - lastLng);

                lastLat = lat;
                lastLng = lng;
            }

            return str.ToString();
        }
    }

}