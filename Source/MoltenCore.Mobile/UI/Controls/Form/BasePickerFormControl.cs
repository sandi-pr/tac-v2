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
    public class BasePickerFormControl : BaseFormControl
    {
        public BasePickerFormControl(FormViewModel vm, MoltenCore.Data.DTO.Mobile.UI.MobileFormField field) : base(vm, field)
        {

        }

        public StackLayout FieldStack { get; private set; }
        public Label ToggleIcon { get; private set; }
        public Label ValueLabel { get; private set; }
        public Label ValueIcon { get; private set; }

        public override void GenerateField()
        {
            try
            {
                FieldStack = new StackLayout() { IsEnabled = !Form.ReadOnly.Contains(Field.Name), Orientation = StackOrientation.Horizontal };
                ToggleIcon = new Label() { TextColor = ShellTheme.Dark, HorizontalOptions = Xamarin.Forms.LayoutOptions.End, FontFamily = FontAwesomeFont, HorizontalTextAlignment = TextAlignment.Center, FontAttributes = FontAttributes.Bold, WidthRequest = 35, Text = FontAwesomeIcons.AngleDown, VerticalOptions = LayoutOptions.Fill, VerticalTextAlignment = TextAlignment.Center };
                ValueLabel = new Label() { HorizontalOptions = LayoutOptions.FillAndExpand, IsEnabled = !Form.ReadOnly.Contains(Field.Name), BackgroundColor = Color.White, VerticalOptions = LayoutOptions.Center, VerticalTextAlignment = TextAlignment.Center, Padding = new Thickness(5, 0, 5, 0), TextColor = Color.Gray, HeightRequest = FieldHeight, FontSize = FontSize, Text = Field.Options.FirstOrDefault(f => f.Value == Field.Value.Value)?.Name };
                ValueIcon = new Label() { IsVisible = (Field.Options.FirstOrDefault(f => f.Value == Field.Value.Value)?.ShowIcon ?? false), TextColor = ShellTheme.Dark, FontFamily = FontAwesomeFont, HorizontalTextAlignment = TextAlignment.Center, FontAttributes = FontAttributes.Bold, WidthRequest = 25, Text = FontAwesomeIcons.UnicodeForCssClass(Field.Options.FirstOrDefault(f => f.Value == Field.Value.Value)?.Icon ?? "fa fa-bug"), VerticalOptions = LayoutOptions.Fill, VerticalTextAlignment = TextAlignment.Center };

                FieldStack.Children.Add(ValueIcon);
                FieldStack.Children.Add(ValueLabel);
                FieldStack.Children.Add(ToggleIcon);
                InnerContainer.Content = FieldStack;

                if (!ValueLabel.IsEnabled) { ValueLabel.BackgroundColor = OuterContainer.BackgroundColor; InnerContainer.BackgroundColor = OuterContainer.BackgroundColor; }
                ValueLabel.GestureRecognizers.Add(new TapGestureRecognizer(async (x) =>
                {
                    await OpenPicker();
                }));
                FieldStack.GestureRecognizers.Add(new TapGestureRecognizer(async (x) =>
                {
                    await OpenPicker();
                }));
                DidRender = true;
            }
            catch(Exception e)
            {

            }

        }

        public async Task OpenPicker()
        {
            var page = new ListPickerPage(Field, delegate {
                ValueLabel.Text = Field.Options.FirstOrDefault(f => f.Value == Field.Value.Value)?.Name;
                ValueIcon.IsVisible = (Field.Options.FirstOrDefault(f => f.Value == Field.Value.Value)?.ShowIcon ?? false);
                ValueIcon.Text = FontAwesomeIcons.UnicodeForCssClass(Field.Options.FirstOrDefault(f => f.Value == Field.Value.Value).Icon);
                UpdatedValue();
            });
            await MobileSession.Current.CurrentPage.Navigation.PushModalAsync(new NavigationPage(page));
        }
    }
}
