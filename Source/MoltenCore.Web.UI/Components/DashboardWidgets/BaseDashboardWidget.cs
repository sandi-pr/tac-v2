using Microsoft.AspNetCore.Components;
using MoltenCore.Logic;
using MoltenCore.Web.UI.ViewContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web.UI.Components.DashboardWidgets
{
    public  class BaseDashboardWidget : BaseComponent
    {
        [Parameter]
        public DashboardItemContext Context { get; set; }

        [Parameter]
        public bool ShowBenchmark { get; set; }

        public async Task ChangeOption(string option)
        {
            var item = Context;
            item.CurrentOption = option;
            item.Changed = true;
            await UpdateItem();
        }

        public string OptionCss(string option)
        {
            var item = Context;
            if (item.CurrentOption == option) { return "active"; }
            return "";
        }

        public async Task UpdateItem()
        {
            var item = Context;
            item.IsLoading = true;
            var start = DateTime.Now;
            await UpdateUI();
            try
            {
                item.Data = await item.Item.GetData(Session, item.CurrentOption);
                item.Changed = true;

            }
            catch (Exception e)
            {
                var s = "";
            }
            var end = DateTime.Now;
            item.DataLoadTime = end - start;
            item.IsLoading = false;
            await UpdateUI();
        }
    }
}
