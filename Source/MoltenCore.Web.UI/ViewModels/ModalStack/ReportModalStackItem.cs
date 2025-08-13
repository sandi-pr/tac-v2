using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO;
using System.Linq;
using static MoltenCore.Logic.CoreLogic.Reports;
using MoltenCore.Logic;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class ReportModalStackItem : ModalStackItem
    {
        public ReportModalStackItem(ReportDefinition report, ReportContext context, Report data, IUserInteraction ui, SizeType size = SizeType.Large, ColorType color = ColorType.Dark, LocationType location = LocationType.Center) : base(null)
        {
            Color = color;
            Location = location;
            Size = size;
            Title = report.Name;
            ConfirmText = "Download";
            CancelText = "Done";
            ShowConfirmButton = true;
            ShowCancelButton = true;
            Report = report;
            Session = ui.Session;
            ReportData = data;
            Context = context;
            UI = ui;
        }
        public IUserInteraction UI { get; set; }
        public ReportDefinition Report { get; set; }
        public ReportContext Context { get; set; }
        public Report ReportData { get; set; }
        public ISessionService Session { get; set; }
        bool DidConfirmed = false;
        public override async Task<object> AwaitResult()
        {
            var response = await Modal.ShowForResult();
            if(DidConfirmed)
            {
                var ret = await Report.Generator(Session, Context);
                var data = MoltenCore.Utility.Excel.ReportExcel(ret);
                return data;
            }
            return null;
        }
        public async Task Reload()
        {
            ReportData = await Report.Generator(Session, Context);
        }
        public override async Task<ModalConfirmResult> Confirmed()
        {
            DidConfirmed = true;
            return new ModalConfirmResult() { Result = Modal.Result, Success = true };
        }
    }
}
