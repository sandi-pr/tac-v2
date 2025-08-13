using MoltenCore.Mobile.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Xamarin.Forms;

namespace MoltenCore.Mobile.UI.Controls
{
    public class ListingFilterControl : ContentView
    {
        public ListingFilterControl()
        {
            Content = new StackLayout
            {
                Children = {
                    new Label { Text = "Loading.." }
                }
            };
        }
        public ListingFiltersViewModel.FilterModel Model { get; set; }
        public Color Inactive = Color.FromHex("#e8e8e8");
        public Color Active = ShellTheme.Primary;

        public Color InactiveText = ShellTheme.Dark;
        public Color ActiveText = Color.White;
        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            if (BindingContext is ListingFiltersViewModel.FilterModel)
            {
                Model = BindingContext as ListingFiltersViewModel.FilterModel;
                UpdateUI();
            }
        }

        public void UpdateUI()
        {
            var stack = new StackLayout() { };

            foreach (var option in Model.Item.Options)
            {
                var icon = new Label() { WidthRequest = 22, Text = FontAwesomeIcons.UnicodeForCssClass(option.Icon), TextColor = InactiveText, FontFamily = FontAwesomeIcons.FontAwesomeFont };
                var lbl = new Label() { Text = option.Key, TextColor = InactiveText, HorizontalOptions = LayoutOptions.StartAndExpand };
                var chk = new Label() { TextColor = ActiveText, Text = FontAwesomeIcons.Check, HorizontalOptions = LayoutOptions.End, FontFamily = FontAwesomeIcons.FontAwesomeFont, IsVisible = Model.Item.CurrentSelections.Contains(option) };
                var itemStack = new StackLayout() { Children = { icon, lbl, chk }, Orientation = StackOrientation.Horizontal, BackgroundColor = Inactive, Padding = new Thickness(10, 10, 10, 10) };
                stack.Children.Add(itemStack);
                if (Model.Item.CurrentSelections.Contains(option))
                {
                    icon.TextColor = ActiveText;
                    lbl.TextColor = ActiveText;
                    itemStack.BackgroundColor = Active;
                }
                itemStack.IsEnabled = true;
                itemStack.GestureRecognizers.Add(new TapGestureRecognizer((x) => {
                    if (Model.Item.CurrentSelections.Contains(option))
                    {
                        Model.Item.CurrentSelections.Remove(option);
                    }
                    else
                    {
                        if (Model.Item.SingleSelection)
                        {
                            Model.Item.ClearSelections();
                            Model.Item.CurrentSelections.Add(option);
                        }
                        else
                        {
                            Model.Item.CurrentSelections.Add(option);
                        }
                    }
                    UpdateUI();
                }));
            }

            Content = stack;
        }
    }
}