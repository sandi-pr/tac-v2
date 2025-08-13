using MoltenCore.Data.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web.UI.ViewModels
{
    public class KanbanLane
    {
        public string Title { get; set; }
        public List<string> ValidLanes { get; set; } = new List<string>();
        public object Key { get; set; }
        public string Icon { get; set; }
        public string OrderContext { get; set; }
        public List<KanbanItemModel> Cards { get; set; } = new List<KanbanItemModel>();
        int _count = 0;
        public int Count { get { if (_count > 0) { return _count; } _count = Cards?.Count() ?? 0; return _count; } }

        public int ToShow = 20;
    }
}
