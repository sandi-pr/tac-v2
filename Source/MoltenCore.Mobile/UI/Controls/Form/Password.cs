using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Mobile.UI.ViewModels;
namespace MoltenCore.Mobile.UI.Controls.Form
{
    public class PasswordFormControl : BaseTextEntryField
    {
        public PasswordFormControl(FormViewModel vm, MoltenCore.Data.DTO.Mobile.UI.MobileFormField field) : base(vm, field)
        {
        }

        public override bool GetIsPassword()
        {
            return true;
        }

        public override EdgeModel ProvidePrefix()
        {
            return new EdgeModel() { Glyph = FontAwesomeIcons.Key, Font = FontAwesomeFont };
        }
    }
}
