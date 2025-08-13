using System;
using Microsoft.AspNetCore.Components;

namespace MoltenCore.Web.UI.Components.Dockets
{
    public class BaseDocket : BaseComponent
    {
        public bool Minimised { get; set; }

        public bool Hidden { get; set; }

        public RenderFragment Content{ get;set;}

        public string Id { get; set; }

        public void Init()
        {

        }

        public void Show()
        {
            Hidden = false;
            Minimised = false;
        }

        public void Hide()
        {
            Hidden = true;
            Minimised = true;
        }

        public void Minimise()
        {
            Hidden = false;
            Minimised = true;
        }
    }
}
