using ChartJs.Blazor.ChartJS.BarChart;
using ChartJs.Blazor.ChartJS.LineChart;
using ChartJs.Blazor.ChartJS.PieChart;
using ChartJs.Blazor.ChartJS.PolarAreaChart;
using ChartJs.Blazor.Charts;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Logic;
using MoltenCore.Utility;
using MoltenCore.Web.UI.Components.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static MoltenCore.Web.UI.ChartHelpers;

namespace MoltenCore.Web.UI.ViewContext
{
    public class DashboardViewContext
    {
        public List<DashboardGroup> Groups { get; set; } = new List<DashboardGroup>();
        public bool ShowBenchmark = false;
        public DashboardViewComponent View { get; set; }
        public DateTime StartedLaunch = DateTime.Now;
        public DateTime EndedLaunch = DateTime.Now;
        public bool DataLoaded = false;
        Dictionary<DashboardItem, DashboardItemContext> ItemContexts = new Dictionary<DashboardItem, DashboardItemContext>();

        public DashboardItemContext GetItemContext(DashboardItem item)
        {
            if (ItemContexts.ContainsKey(item)) { return ItemContexts[item]; }
            return null;
        }
        public async Task LoadData()
        {
            DataLoaded = true;
            var completedDatas = new System.Collections.Concurrent.ConcurrentBag<bool>();
            var items = Groups.SelectMany(s => s.Columns).SelectMany(s => s.Items).ToList();
            foreach (var widget in items)
            {
                var item = new DashboardItemContext()
                {
                    IsLoading = true,
                    Item = widget,
                    Index = items.IndexOf(widget) * 1000
                };
                ItemContexts[widget] = item;

                string defaultOption = null;
                if (item.Item is DashboardCounterGroupChart)
                {
                    defaultOption = (item.Item as DashboardCounterGroupChart).Options.FirstOrDefault();
                }
                item.CurrentOption = defaultOption;
                Task.Run(async delegate
                {
                    try
                    {
                        var start = DateTime.Now;

                        var data = await item.Item.GetData(View.Session, item.CurrentOption);
                        var end = DateTime.Now;
                        var time = end - start;
                        completedDatas.Add(true);
                        View.Invoke(delegate
                        {
                            item.Data = data;
                            item.DataLoadTime = time;
                            item.IsLoading = false;
                        });
                    }
                    catch (Exception e)
                    {
                        var x = "";
                        item.Failed = true;
                        completedDatas.Add(true);
                    }
                });

            }
            var last = 0;
            var finished = new List<DashboardItem>();
            while (completedDatas.Count < items.Count)
            {
                await View.UpdateUI();
                await Task.Delay(100);
            }
            EndedLaunch = DateTime.Now;
            await View.UpdateUI();
        }
    }
    public class DashboardItemContext
    {
        public DashboardItem Item { get; set; }
        public TimeSpan DataLoadTime { get; set; }
        public object Data { get; set; }
        public bool IsLoading { get; set; }
        public bool Failed { get; set; }
        ChartJsPieChart _p;
        public ChartJsPieChart Pie
        {
            get
            {
                return _p;
            }
            set
            {
                _p = value;
            }
        }
        public PieConfig PieConfig { get; set; }

        public ChartJsPieChart Doughnut { get; set; }
        public PieConfig DoughnutConfig { get; set; }

        public ChartJsLineChart Line { get; set; }
        public LineConfig LineConfig { get; set; }

        public ChartJsBarChart Bar { get; set; }
        public BarConfig BarConfig { get; set; }

        public ChartJsBarChart StackedBar { get; set; }
        public BarConfig StackedBarConfig { get; set; }


        public ChartJsPolarAreaChart Polar { get; set; }
        public PolarAreaConfig PolarConfig { get; set; }

        public ChartJsRadarChart Radar { get; set; }
        public object RadarConfig { get; set; }

        public ChartJsScatterChart Scatter { get; set; }
        public object ScatterConfig { get; set; }

        public ChartJsBubbleChart Bubble { get; set; }
        public object BubbleConfig { get; set; }

        public EYDateDisplayType EYDateMode { get; set; }
        public CountGroupDisplayType CountGroupMode { get; set; }

        public int Index = 0;
        public bool Changed = true;

        public string CurrentOption { get; set; }

        public enum EYDateDisplayType
        {
            LineChart,
            StackedBarChart,
            BarChart,
            BarChartHorizontal
        }

        public enum CountGroupDisplayType
        {
            Pie,
            Doughnut,
            Bar,
            BarHorizontal,
            Polar
        }
    }

    public class DashboardCounterGroupChart : DashboardItem
    {
        public DashboardCounterGroupChart(string id) : base(id) { }
        public Func<ISessionService, string, CountGroupModel> DataProvider { get; set; }
        public List<string> Options { get; set; } = new List<string>();
        public override async Task<object> GetData(ISessionService service, string option, BaseEntity entity = null)
        {
            if (DataProvider != null)
            {
                return DataProvider(service, option);
            }
            return null;
        }
    }

    public class DashboardTableDataSource
    {
        public List<object> Models { get; set; } = new List<object>();
        public string Fields { get; set; } = "";
    }

    public class DashboardXYDateTimeChart : DashboardItem
    {
        public DashboardXYDateTimeChart(string id) : base(id) { }
        public Func<ISessionService, string, XYDateTimeModel> DataProvider { get; set; }

        public override async Task<object> GetData(ISessionService service, string option, BaseEntity entity = null)
        {
            if (DataProvider != null)
            {
                return DataProvider(service, option);
            }
            return null;
        }
    }

    public class DashboardTable : DashboardItem
    {
        public DashboardTable(string id) : base(id) { }
        public Func<ISessionService, string, DashboardTableDataSource> DataProvider { get; set; }

        public override async Task<object> GetData(ISessionService service, string option, BaseEntity entity = null)
        {
            if (DataProvider != null)
            {
                return DataProvider(service, option);
            }
            return null;
        }
    }

    public class DashboardCounter : DashboardItem
    {
        public DashboardCounter(string id) : base(id) { }
        public Func<ISessionService, string, string> DataProvider { get; set; }

        public override async Task<object> GetData(ISessionService service, string option, BaseEntity entity = null)
        {
            if (DataProvider != null)
            {
                return DataProvider(service, option);
            }
            return null;
        }
    }
}
