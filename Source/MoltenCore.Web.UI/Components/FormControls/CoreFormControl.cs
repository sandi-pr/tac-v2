using Microsoft.AspNetCore.Components;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Forms;
using MoltenCore.Web.UI.Components;
using MoltenCore.Web.UI.ViewContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MoltenCore.Web.UI.Components.FormControls
{
    public class CoreFormControl : BaseComponent 
    {
        [Parameter]
        public string Title { get; set; }

        [Parameter]
        public bool Modal { get; set; }

        [Parameter]
        public InputButton TitleButton { get; set; }

        [Parameter]
        public bool AutoResizeColumn { get; set; }

        [Parameter]
        public string Help { get; set; }

        [Parameter]
        public bool ReadOnly { get; set; }

        [Parameter]
        public string Icon { get; set; }

        [Parameter]
        public Action<object> OnChange { get; set; }

        [Parameter]
        public int ColumnSpan { get; set; } = 4;

        [Parameter]
        public Func<object> GetValue { get; set; }

        [Parameter]
        public Func<ValidationResponse> IsValid { get; set; }

        public virtual string ValidationCssClass()
        {
            if(IsValid != null && IsValid().Success)
            {
                return "is-valid-";
            }
            return "is-invalid";
        }

        public bool IsSelected(object value)
        {
            return value == GetValue();
        }
    }
}
