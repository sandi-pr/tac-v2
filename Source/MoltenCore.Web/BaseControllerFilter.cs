using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web
{
    public class CoreResult : IResultFilter
    {
        public DateTime Started { get; set; } 
        public DateTime Ended { get; set; }
        public TimeSpan Duration { get; set; }
        public void OnResultExecuting(ResultExecutingContext context)
        {
            Started = DateTime.Now;
            var x = "";
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
            Ended = DateTime.Now;
            Duration = Ended - Started;
            var x = "";
        }
    }


    public class CoreRequest : IActionFilter
    {
        public class LoggedRequest
        {
            public static object _lock = new object();
            public LoggedRequest(string url, DateTime started, DateTime ended, Types type)
            {
                Url = url;
                Type = type;
                Started = started;
                Ended = ended;
                Duration = ended - started;
                
                lock(_lock)
                {
                    TotalRequests++;
                    if (type == Types.Api) { TotalApiRequests++; }
                    if (type == Types.Mvc) { TotalMvcRequests++; }
                    if (type == Types.WebCMS) { TotalWebCMSRequests++; }
                    if (Requests.Count > 1000)
                    {
                        var diff = Requests.Count - 1000;
                        Requests = Requests.Skip(diff).ToList();
                    }
                    Requests.Add(this);

                    var sum = Requests.Sum(s => s.Duration.TotalSeconds);
                    var count = Requests.Count;
                    var avg = sum / count;
                    AverageRequestTime = TimeSpan.FromSeconds(avg);

                    AverageRequestTime = Avg(Requests.Sum(s => s.Duration.TotalSeconds), Requests.Count);

                    AverageApiRequestTime = Avg(Requests.Where(w => w.Type == Types.Api).Sum(s => s.Duration.TotalSeconds), Requests.Where(w => w.Type == Types.Api).Count());
                    AverageMVCRequestTime = Avg(Requests.Where(w => w.Type == Types.Mvc).Sum(s => s.Duration.TotalSeconds), Requests.Where(w => w.Type == Types.Mvc).Count());
                    AverageWebCMSRequestTime = Avg(Requests.Where(w => w.Type == Types.WebCMS).Sum(s => s.Duration.TotalSeconds), Requests.Where(w => w.Type == Types.WebCMS).Count());

                    if(Duration.TotalSeconds > 2)
                    {
                        if(SlowUrls.ContainsKey(url))
                        {
                            var old = SlowUrls[url];
                            if(old.TotalSeconds < Duration.TotalSeconds)
                            {
                                SlowUrls[url] = Duration;
                            }
                        }
                        else
                        {
                            SlowUrls[url] = Duration;
                        }
                    }
                }
            }

            private TimeSpan Avg(double sum, int count)
            {
                if (count == 0) { return TimeSpan.Zero; }
                var avg = sum / count;
                return TimeSpan.FromSeconds(avg);
            }
            public string Url { get; set; }
            public DateTime Started { get; set; }
            public DateTime Ended { get; set; }
            public Types Type {get;set;}
            public TimeSpan Duration { get; set; }
            public enum Types
            {
                Mvc,
                Api,
                WebCMS
            }
        }
        public static TimeSpan AverageRequestTime = TimeSpan.Zero;
        public static TimeSpan AverageApiRequestTime = TimeSpan.Zero;
        public static TimeSpan AverageMVCRequestTime = TimeSpan.Zero;
        public static TimeSpan AverageWebCMSRequestTime = TimeSpan.Zero;

        public static Dictionary<string, TimeSpan> SlowUrls = new Dictionary<string, TimeSpan>();

        public static List<LoggedRequest> Requests { get; set; } = new List<LoggedRequest>();
        public static int TotalRequests { get; set; }
        public static int TotalApiRequests { get; set; }
        public static int TotalMvcRequests { get; set; }
        public static int TotalWebCMSRequests { get; set; }
        public DateTime Started { get; set; }
        public DateTime Ended { get; set; }
        public void OnActionExecuting(ActionExecutingContext context)
        {
            Started = DateTime.Now;
            if (context.Controller is IMoltenCoreController)
            {
                (context.Controller as IMoltenCoreController).OnActionExecuting();
            }
        }
     
        public void OnActionExecuted(ActionExecutedContext context)
        {
            Ended = DateTime.Now;
            if (context.Controller is IMoltenCoreController)
            {
                (context.Controller as IMoltenCoreController).OnActionExecuted();
            }
            Trace.WriteLine("Completed URL Request in " + ((int)(Ended - Started).TotalMilliseconds) + "ms " + context.HttpContext.Request.Path.ToString());
            var scheem = context.HttpContext.Request.Scheme;
            var host = context.HttpContext.Request.Host;
            var qs = context.HttpContext.Request.QueryString;
            var path = context.HttpContext.Request.Path;
            Task.Run(delegate {             
                var type = LoggedRequest.Types.Api;
                if (context.Controller.GetType().BaseType.Name.Contains("BaseController")) { type = LoggedRequest.Types.Mvc; }
                if (context.Controller.GetType().BaseType.Name.Contains("BaseApiController")) { type = LoggedRequest.Types.Api; }
                new LoggedRequest(string.Format("{0}://{1}{2}{3}", scheem, host, path, qs), Started, Ended, type);
             });
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
            var s = "";
        }
    }

    public interface IMoltenCoreController
    {
        void OnActionExecuted();
        void OnActionExecuting();
    }
}
