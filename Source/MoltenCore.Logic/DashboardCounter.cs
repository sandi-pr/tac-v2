using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Logic;
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public class DashboardGroup
    {
        public DashboardGroup(string title) { Title = title; }
        public string Title { get; set; }
        public List<DashboardColumn> Columns { get; set; } = new List<DashboardColumn>();

        public DashboardColumn Add(DashboardItem item, int width)
        {
            var col = new DashboardColumn() { Width = width, Items = new List<DashboardItem>() { item } };
            Columns.Add(col);
            return col;
        }
        
    }

    public class DashboardColumn
    {
        public int Width { get; set; } = 3;
        public List<DashboardItem> Items { get; set; } = new List<DashboardItem>();
    }


    public class DashboardItem
    {
        public DashboardItem(string id)
        {
            Id = id;
        }
        public string Id { get; set; }
        public string Title { get; set; }
        public bool DefaultDashboard { get; set; }
        public bool AllowedOnDashboard { get; set; }
        public ColorType Color { get; set; }
        public WebIcon Icon { get; set; } = WebIcon.Duotone.Cube;

        public enum SizeType
        {
            Quarter,
            Third,
            Half,
            Full
        }

        public virtual async Task<object> GetData(ISessionService service, string option, BaseEntity entity = null)
        {
            return null;
        }
    }


}
