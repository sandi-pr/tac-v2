using Microsoft.AspNetCore.Components;
using MoltenCore.Constants.Enums;
using MoltenCore.Web.UI.ViewModels;
using MoltenCore.Web.UI.ViewModels.ModalStack;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web.UI.Components.Modals
{
    public class ModalViewBase : BaseComponent
    {
        protected override void OnInitialized()
        {

        }

        public async Task<object> ShowForResult()
        {
            Hidden = false;
            await UpdateUI();
          //was in invoke async
            Finished = false;
            await UpdateUI(10);
            await Task.Run(async delegate { 
                while (!Finished)
                {
                    await Task.Delay(1);
                }
            });            
            //await UpdateUI(1);
            //
            await Hide();
            return Result;
        }

        public async Task Show()
        {
            Hidden = false;
            await UpdateUI();
           // var done = await RealJS.InvokeAsync<bool>("fixModalOverflow", new object[] { Id});
        }

        public async Task Hide()
        {
            Hidden = true;
           // await UpdateUI();
        }

        public async Task Cancel()
        {
            Hidden = true;
            Finished = true;
            //await UpdateUI();
        }

        public async Task Remove()
        {
            Finished = true;
            Hidden = true;
            Removed = true;
           // await UpdateUI();
        }

        public async Task ClickedBackground()
        {
            Hide();
        }

        public async Task Confirm()
        {
            if (OnConfirm != null)
            {
                var ret =  await (OnConfirm());
                if(ret.Success)
                {
                    Result = ret.Result;
                    Finished = true;
                }
            }
            if (CloseOnConfirm)
            {
                Hide();
            }
        }


        [Parameter]
        public string Title { get; set; } = "No Title";
        [Parameter]
        public bool CloseOnConfirm { get; set; } = true;
        public string Id = Guid.NewGuid().ToString();
        [Parameter]
        public WebIcon Icon { get; set; }

        [Parameter]
        public bool Hidden { get; set; } = true;

        [Parameter]
        public bool Removed { get; set; }

        [Parameter]
        public bool HideFooter { get; set; } = false;

        [Parameter]
        public bool HideHeader { get; set; } = false;

        [Parameter]
        public string ConfirmText { get; set; } = "Save changes";

        [Parameter]
        public string CancelText { get; set; } = "Close";

        [Parameter]
        public bool ShowConfirm { get; set; } = true;

        [Parameter]
        public bool ShowCancel { get; set; } = true;

        [ParameterAttribute]
        public RenderFragment ChildContent { get; set; }


        [Parameter]
        public Func<Task<ModalConfirmResult>> OnConfirm { get; set; }

        public bool Finished { get; set; }
        public object Result { get; set; }

        [Parameter]
        public SizeType Size { get; set; } = SizeType.Large;

        [Parameter]
        public ColorType Color { get; set; } = ColorType.Dark;

        [Parameter]
        public ColorType ConfirmColor { get; set; } = ColorType.Primary;

        [Parameter]
        public ColorType CancelColor { get; set; } = ColorType.Secondary;

        [Parameter]
        public LocationType Location { get; set; } = LocationType.Center;

        [Parameter]
        public int Width { get; set; } = -1;

        [Parameter]
        public bool Scrollable { get; set; }

        public string ScrollableCss()
        {
            return "";
            if (Scrollable) { return "scrollable"; }
            return "scrollable kill-scroll";
        }


        public string SizeCss()
        {
            switch (Size)
            {
                case (SizeType.Default):
                    return "";
                case (SizeType.Small):
                    return "modal-sm";
                case (SizeType.Large):
                    return "modal-lg";
                case SizeType.Medium:
                    return "modal-md";
            }
            return "";
        }

        public string LocationCss()
        {
            return "modal-" + Location.ToString().ToLower();
        }

        public string ColorCss()
        {
            return "bg-" + Color.ToString().ToLower();
        }

        public string ConfirmColorCss()
        {
            return "btn-" + ConfirmColor.ToString().ToLower();
        }

        public string CancelColorCss()
        {
            return "btn-" + CancelColor.ToString().ToLower();
        }
    }
}
