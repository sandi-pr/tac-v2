using MoltenCore.Mobile.Session;
using MoltenCore.Mobile.UI.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using MoltenCore.Mobile.UI.ViewModels;

namespace MoltenCore.Mobile.UI.Controls.Form
{
    public class BaseTextEntryField : BaseFormControl
    {
        public BaseTextEntryField(FormViewModel vm, MoltenCore.Data.DTO.Mobile.UI.MobileFormField field) : base(vm, field)
        {
        }

        public StackLayout ValueStack { get; private set; }
        public Entry ValueEntry { get; private set; }
        public Label IconView { get; private set; }

        public override void GenerateField()
        {
            ValueStack = new StackLayout() { Orientation = StackOrientation.Horizontal, HorizontalOptions = LayoutOptions.FillAndExpand };

            var prefix = ProvidePrefix();
            if(prefix != null)
            {
                InnerContainer.Padding = new Thickness(0, 0, 4, 0);
                IconView = new Label() {
                    TextColor = prefix.Color, 
                    HorizontalTextAlignment = TextAlignment.Center,
                    WidthRequest = prefix.WidthRequest,
                    Text = prefix.Glyph,                    
                    VerticalOptions = LayoutOptions.Fill, 
                    VerticalTextAlignment = TextAlignment.Center, 
                    BackgroundColor = OuterContainer.BackgroundColor 
                };
                if(prefix.Click != null)
                {
                    IconView.IsEnabled = true;
                    IconView.GestureRecognizers.Add(new TapGestureRecognizer((x)=> {
                        prefix.Click();
                    }));
                }
                if(prefix.Font != null)
                {
                    IconView.FontFamily = prefix.Font;
                }
                ValueStack.Children.Add(IconView);
            }

            ValueEntry = new Entry() { HorizontalOptions = LayoutOptions.FillAndExpand, Keyboard = GetKeyboard(), IsPassword = GetIsPassword(), IsEnabled = !Form.ReadOnly.Contains(Field.Name), BackgroundColor = Color.White, Text = Field.Value.Value?.ToString(), FontSize = FontSize, TextColor = Color.Gray, HeightRequest = FieldHeight };       
            ValueStack.Children.Add(ValueEntry);

            var suffix = ProvideSuffix();
            if (suffix != null)
            {
                InnerContainer.Padding = new Thickness(InnerContainer.Padding.Left, 0, 0, 0);
                IconView = new Label()
                {
                    TextColor = suffix.Color,
                    HorizontalTextAlignment = TextAlignment.Center,
                    WidthRequest = suffix.WidthRequest,
                    Text = suffix.Glyph,
                    VerticalOptions = LayoutOptions.Fill,
                    VerticalTextAlignment = TextAlignment.Center,
                    BackgroundColor = OuterContainer.BackgroundColor
                };
                if (suffix.Click != null)
                {
                    IconView.IsEnabled = true;
                    IconView.GestureRecognizers.Add(new TapGestureRecognizer((x) => {
                        suffix.Click();
                    }));
                }
                if (suffix.Font != null)
                {
                    IconView.FontFamily = suffix.Font;
                }
                ValueStack.Children.Add(IconView);
            }

            InnerContainer.Content = ValueStack;
            if (!ValueEntry.IsEnabled) { ValueEntry.BackgroundColor = OuterContainer.BackgroundColor; InnerContainer.BackgroundColor = OuterContainer.BackgroundColor; }
            OldText = ValueEntry.Text;
            ValueEntry.TextChanged += delegate {
                TextChanged(ValueEntry.Text, OldText);
                OldText = ValueEntry.Text;
            };
            DidRender = true;
        }

        public string OldText;
        public virtual void TextChanged(string nextText, string oldText)
        {
            SetModelText(nextText);
        }

        public virtual void SetModelText(string text)
        {
            Field.Value.Value = ValueEntry.Text;
            UpdatedValue();
        }

        public virtual Keyboard GetKeyboard()
        {
            return Keyboard.Default;
        }

        public virtual bool GetIsPassword()
        {
            return false;
        }

        public virtual EdgeModel ProvidePrefix()
        {
            return null;
        }

        public virtual EdgeModel ProvideSuffix()
        {
            return null;
        }

     
    }
}
