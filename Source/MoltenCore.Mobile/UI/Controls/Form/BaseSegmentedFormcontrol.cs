using MoltenCore.Mobile.Session;
using MoltenCore.Mobile.UI.ViewModels;
using MoltenCore.Mobile.UI.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI.Controls.Form
{
    public class BaseSegmentedFormControl : BaseFormControl
    {
        public BaseSegmentedFormControl(FormViewModel vm, MoltenCore.Data.DTO.Mobile.UI.MobileFormField field) : base(vm, field)
        {
        }

        public StackLayout ValueStack { get; private set; }
        public Entry ValueEntry { get; private set; }
        public Label IconView { get; private set; }

        public override void GenerateField()
        {
            
            Children.Remove(this.OuterContainer);
            AddSegments();
        }

        public virtual void AddSegments()
        {

        }

        public  void AddSegment(EdgeModel prefix, EdgeModel suffix, Action<string> onchange, Keyboard keyboard, string placeholder, string value)
        {
            var OuterContainer = new Frame();
            OuterContainer.HasShadow = false;
            OuterContainer.CornerRadius = 2;
            OuterContainer.BackgroundColor = Color.FromHex("#ebebeb");
            OuterContainer.Margin = new Thickness();
            OuterContainer.Padding = new Thickness(1, 1, 1, 1);
            Children.Add(OuterContainer);

            var InnerContainer = new Frame() { BackgroundColor = Color.White };
            InnerContainer.CornerRadius = 2;
            InnerContainer.HasShadow = false;
            InnerContainer.Margin = new Thickness();
            InnerContainer.Padding = new Thickness(4, 0, 4, 0);
            OuterContainer.Content = InnerContainer;

            var ValueStack = new StackLayout() { Orientation = StackOrientation.Horizontal, HorizontalOptions = LayoutOptions.FillAndExpand };
            if (prefix != null)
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

            ValueEntry = new Entry() { Placeholder = placeholder, HorizontalOptions = LayoutOptions.FillAndExpand, Keyboard = keyboard,  IsEnabled = !Form.ReadOnly.Contains(Field.Name), BackgroundColor = Color.White, Text = value, FontSize = FontSize, TextColor = Color.Gray, HeightRequest = FieldHeight }; 
            ValueStack.Children.Add(ValueEntry);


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
            ValueEntry.TextChanged += delegate {
                onchange(ValueEntry.Text);
                UpdatedValue();
            };
            DidRender = true;
            Children.Add(OuterContainer);
        }
    }
}
