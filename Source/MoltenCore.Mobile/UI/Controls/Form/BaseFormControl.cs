using MoltenCore.Mobile.Network.Services;
using MoltenCore.Mobile.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI.Controls.Form
{
    public class BaseFormControl : StackLayout
    {
        public BaseFormControl(FormViewModel vm, MoltenCore.Data.DTO.Mobile.UI.MobileFormField field)
        {
            FormViewModel = vm;
            _OriginalField = field;
            SetupUI();
        }
        public FormViewModel FormViewModel { get; set; }

        MoltenCore.Data.DTO.Mobile.UI.MobileFormContext _formModel = null;
        MoltenCore.Data.DTO.Mobile.UI.MobileFormField _OriginalField;
        MoltenCore.Data.DTO.Mobile.UI.MobileFormField _Field;
        public MoltenCore.Data.DTO.Mobile.UI.MobileFormField Field
        {
            get
            {
                if(_formModel != FormViewModel.Model || _Field == null)
                {
                    _formModel = FormViewModel.Model;
                    _Field = _formModel.Sections.SelectMany(s => s.Fields).FirstOrDefault(f => f.Name == _OriginalField.Name);
                }
                return _Field;
            }
        }
        public MoltenCore.Data.DTO.Mobile.UI.MobileFormContext Form => FormViewModel.Model;
        public StackLayout TitleStack { get;  set; }
        public Label TitleLabel { get; set; }
        public Label ValidationIcon { get; set; }
        public Label HelpIcon { get; set; }
        public Label IconLabel { get;  set; }
        public Frame OuterContainer { get;  set; }
        public Frame InnerContainer { get;  set; }
        public bool DidRender { get; set; }
        public string FontAwesomeFont = (OnPlatform<string>)Application.Current.Resources["FontAwesome"];

        public const int FieldHeight = 36;
        public const int FieldPadding = 3;
        public const int FontSize = 12;
        public const int Radius = 2;

        public void UpdatedValue()
        {
            if(Field != null)
            {
                Field.HasChanged = true;
                Task.Run(async delegate {
                    await FormViewModel.FormFieldChanged(Field);
                });                
            }
        }

        public void UpdateValidationsUI(bool valid)
        {
            if(valid)
            {
                ValidationIcon.Text = FontAwesomeIcons.UnicodeForCssClass("fa fa-check-circle");
                ValidationIcon.TextColor = ShellTheme.Success;
            }
            else
            {
                ValidationIcon.Text = FontAwesomeIcons.UnicodeForCssClass("fa fa-times-circle");
                ValidationIcon.TextColor = ShellTheme.Danger;
            }
        }


        public void SetupUI()
        {            
            if (Form.Hidden.Contains(Field.Name)) { IsVisible = false; }
            Padding = new Thickness(15, 0, 15, 15);
            Orientation = StackOrientation.Vertical;
            HorizontalOptions = LayoutOptions.Fill;

            TitleStack = new StackLayout() { Orientation = StackOrientation.Horizontal };
            TitleLabel = new Label() { Text = Field.Title, FontAttributes = FontAttributes.Bold, FontSize = 12 };
            IconLabel = new Label() { VerticalOptions = LayoutOptions.Center, Text = FontAwesomeIcons.UnicodeForCssClass(Field.Icon), FontFamily = FontAwesomeFont, FontSize = 12 };
            ValidationIcon = new Label() { HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Center, TextColor = ShellTheme.Success, Text = FontAwesomeIcons.UnicodeForCssClass("fa fa-check"), FontFamily = FontAwesomeFont, FontSize = 12 };
            HelpIcon = new Label() { HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Center, TextColor = ShellTheme.Dark, Text = FontAwesomeIcons.UnicodeForCssClass("fa fa-question-circle"), FontFamily = FontAwesomeFont, FontSize = 12 };
            
            HelpIcon.IsEnabled = true;
            HelpIcon.GestureRecognizers.Add(new TapGestureRecognizer((x) => {
                FormViewModel.Alert(Field.Name, Field.Help ?? "No help available for this field.", "Done");
            }));
            var rightCluser = new StackLayout() { HorizontalOptions = LayoutOptions.EndAndExpand, Orientation = StackOrientation.Horizontal };
            rightCluser.Children.Add(ValidationIcon);
            rightCluser.Children.Add(HelpIcon);
            
            
            TitleStack.Children.Add(IconLabel);
            TitleStack.Children.Add(TitleLabel);
            TitleStack.Children.Add(rightCluser);
            Children.Add(TitleStack);


            UpdateValidationsUI(Field.Valid);

            OuterContainer = new Frame();
            OuterContainer.HasShadow = false;
            OuterContainer.CornerRadius = 2;
            OuterContainer.BackgroundColor = Color.FromHex("#ebebeb");
            OuterContainer.Margin = new Thickness();
            OuterContainer.Padding = new Thickness(1, 1, 1, 1);
            Children.Add(OuterContainer);

            InnerContainer = new Frame() { BackgroundColor = Color.White };
            InnerContainer.CornerRadius = 2;
            InnerContainer.HasShadow = false;
            InnerContainer.Margin = new Thickness();
            InnerContainer.Padding = new Thickness(4, 0, 4, 0);
            OuterContainer.Content = InnerContainer;

            GenerateField();
            if(!DidRender)
            {
                InnerContainer.Content = new Label() { Text = "Unable to render " + Field.Type + " control" };
            }
        }

        public virtual void GenerateField()
        {

        }

        public virtual void SetValid()
        {

        }

        public virtual void SetHidden()
        {

        }

        public virtual void SetValue()
        {

        }

        public virtual void GetValue()
        {

        }
    }
}
