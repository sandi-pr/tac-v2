using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;
using MoltenCore.Mobile.UI.ViewModels;
namespace MoltenCore.Mobile.UI.Controls.Form
{
    public class PhoneFormControl : BaseTextEntryField
    {
        public PhoneFormControl(FormViewModel vm, MoltenCore.Data.DTO.Mobile.UI.MobileFormField field) : base(vm, field)
        {
        }

        public override Keyboard GetKeyboard()
        {
            return Keyboard.Numeric;
        }

        public override EdgeModel ProvidePrefix()
        {
            return new EdgeModel()
            {
                Glyph = FontAwesomeIcons.Phone,
                Font = FontAwesomeFont,
                Color = ShellTheme.Primary,
                Click = delegate {
                    if(Field.Value.Value != null)
                    {
                        Xamarin.Essentials.PhoneDialer.Open(Field.Value.Value);
                    }
                }
            };
        }
    }
}
