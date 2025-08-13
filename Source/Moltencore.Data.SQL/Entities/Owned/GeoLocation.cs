using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Data.DTO;

namespace MoltenCore.Data.SQL.Entities.Owned
{
    [Owned]
    public class GeoLocation : IDataStoreEntity
    {
        public double Latitiude { get; set; }
        public double Longitude { get; set; }
        [MaxLength(255)]
        public string Name { get; set; }

        public bool Zero()
        {
            return Latitiude == 0 && Longitude == 0;
        }

        public MoltenCore.Data.DTO.Geo.LatLng ToLatLng()
        {
            return new DTO.Geo.LatLng(Latitiude, Longitude);
        }

        public override string ToString()
        {
            return Latitiude + "," + Longitude;
        }

        public GeoLocation Copy()
        {
            return new GeoLocation() { 
                Latitiude = Latitiude,
                Longitude = Longitude,
                 Name = Name,
            };
        }
    }
}
