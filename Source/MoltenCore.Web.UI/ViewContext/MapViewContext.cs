using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.DynamicLinq;
using MoltenCore.Data.SQL;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using System.Linq.Dynamic.Core.CustomTypeProviders;
using System.Runtime.CompilerServices;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Logic;
using MoltenCore.Attributes;
using MoltenCore.Utility;
using System.IO;
using CsvHelper;
using System.Globalization;
using MoltenCore.Web.Security;
using MoltenCore.Constants;
using MoltenCore.Data;
using MoltenCore.Data.SQL.Entities.Owned;
using MoltenCore.Data.DTO.Geo;
using MoltenCore.Web.UI.Components.Controls;
using MoltenCore.Constants.Enums;
using System.Diagnostics;

namespace MoltenCore.Web.UI.ViewContext
{
    public class MapViewContext
    {

        public string CurrentId = "";
        private string BuildTitle(MultiModeModel model, object item, PropertyInfo prop)
        {
            if (model.Fields.Count == 1) { return item.ToString(); }
            return prop.Meta().DisplayName + "   " + Environment.NewLine + item.ToString();
        }

        
        public List<MultiModeModel> MultiModeModels { get; set; } = new List<MultiModeModel>();
        ISessionService Session { get; set; }
        public MapViewContext(string fields, IQueryable<object> models, Type dataType, ISessionService session)
        {
            Session = session;
            MultiModeModels.Add(new MultiModeModel(fields, models,dataType));
            Session = session;
        }

        public MapViewContext(List<MultiModeModel> models, ISessionService session)
        {
            Session = session;
            MultiModeModels = models;
        }

        public enum MapViewMode
        {
            SingleType,
            MultiType
        }
        LatLng LastCenter = new LatLng();
        bool Drawing = false;
        int Draws = 0;
        public async Task DrawLayers(MapComponentBase map)
        {
            if (LastCenter.Latitude == map.CenterPoint.Latitude && map.CenterPoint.Longitude == LastCenter.Longitude) { return; }
            LastCenter = map.CenterPoint;
            Draws++;
            var draw = Draws;
            Trace.WriteLine("Map View context: Draw #" + Draws);
            CurrentId = Guid.NewGuid().ToString();
            var loopmsg = false;
            while(Drawing)
            {
                if (!loopmsg) { Trace.WriteLine("Map View context: Waiting for Draw"); loopmsg = true; }
                await Task.Delay(1);
            }
            if (loopmsg) { Trace.WriteLine("Map View context: Finished waiting for Draw"); }
            Drawing = true;
            var currentid = CurrentId;
            var box = GeoBound.GetBoundingBox(new GeoBound.MapPoint() { Longitude = map.CenterPoint.Longitude, Latitude = map.CenterPoint.Latitude }, (map.VisibleKM * 1.25) / 2);
            
            try
            {
                foreach (var model in MultiModeModels)
                {
                    foreach (var field in model.Fields)
                    {
                        Trace.WriteLine("Map View context: Drawing " + model.DataType.Name + ":" + field );
                        if (currentid != CurrentId)
                        {
                            Trace.WriteLine("Map View context: Release control of draw call");
                            Drawing = false;
                            return;
                        }
                        var fieldProperty = model.DataType.GetProperty(field);
                        if (fieldProperty.PropertyType == typeof(GeoLines))
                        {
                            await DrawGeoLines(model, map, field, currentid, box);
                        }
                        if (fieldProperty.PropertyType == typeof(GeoLocation))
                        {
                            await DrawGeoLocations(model, map, field, currentid, box);
                        }
                        Trace.WriteLine("Map View context: Finished Drawing " + model.DataType.Name + ":" + field);
                    }
                }
            }
            catch
            {

            }
            Drawing = false;
            Trace.WriteLine("Map View context: Draw #" + draw + " Pins:" + map.Markers.Count + " Lines:" + map.Lines.Count);
        }


        /*
         *         public double MinPointLat { get; set; }
        public double MinPointLon { get; set; }

        public double MaxPointLat { get; set; }
        public double MaxPointLon { get; set; }
         * */
        public async Task DrawGeoLines(MultiModeModel model, MapComponentBase map, string field, string currentid, GeoBound.BoundingBox box)
        {
            try
            {
                var nesw = model.Data.CastReflected(model.DataType).Where(field + ".MinPointLat >= " + box.MinPoint.Latitude + " AND " + field + ".MinPointLat <= " + box.MaxPoint.Latitude + " AND "+ field + ".MaxPointLat >= " + box.MinPoint.Latitude + " AND " + field + ".MaxPointLat <= " + box.MaxPoint.Latitude).
                    Where(field + ".MinPointLon >= " + box.MinPoint.Longitude + " AND " + field + ".MinPointLon <= " + box.MaxPoint.Longitude + " AND " + field + ".MaxPointLon >= " + box.MinPoint.Longitude + " AND " + field + ".MaxPointLon <= " + box.MaxPoint.Longitude);//.Where("!@0.Contains(Id)", current);
                nesw = model.Data;
                var toAdd = new List<MapComponent.MapLine>();
                foreach (var item in nesw)
                {
                    if (currentid != CurrentId)
                    {
                        return;
                    }
                    var loc = item.GetType().GetProperty(field).GetValue(item) as GeoLines;
                    if(loc != null)
                    {
                        var lines = loc.Lines;
                        foreach(var line in lines)
                        {
                            //if(lineisinview)
                           // {
                                if (!map.HasLineWithContext(line.Id))
                                {
                                    toAdd.Add(new MapComponent.MapLine()
                                    {
                                        Context = line.Id,
                                        Title = line.Name,
                                        Id = (item as BaseEntity).Id.ToString(),
                                        Color = line.Color,
                                        Thickness = line.Thickness,
                                        Opacity = line.Opacity,
                                         Points = line.Points,
                                        OnClick = (map) =>
                                        {
                                            if (item is BaseEntity)
                                            {
                                                map.EntityDetails((item as BaseEntity));
                                            }
                                        },

                                    });

                                }
                           // }
                        }
                    }

                    if (toAdd.Count > 30)
                    {
                        await map.AddLines(toAdd);
                        toAdd.Clear();
                    }
                }
                await map.AddLines(toAdd);


                map.RemoveOffScreenLines();
            }
            catch
            {

            }

        }

        public async Task DrawGeoLocations(MultiModeModel model, MapComponentBase map, string field, string currentid, GeoBound.BoundingBox box)
        {
            var colors = new List<ColorType>() { ColorType.Info, ColorType.Success, ColorType.Purple, ColorType.Primary, ColorType.Pink };
            try
            {
                var color = colors[model.Fields.IndexOf(field)];
                var prop = model.DataType.GetProperty(field);
                var iconProvider = prop.GetCustomAttribute(typeof(MapIconProvider));

                var current = map.Markers.Select(s => (s.Context as BaseEntity)).Where(w => w.GetProperty<GeoLocation>(field).ToLatLng().DistanceFromInKM(map.CenterPoint) < (map.VisibleKM * 1.25)).Select(s => s.Id).ToList();
                var nesw = model.Data.CastReflected(model.DataType).Where(field + ".Latitiude >= " + box.MinPoint.Latitude + " AND " + field + ".Latitiude <= " + box.MaxPoint.Latitude).Where(field + ".Longitude >= " + box.MinPoint.Longitude + " AND " + field + ".Longitude <= " + box.MaxPoint.Longitude);//.Where("!@0.Contains(Id)", current);
                var draggable = false;
                if(nesw.Count() > 300 && map.Zoom < 17)
                {
                    return;
                }
                if (!prop.IsReadOnly())
                {
                    if (prop.HasWritePermission(map.Session))
                    {
                        //draggable = true;
                    }
                }
                var toAdd = new List<MapComponent.MapMarker>();
                foreach (var item in nesw)
                {
                    if (currentid != CurrentId)
                    {
                        return;
                    }
                    var loc = item.GetType().GetProperty(field).GetValue(item) as GeoLocation;
                    if (loc != null && map.LocationIsInView(loc.ToLatLng()))
                    {
                        if (!map.HasMarkerWithContext(item))
                        {
                            var icon = WebIcon.FromString(prop.Meta().Icon);
                            toAdd.Add(new MapComponent.MapMarker()
                            {
                                Context = item,
                                Title = BuildTitle(model, item, prop),
                                Location = loc.ToLatLng(),
                                Id = (item as BaseEntity).Id.ToString(),
                                Icon = icon,
                                Draggable = draggable,
                                Color = color,
                                OnClick = (map) =>
                                {
                                    if (item is BaseEntity)
                                    {
                                        map.EntityDetails((item as BaseEntity));
                                    }
                                },

                            });

                        }
                    }
                    if (toAdd.Count > 30)
                    {
                        await map.AddMarkers(toAdd);
                        toAdd.Clear();
                    }
                }
                await map.AddMarkers(toAdd);


                map.RemoveOffScreenMarkers();
            }
            catch (Exception e)
            {
                var x = "";
            }
        }

        public class MultiModeModel
        {
            public MultiModeModel(string fields, IQueryable<object> models, Type dataType)
            {
                Fields = fields.Split(',').ToList();
                Data = models;
                DataType = dataType;
            }
            Type _datatype;
            public Type DataType
            {
                get
                {
                    if (_datatype == null)
                    {
                        if (Data != null && Data.Any())
                        {
                            _datatype = Data.First().GetType();
                        }
                    }
                    return _datatype;
                }
                set
                {
                    _datatype = value;
                }
            }
            public List<string> Fields { get; set; }
            public IQueryable<object> Data { get; set; }
        }
    }
}
