using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;
using MoltenCore.Mobile.UI.ViewModels;
namespace MoltenCore.Mobile.UI.Controls.Form
{
    public class EmailFormControl : BaseTextEntryField
    {
        public EmailFormControl(FormViewModel vm, MoltenCore.Data.DTO.Mobile.UI.MobileFormField field) : base(vm, field)
        {
        }

        public override Keyboard GetKeyboard()
        {
            return Keyboard.Email;
        }

        public override EdgeModel ProvidePrefix()
        {
            return new EdgeModel()
            {
                Glyph = FontAwesomeIcons.At,
                Font = FontAwesomeFont,
                Color = ShellTheme.Primary,
                Click = delegate {
                    if (Field.Value.Value != null)
                    {
                        Xamarin.Essentials.Email.ComposeAsync("", "", Field.Value.Value);
                    }
                }
            };
        }
    }
}
