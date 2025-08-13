using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;
using MoltenCore.Mobile.UI.ViewModels;
namespace MoltenCore.Mobile.UI.Controls.Form
{
    public class TextAreaFormControl : BaseFormControl
    {
        public TextAreaFormControl(FormViewModel vm, MoltenCore.Data.DTO.Mobile.UI.MobileFormField field) : base(vm, field)
        {
        }

        public override void GenerateField()
        {
            var val = new CoreEditor() { 
                MinimumHeightRequest = 120, 
                MaxHeight = 120, IsEnabled = !Form.ReadOnly.Contains(Field.Name), 
                BackgroundColor = Color.White, Text = Field.Value.Value?.ToString(), 
                FontSize = FontSize, 
                AutoSize = EditorAutoSizeOption.TextChanges, 
                TextColor = Color.Gray 
            };
            if (!val.IsEnabled) { val.BackgroundColor = OuterContainer.BackgroundColor; InnerContainer.BackgroundColor = OuterContainer.BackgroundColor; }
            InnerContainer.Content = val;
            val.TextChanged += delegate {
                Field.Value.Value = val.Text;
            };
            DidRender = true;
        }
    }
}
