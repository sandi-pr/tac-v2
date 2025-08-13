using MoltenCore.Attributes;
using MoltenCore.Data.SQL;
using MoltenCore.Logic;
using MoltenCore.Web.UI.Components;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web.UI.ViewModels
{
    public class Diagnostics
    {
        // System
        [PropMeta(Group = "System", ShowOnInfo = true, Icon = "fad fa-clock", GroupIcon = "fad fa-server")]
        public TimeSpan Uptime => CoreLogic.Uptime;

        [PropMeta(Group = "System", ShowOnInfo = true, Icon = "fad fa-memory", GroupIcon = "fad fa-server")]
        public string RamUse => CoreLogic.RamUsage() + "MB";

        [PropMeta(Group = "System", ShowOnInfo = true, Icon = "far fa-memory", GroupIcon = "fad fa-server")]
        public string MaxRamUse => CoreLogic.MaxRam + "MB";

        [PropMeta(Group = "System", ShowOnInfo = true, Icon = "fad fa-microchip", GroupIcon = "fad fa-server")]
        public string CpuUse =>    Task.Run(() => CoreLogic.CpuUsage()).Result + "%";

        [PropMeta(Group = "System", ShowOnInfo = true, Icon = "far fa-microchip", GroupIcon = "fad fa-server")]
        public string MaxCpuUse => CoreLogic.MaxCpu + "%";



        //Instance Counts
        [PropMeta(Group = "Instance Counts", ShowOnInfo =true, Icon = "fad fa-user-tag", GroupIcon = "fad fa-tally")]
        public int SessionCount => BaseSessionService.ActiveCount;

        [PropMeta(Group = "Instance Counts", ShowOnInfo = true, Icon = "fad fa-puzzle-piece", GroupIcon = "fad fa-tally")]
        public int ComponentCount => BaseComponent.ActiveCount;

        [PropMeta(Group = "Instance Counts", ShowOnInfo = true, Icon = "fad fa-cube", GroupIcon = "fad fa-tally")]
        public int TypeMetaCount => TypeMeta.ActiveCount;

        [PropMeta(Group = "Instance Counts", ShowOnInfo = true, Icon = "fad fa-circle", GroupIcon = "fad fa-tally")]
        public int PropMetaCount => PropMeta.ActiveCount;

        //Instance Counts
        [PropMeta(Group = "Database", ShowOnInfo = true, Icon = "fad fa-stopwatch", GroupIcon = "fad fa-database")]
        public string AverageQuery => Math.Round(CoreCommandInterceptor.Average.TotalMilliseconds, 3) + "ms";

        [PropMeta(Group = "Database", ShowOnInfo = true, Icon = "fad fa-stopwatch", GroupIcon = "fad fa-database")]
        public string LongestQuery => Math.Round(CoreCommandInterceptor.Longest.TotalMilliseconds, 3) + "ms";

        [PropMeta(Group = "Database", ShowOnInfo = true, Icon = "fad fa-stopwatch", GroupIcon = "fad fa-database")]
        public string ShortestQuery => CoreCommandInterceptor.Shortest.TotalMilliseconds + "ms";

        [PropMeta(Group = "Database", ShowOnInfo = true, Icon = "fad fa-save", GroupIcon = "fad fa-database")]
        public string DiskSize => CoreCommandInterceptor.DBSize + "mb";

        [PropMeta(Group = "Database", ShowOnInfo = true, Icon = "fad fa-table", GroupIcon = "fad fa-database")]
        public Int64 Records => CoreCommandInterceptor.RecordCount;


        //Blazor Circuits
        [PropMeta(Group = "Blazor Circuits", ShowOnInfo = true, Icon = "fad fa-heart-rate", GroupIcon = "fad fa-bolt")]
        public int CircuitCount => CircuitManager.ActiveCircuits;

        [PropMeta(Group = "Blazor Circuits", ShowOnInfo = true, Icon = "fad fa-clock", GroupIcon = "fad fa-server")]
        public TimeSpan AvgCurcuitDuration => CircuitManager.AverageCircuitLifespan;

        //SignalR Hubs
        [PropMeta(Group = "SignalR Hubs", ShowOnInfo = true, Icon = "fad fa-lightbulb", GroupIcon = "fab fa-hubspot")]
        public int HubClientsCount => HubManager.ActiveConnections;

        [PropMeta(Group = "SignalR Hubs", ShowOnInfo = true, Icon = "fab fa-hubspot", GroupIcon = "fab fa-hubspot")]
        public int ActiveHubsCount => HubManager.ActivtHubs;


        // Web Requests
        [PropMeta(Group = "Web Requests", ShowOnInfo = true, Icon = "fad fa-tally", GroupIcon = "fad fa-globe")]
        public int RequestCount => CoreRequest.TotalRequests;

        [PropMeta(Group = "Web Requests", ShowOnInfo = true, Icon = "fad fa-clock", GroupIcon = "fad fa-globe")]
        public string AvgRequestLength => Math.Round(CoreRequest.AverageRequestTime.TotalMilliseconds, 3).ToString() + "ms";




        [PropMeta(Group = "API Requests", ShowOnInfo = true, Icon = "fad fa-tally", GroupIcon = "fad fa-user-cog")]
        public int ApiRequestCount => CoreRequest.TotalApiRequests;

        [PropMeta(Group = "API Requests", ShowOnInfo = true, Icon = "fad fa-clock", GroupIcon = "fad fa-globe")]
        public string AvgApiRequestLength => Math.Round(CoreRequest.AverageApiRequestTime.TotalMilliseconds, 3).ToString() + "ms";



        [PropMeta(Group = "Portal Requests", ShowOnInfo = true, Icon = "fad fa-tally", GroupIcon = "fad fa-user-shield")]
        public int MvcRequestCount => CoreRequest.TotalMvcRequests;

        [PropMeta(Group = "Portal Requests", ShowOnInfo = true, Icon = "fad fa-clock", GroupIcon = "fad fa-globe")]
        public string AvgMvcRequestLength => Math.Round(CoreRequest.AverageMVCRequestTime.TotalMilliseconds, 3).ToString() + "ms";





        [PropMeta(Group = "CMS Requests", ShowOnInfo = true, Icon = "fad fa-tally", GroupIcon = "fad fa-users")]
        public int WebRequestCount => CoreRequest.TotalWebCMSRequests;

        [PropMeta(Group = "CMS Requests", ShowOnInfo = true, Icon = "fad fa-clock", GroupIcon = "fad fa-globe")]
        public string AvgWebRequestLength => Math.Round(CoreRequest.AverageWebCMSRequestTime.TotalMilliseconds, 3).ToString() + "ms";





        //[PropMeta(Group = "Web Requests", ShowOnInfo = false, Icon = "fad fa-clock", GroupIcon = "fad fa-globe")]
        // public List<KeyValuePair<string,TimeSpan>> SlowUrls => CoreRequest.SlowUrls.ToList();


    }
}
