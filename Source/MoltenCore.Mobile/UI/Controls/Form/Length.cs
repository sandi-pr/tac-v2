using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;
using MoltenCore.Mobile.UI.ViewModels;
namespace MoltenCore.Mobile.UI.Controls.Form
{
    public class LengthFormControl : BaseTextEntryField
    {
        public LengthFormControl(FormViewModel vm, MoltenCore.Data.DTO.Mobile.UI.MobileFormField field) : base(vm, field)
        {
        }

        public override Keyboard GetKeyboard()
        {
            return Keyboard.Numeric;
        }

        public override EdgeModel ProvidePrefix()
        {
            return new EdgeModel() { Glyph = Field.Value.Unit };
        }
    }
}
