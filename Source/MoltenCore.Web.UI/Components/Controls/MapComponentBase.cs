using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using MoltenCore.Data.DTO.Geo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web.UI.Components.Controls
{
    public class MapComponentBase : BaseComponent
    {
        [Parameter]
        public LatLng CenterPoint { get; set; }
        public double VisibleKM { get; private set; }

        [Parameter]
        public double Zoom { get; set; } = 7;

        [Parameter]
        public bool Controls { get; set; } = true;


        public async Task SetZoom(double zoom)
        {
            if (JSRuntime == null) { return; }
            await JSRuntime.InvokeVoidAsync("setMapZoom", ContainerId, zoom);
            Zoom = zoom;
        }

        public async Task ZoomIn()
        {
            var zoom = Zoom + 1;
            if (zoom > 22)
            {
                zoom = 22;
            }
            SetZoom(zoom);
        }

        public async Task ZoomOut()
        {
            var zoom = Zoom - 1;
            if (zoom < 0)
            {
                zoom = 0;
            }
            SetZoom(zoom);
        }

        public async Task SetCenter(LatLng center)
        {
            if (JSRuntime == null) { return; }
            await JSRuntime.InvokeVoidAsync("setMapCenter", ContainerId, center);
            CenterPoint = center;
        }

        [Parameter]
        public Func<MapComponentBase, LatLng, Task> OnCenterChanged { get; set; }

        [Parameter]
        public Func<MapComponentBase, MapMarker, Task> OnMarkerClicked { get; set; }

        [Parameter]
        public Func<MapComponentBase, MapLine, Task> OnLineClicked { get; set; }

        [Parameter]
        public Func<MapComponentBase, double, Task> OnZoomChanged { get; set; }

        [Parameter]
        public Func<MapComponentBase, double, Task> OnBoundsChanged { get; set; }


        public List<MapMarker> Markers = new List<MapMarker>();
        public List<MapShape> Shapes = new List<MapShape>();
        public List<MapLine> Lines = new List<MapLine>();

        public class MapShape
        {
            public string Id { get; set; }
            public string Background { get; set; }
            public string BorderColor { get; set; }
            public int BorderWidth { get; set; }
        }

        public class MapLine
        {
            public MapLine()
            {
                Id = Guid.NewGuid().ToString();
            }

            public MapComponentBase Map { get; set; }
            public object Context { get; set; }
            public string Id { get; set; }
            public List<LatLng> Points { get; set; }
            public int Thickness { get; set; }
            public decimal Opacity { get; set; }
            public string Color { get; set; }
            public string Title { get; set; }

            public Action<MapComponentBase> OnClick { get; set; } = delegate { };

            public bool OnScreen
            {
                get
                {
                    if (Map == null) { return false; }
                    var center = Map.CenterPoint;
                    var dist = Map.VisibleKM;
                    return Points.Where(w => w.DistanceFromInKM(center) < (dist * 1.25)).Any();
                }
            }

            public void Clicked()
            {
                if (OnClick != null)
                {
                    OnClick(Map);
                }
            }

            public void Remove()
            {
                Map.RemoveLine(this);
            }
        }

        public class MapMarker
        {
            public MapMarker()
            {
                Id = Guid.NewGuid().ToString();
            }

            public MapComponentBase Map { get; set; }
            public object Context { get; set; }
            public string Id { get; set; }
            public LatLng Location { get; set; }
            public string Image { get; set; }
            public WebIcon Icon { get; set; } = WebIcon.Duotone.mapmarker;
            public bool Pulse { get; set; } = true;
            public MoltenCore.Constants.Enums.ColorType Color { get; set; } = Constants.Enums.ColorType.Info;
            public string Title { get; set; }
            public bool Draggable { get; set; }

            public Action<MapComponentBase> OnClick { get; set; } = delegate { };
            public Action<MapComponentBase, LatLng> OnLocationChanged { get; set; } = delegate { };

            public bool OnScreen
            {
                get
                {
                    if (Map == null) { return false; }
                    var center = Map.CenterPoint;
                    var dist = Map.VisibleKM;
                    var mydist = center.DistanceFromInKM(Location);
                    if (mydist < (dist * 1.25))
                    {
                        return true;
                    }
                    return false;
                }
            }

            public void Clicked()
            {
                if (OnClick != null)
                {
                    OnClick(Map);
                }
            }

            public void LocationChanged(LatLng loc)
            {
                Location = loc;
                if (OnLocationChanged != null)
                {
                    OnLocationChanged(Map, loc);
                }
            }

            public void Move(LatLng loc)
            {
                if (Map != null)
                {
                    Map.MoveMarker(this, loc);
                }
            }

            public void Remove()
            {
                Map.RemoveMarker(this);
            }
        }

        public bool HasMarkerWithContext(object context)
        {
            return Markers.Where(w => w.Context == context).Any();
        }

        public bool HasLineWithContext(object context)
        {
            var ret =  Lines.Where(w => w.Context.ToString() == context.ToString()).Any();
            return ret;
        }

        public async Task AddLine(MapLine line)
        {
            await AddLines(new List<MapLine>() { line });
        }

        public async Task AddLines(List<MapLine> lines)
        {
            if (!lines.Any()) { return; }
            var toAdd = lines.ToList();
            if (JSRuntime == null) { return; }
            try
            {
                foreach (var m in lines)
                {
                    if (Lines.Where(w => w.Context == m.Context).Any())
                    {
                        toAdd.Remove(m);
                    }
                    else
                    {
                        m.Map = this;
                    }
                }

                var ret = toAdd.Select(s => new 
                { 
                    s.Id, 
                    s.Color,
                    s.Thickness,
                    s.Opacity, 
                    s.Title,
                    Polyline = new GeoLineLayer(s.Points).ToEncodedString()
                });
                await JSRuntime.InvokeVoidAsync("addMapLines", ContainerId, Newtonsoft.Json.JsonConvert.SerializeObject(ret));
                Lines.AddRange(lines);
            }
            catch (Exception e)
            {
            }
        }

        public async Task AddMarker(MapMarker marker)
        {
            await AddMarkers(new List<MapMarker>() { marker });
        }

        public async Task AddMarkers(List<MapMarker> markers)
        {
            if (!markers.Any()) { return; }
            var toAdd = markers.ToList();
            if (JSRuntime == null) { return; }
            try
            {
                foreach (var m in markers)
                {
                    if (Markers.Where(w => w.Context == m.Context).Any())
                    {
                        toAdd.Remove(m);
                    }
                    else
                    {
                        m.Map = this;
                    }
                }

                var ret = toAdd.Select(s => new { s.Id, Lat = s.Location.Latitude, Lon = s.Location.Longitude, s.Draggable, Html = HtmlMarker(s) });
                await JSRuntime.InvokeVoidAsync("addMapMarkers", ContainerId, Newtonsoft.Json.JsonConvert.SerializeObject(ret));
                Markers.AddRange(markers);
            }
            catch (Exception e)
            {
            }
        }

        public string HtmlMarker(MapMarker marker)
        {
            var pulse = "<div class='pulse'></div>";
            var html = "<div style='width:50px;height:50px;' title='' data-placement='top' data-provide='tooltip' data-original-title='" + marker.Title + "' class='pin-outer'><div style='transform: rotate(-45deg)!important;' class='pin pin-" + marker.Color.ToString().ToLower() + "'><div class='pin-inner'><i class='" + marker.Icon.CssClass + "'></i></div></div>[pulse]</div>";
            if (marker.Pulse) { html = html.Replace("[pulse]", pulse); } else { html = html.Replace("[pulse]", ""); }
            return html;
        }

        public async Task RemoveOffScreenMarkers()
        {
            var off = Markers.Where(w => !w.OnScreen);
            await RemoveMarkers(off);
        }

        public async Task RemoveOffScreenLines()
        {
            var off = Lines.Where(w => !w.OnScreen);
            await RemoveLines(off);
        }

        public async Task RemoveMarkers(IEnumerable<MapMarker> markers)
        {
            if (JSRuntime == null) { return; }
            var s = String.Join(",", markers.Select(s => s.Id));
            foreach (var m in markers.ToList())
            {
                if (Markers.Contains(m)) { Markers.Remove(m); }
            }
            await JSRuntime.InvokeVoidAsync("removeMapMarkers", s);
        }

        public async Task MoveMarker(MapMarker marker, LatLng loc)
        {
            if (JSRuntime == null) { return; }
            await JSRuntime.InvokeVoidAsync("moveMapMarker", marker.Id, loc.Latitude, loc.Longitude);
            marker.Location = loc;
        }

        public async Task RemoveMarker(MapMarker marker)
        {
            if (JSRuntime == null) { return; }
            Markers.Remove(marker);
            await JSRuntime.InvokeVoidAsync("removeMapMarker", marker.Id);
            marker.Map = null;
        }

        public async Task RemoveLines(IEnumerable<MapLine> lines)
        {
            if (JSRuntime == null) { return; }
            var s = String.Join(",", lines.Select(s => s.Id));
            foreach (var m in lines.ToList())
            {
                if (Lines.Contains(m)) { Lines.Remove(m); }
            }
            await JSRuntime.InvokeVoidAsync("removeMapLines", s);
        }

        public async Task RemoveLine(MapLine line)
        {
            if (JSRuntime == null) { return; }
            Lines.Remove(line);
            await JSRuntime.InvokeVoidAsync("removeMapLine", line.Id);
            line.Map = null;
        }

        public async Task EventTriggered(Events type, string data)
        {
            switch (type)
            {
                case (Events.OnCenterChanged):
                    HandleOnCenterChanged(LatLngFromString(data));
                    break;
                case (Events.OnMarkerClicked):
                    var marker = Markers.FirstOrDefault(s => s.Id == data);
                    if (marker != null)
                    {
                        HandleOnMarkerClicked(marker);
                    }
                    break;
                case (Events.OnLineClicked):
                    var line = Lines.SingleOrDefault(s => s.Id == data);
                    if (line != null)
                    {
                        HandleOnLineClicked(line);
                    }
                    break;
                case (Events.OnZoomChanged):
                    HandleOnZoomChanged(double.Parse(data));
                    break;
                case (Events.OnBoundsChanged):
                    HandleOnBoundsChanged(double.Parse(data));
                    break;
                case (Events.OnMarkerDragged):
                    HandleOnMarkerDragged(data);
                    break;
            }
        }

        public bool LocationIsInView(LatLng loc)
        {
            var dist = loc.DistanceFromInKM(CenterPoint);
            if (dist < VisibleKM)
            {
                return true;
            }
            return false;
        }

        public LatLng LatLngFromString(string data)
        {
            try
            {
                return new LatLng(double.Parse(data.Split(',')[0]), double.Parse(data.Split(',')[1]));
            }
            catch { return new LatLng(); }
        }

        public async Task HandleOnCenterChanged(LatLng center)
        {
            CenterPoint = center;
            if (OnCenterChanged != null) { OnCenterChanged(this, center); }
        }
        public async Task HandleOnMarkerClicked(MapMarker marker)
        {
            marker.Clicked();
            if (OnMarkerClicked != null) { OnMarkerClicked(this, marker); }
        }
        public async Task HandleOnLineClicked(MapLine line)
        {
            if (OnLineClicked != null) { OnLineClicked(this, line); }
        }
        public async Task HandleOnBoundsChanged(double km)
        {
            VisibleKM = km;
            if (OnBoundsChanged != null) { OnBoundsChanged(this, km); }
        }
        public async Task HandleOnMarkerDragged(string data)
        {
            var split = data.Split(',');
            var id = split[0];
            var lat = double.Parse(split[1]);
            var lon = double.Parse(split[2]);
            var marker = Markers.SingleOrDefault(s => s.Id == id);
            if (marker != null)
            {
                marker.LocationChanged(new LatLng(lat, lon));
            }
        }
        public async Task HandleOnZoomChanged(double zoom)
        {
            Zoom = zoom;
            if (OnZoomChanged != null) { OnZoomChanged(this, zoom); }
        }

        [Parameter]
        public MapMode Mode { get; set; } = MapMode.Standard;

        public enum MapMode
        {
            Standard,
            LocationPicker
        }

        public enum Events
        {
            OnCenterChanged,
            OnMarkerClicked,
            OnLineClicked,
            OnShapeClicked,
            OnZoomChanged,
            OnBoundsChanged,
            OnMarkerDragged
        }

        public string ContainerId = Guid.NewGuid().ToString();

        protected override Task OnInitializedAsync()
        {
            return base.OnInitializedAsync();
        }

        bool MapHasSetup = false;
        protected override void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);
            if (HasLoaded && !MapHasSetup)
            {
                SetupMap();
            }
        }

        public async Task SetupMap()
        {
            if (JSRuntime == null) { return; }
            MapHasSetup = true;
            await JSRuntime.InvokeVoidAsync("initGoogleMap", ContainerId, CenterPoint?.Latitude ?? 0, CenterPoint?.Longitude ?? 0, Zoom);
        }
    }
}
