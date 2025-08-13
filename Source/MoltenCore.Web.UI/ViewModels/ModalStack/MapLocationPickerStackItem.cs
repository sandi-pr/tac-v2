using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL.Entities.Owned;
using MoltenCore.Web.UI.Components.Controls;
using MoltenCore.Data.DTO.Geo;
using System.Linq;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class MapLocationPickerStackItem : ModalStackItem
    {
        public MapLocationPickerStackItem(GeoLocation location) : base(null)
        {
            if (location == null) { location = new GeoLocation(); }
            MapLocation = location;
            Color = ColorType.Dark;
            ShowConfirmButton = false;
            CancelText = "Done";
            Size = SizeType.Large;
            OnCenterChanged = async (map, location) => {
                if (Marker == null)
                {
                    Marker = new MapComponent.MapMarker() { Location = location, Color = ColorType.Info, Icon = WebIcon.Duotone.MapPin , Draggable = true, OnLocationChanged = (map, loc)=> {
                        MapLocation.Latitiude = loc.Latitude;
                        MapLocation.Longitude = loc.Longitude;
                        Modal.UpdateUI();
                        Task.Run(delegate {
                            var loc = Utility.GeoUtility.Places.ReverseGeocode(new LatLng(MapLocation.Latitiude, MapLocation.Longitude));
                            MapLocation.Name = loc?.results?.FirstOrDefault().formatted_address;
                            Modal.UpdateUI();
                        });
                    } };
                    map.AddMarker(Marker);
                }

            };

            if (MapLocation.Name == null && MapLocation.Latitiude != 0 && MapLocation.Longitude != 0)
            {
                Task.Run(delegate {
                    var loc = Utility.GeoUtility.Places.ReverseGeocode(new LatLng(MapLocation.Latitiude, MapLocation.Longitude));
                    MapLocation.Name = loc?.results?.FirstOrDefault().formatted_address;
                    Modal?.UpdateUI();
                });
            }

        }

        public MapComponent.MapMarker Marker { get; set; }

        public Func<MapComponentBase, LatLng, Task> OnCenterChanged { get;set;}
        public MapComponent Map { get; set; }
        public GeoLocation MapLocation { get; set; } = new GeoLocation();

        public override string Title
        {
            get
            {
                return "Location Picker";
            }
        }

        public override async Task<object> AwaitResult()
        {
            object response = null;
            response = await Modal.ShowForResult();
            return response;
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            return new ModalConfirmResult() { Result = new AlertResponse(true), Success = true };
        }
    }
}
