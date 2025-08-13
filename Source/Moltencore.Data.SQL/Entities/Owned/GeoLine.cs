using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Geo;
using Newtonsoft.Json;
using static MoltenCore.Data.DTO.Geo.GeoBound;

namespace MoltenCore.Data.SQL.Entities.Owned
{
    [Owned]
    public class GeoLines : IDataStoreEntity
    {
        public string EnocdedData { get; set; }
        public int Count { get; set; }
        public decimal Kilometers { get; set; }
        public double MinPointLat { get; set; }
        public double MinPointLon { get; set; }

        public double MaxPointLat { get; set; }
        public double MaxPointLon { get; set; }

        private List<GeoLineLayer> _Lines;
        [NotMapped]
        public List<GeoLineLayer> Lines
        {
            get
            {
                if (_Lines != null) { return _Lines; }
                LoadValue();
                return _Lines;
            }
        }

        private void LoadValue()
        {
            try
            {
                if (EnocdedData == null || EnocdedData.Length == 0) { _Lines = new List<GeoLineLayer>(); }
                var list = JsonConvert.DeserializeObject<List<string>>(EnocdedData);
                var ret = new List<GeoLineLayer>();
                foreach (var item in list)
                {
                    var split = item.Split("!|!|!|!|!|!", StringSplitOptions.None);
                    var n = GeoLineLayer.FromEncodedString(split.Last());
                    n.Name = split.First();
                    n.Id = split[1];
                    n.Color = split[2];
                    n.Thickness = int.Parse(split[3]);
                    n.Opacity = decimal.Parse(split[4]);
                    ret.Add(n);
                }
                _Lines = ret;
                Count = ret.Count;
            }
            catch(Exception e)
            {
                _Lines = new List<GeoLineLayer>();
                Count = 0;
            }
        }

        public void SetValue(GeoLineLayer line)
        {
            SetValue(new List<GeoLineLayer>() { line });
        }

        public void SetValue(List<GeoLineLayer> lines)
        {
            var bounds = GeoBound.FromPoints(lines.SelectMany(s => s.Points).ToList());
            MinPointLat = bounds.MinPoint.Latitude;
            MinPointLon = bounds.MinPoint.Longitude;

            MaxPointLat = bounds.MaxPoint.Latitude;
            MaxPointLon = bounds.MaxPoint.Longitude;
            Kilometers = 0;
            LatLng last = null;
            foreach(var point in lines.SelectMany(s => s.Points))
            {
                if(last != null)
                {
                    Kilometers += (decimal)last.DistanceFromInKM(point);
                }
                last = point;
            }

            var ret = lines.Select(line => line.Name + "!|!|!|!|!|!" + line.Id + "!|!|!|!|!|!" + line.Color + "!|!|!|!|!|!" + line.Thickness + "!|!|!|!|!|!" + line.Opacity + "!|!|!|!|!|!" + line.ToEncodedString());
            var json = JsonConvert.SerializeObject(ret);
            EnocdedData = json;
        }

        public override string ToString()
        {
            return "Map Line";
        }

        public GeoLines Copy()
        {
            return new GeoLines()
            {
                Count = Count,
                EnocdedData = EnocdedData,
                _Lines = _Lines.ToList()
            };
        }
    }
}
