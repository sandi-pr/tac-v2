using MoltenCore.Logic;
using MoltenCore.Web.UI.Navigation;
using System.Collections.Generic;

namespace MoltenCore.Web.UI
{
    public class UIContext
    {
        public UIContext(string host,string path,  string ip, ISessionService session)
        {
            Breadcrumb = new List<BreadcrumbItem>();
            Navigation = new UINavigationContext(this);

            RequestHost = host;
            RequestIP = ip;
            RequestPath = path;
            Session = session;
        }


        public UINavigationContext Navigation { get; set; }
        public List<BreadcrumbItem> Breadcrumb { get; set; }
        public string RequestUrl
        {
            get
            {
                if (RequestPath == null || RequestHost == null) { return null; }
                return RequestHost + RequestPath;
            }
        }
        public string RequestIP { get; set; }

        public ISessionService Session { get; set; }

        public string FooterText { get; set; }
        public string PageTitle { get; set; }
        public string RequestPath { get;  set; }
        public string RequestHost { get;  set; }
    }
}
