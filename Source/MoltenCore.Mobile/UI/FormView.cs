
using MoltenCore.Mobile.Network.Services;
using MoltenCore.Mobile.Session;
using MoltenCore.Mobile.UI.Controls;
using MoltenCore.Mobile.UI.Controls.Form;
using MoltenCore.Mobile.UI.ViewModels;
using MoltenCore.Mobile.UI.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI
{
    public class FormView : ContentView
    {
        public FormView()
        {
            
            var stack = new StackLayout
            {
            };
            Content = stack;
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();
            if(BindingContext != null && BindingContext as FormViewModel != null)
            {
                var viewModel = BindingContext as FormViewModel;
                viewModel.FormView = this;
                if (viewModel.Mode == FormViewModel.MobileFormModes.InputDialogue) { ReDrawForm(); }
            }
        }

        public Dictionary<string, StackLayout> Sections = new Dictionary<string, StackLayout>();
        public Dictionary<string, BaseFormControl> Questions = new Dictionary<string, BaseFormControl>();

        public BaseFormControl InitField(BaseFormControl field, bool hidden, MoltenCore.Data.DTO.Mobile.UI.MobileFormField meta)
        {
            Questions.Add(meta.Name,field);
            if(hidden)
            {
                field.IsVisible = !hidden;
            }
            return field;
        }

        public void UpdateForm()
        {
            var vm = BindingContext as FormViewModel;
            var all = vm.Model.AllFields();
            foreach (var section in Sections.ToList())
            {
                var sec = vm.Model.Sections.FirstOrDefault(f => f.Title == section.Key || f.Title == null);
                if(sec != null)
                {
                    var hasvisible = sec.Fields.FirstOrDefault(w => !vm.Model.Hidden.Contains(w.Name)) != null;
                    section.Value.IsVisible = hasvisible;
                }
            }
            foreach (var question in Questions.ToList())
            {
                var sec = all.FirstOrDefault(f => f.Name == question.Key);
                if (sec != null)
                {
                    var isHidden = vm.Model.Hidden.Contains(question.Key);
                    question.Value.IsVisible = !isHidden;
                    question.Value.UpdateValidationsUI(sec.Valid);
                }
            }
        }

        public void SetupForm()
        {
            var font = (OnPlatform<string>)Application.Current.Resources["FontAwesome"];
            var viewModel = BindingContext as FormViewModel;
            var form = viewModel.Model;
            var stack = new StackLayout() { BackgroundColor = Color.White, Spacing = 0, Margin = new Thickness(0, 0, 0, 10), Padding = new Thickness(0, 0, 0, 0) };
            Content = stack;

            foreach (var section in form.Sections)
            {
                var hiddenSection = !section.Fields.Where(w => !form.Hidden.Contains(w.Name)).Any();
                var titleStack = new StackLayout() { Orientation = StackOrientation.Horizontal, Padding = new Thickness(10, 10, 10, 10), Margin = new Thickness(0, 0, 0, 15), BackgroundColor = ShellTheme.Dark };
                var title = new Label() { FontSize = 14, TextColor = Color.White, Text = section.Title ?? "Misc." };
                var icon2 = new Label() { WidthRequest = 22, VerticalOptions = LayoutOptions.Center, Text = FontAwesomeIcons.UnicodeForCssClass(section.Icon), TextColor = Color.White, FontFamily = font, FontSize = 14, Padding = new Thickness(0, 0, 4, 0) };
                titleStack.Children.Add(icon2);
                titleStack.Children.Add(title);
                Sections.Add(section.Title ?? "NOTITLE",titleStack);
                if (hiddenSection) { titleStack.IsVisible = false; }
                if (form.Sections.Count > 1)
                {
                    stack.Children.Add(titleStack);
                }
                else
                {
                    stack.Children.Add(new StackLayout() { Margin = new Thickness(0, 0, 0, 15) });
                }
                foreach (var field in section.Fields)
                {
                    var hiddenQuestion = form.Hidden.Contains(field.Name);
                    switch (field.Type)
                    {
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Tags:

                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Dictionary:
                            stack.Children.Add(InitField(new DictionaryFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Currency:
                            stack.Children.Add(InitField(new CurrencyFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Icon:
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.GeoLocation:
                            stack.Children.Add(InitField(new GeoLocationFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Timespan:
                            stack.Children.Add(InitField(new TimespanFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Percent:
                            stack.Children.Add(InitField(new PercentFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.CreditCard:
                            stack.Children.Add(InitField(new CreditCardFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.User:
                            stack.Children.Add(InitField(new UserFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Entity:
                            stack.Children.Add(InitField(new EntityFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Color:
                            stack.Children.Add(InitField(new SimplecolorFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.SimpleColor:
                            stack.Children.Add(InitField(new SimplecolorFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Html:
                            stack.Children.Add(InitField(new HtmlFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Dropdown:
                            stack.Children.Add(InitField(new DropdownFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.TextArea:
                            stack.Children.Add(InitField(new TextAreaFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Time:
                            stack.Children.Add(InitField(new TimeFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Date:
                            stack.Children.Add(InitField(new DateFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.DateTime:
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Password:
                            stack.Children.Add(InitField(new PasswordFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Text:
                            stack.Children.Add(InitField(new TextFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Enum:
                            stack.Children.Add(InitField(new EnumFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Bool:
                            stack.Children.Add(InitField(new BoolFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Number:
                            stack.Children.Add(InitField(new NumberFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Email:
                            stack.Children.Add(InitField(new EmailFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Phone:
                            stack.Children.Add(InitField(new PhoneFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Url:
                            stack.Children.Add(InitField(new UrlFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Dimensions:
                            stack.Children.Add(InitField(new DimensionsFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Length:
                            stack.Children.Add(InitField(new LengthFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Image:
                            stack.Children.Add(InitField(new ImageFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Video:
                            stack.Children.Add(InitField(new VideoFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.File:
                            stack.Children.Add(InitField(new FileFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                        case MoltenCore.Data.DTO.Mobile.UI.FieldMetaType.Weight:
                            stack.Children.Add(InitField(new WeightFormControl(viewModel, field), hiddenQuestion, field));
                            break;
                    }
                }
            }
        }

        public void ReDrawForm()
        {
            MainThread.InvokeOnMainThreadAsync(delegate {
                if(!Sections.Any())
                {
                    SetupForm();
                }
                else
                {
                    UpdateForm();
                }
            });           
        }
    }

}