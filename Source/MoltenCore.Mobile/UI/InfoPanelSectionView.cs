
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Xamarin.Forms;

namespace MoltenCore.Mobile.UI
{
    public class InfoPanelSectionView : ContentView
    {
        public InfoPanelSectionView()
        {
            
            var stack = new StackLayout
            {
            };
            Content = stack;
        }

        protected override void OnBindingContextChanged()
        {
            var font =  (OnPlatform<string>)Application.Current.Resources["FontAwesome"];
            base.OnBindingContextChanged();
            if(BindingContext != null)
            {
                var stack = new StackLayout() { BackgroundColor = Color.White, Spacing = 0, Margin = new Thickness(0,0,0,10) };
                Content = stack;

                var model = BindingContext as MoltenCore.Data.DTO.Mobile.UI.InfoItemGroup;
                var titleStack = new StackLayout() { Padding = new Thickness(10,10,10,10), BackgroundColor = ShellTheme.Dark , Orientation = StackOrientation.Horizontal};
                var title = new Label() { VerticalOptions = LayoutOptions.Center, FontSize = 14, TextColor = Color.White, Text = model.Title, MaxLines = 1, LineBreakMode = LineBreakMode.TailTruncation };
                var icon2 = new Label() { VerticalOptions = LayoutOptions.Center,  Text = FontAwesomeIcons.UnicodeForCssClass(model.Icon), TextColor = Color.White, FontFamily = font, FontSize = 14 };
                titleStack.Children.Add(icon2);
                titleStack.Children.Add(title);
                stack.Children.Add(titleStack);
                foreach (var items in model.Groups)
                {
                    var itemStack = new StackLayout() { Padding = new Thickness(15, 15, 15, 15), Orientation = StackOrientation.Horizontal, HorizontalOptions = LayoutOptions.Fill };
                    var icon = new Label() { VerticalOptions = LayoutOptions.Center, Text = FontAwesomeIcons.UnicodeForCssClass(items.Icon), FontFamily = font, FontSize = 12 };
                    var key = new Label() { VerticalOptions = LayoutOptions.Center, Text = items.Title, FontAttributes = FontAttributes.Bold, FontSize = 12 };
                    itemStack.Children.Add(icon);
                    itemStack.Children.Add(key);

                    var val = new Label() { HorizontalOptions = LayoutOptions.EndAndExpand, Text = items.Value, FontSize = 12 };
                    itemStack.Children.Add(val);
                    
                    if(items != model.Groups.Last())
                    {
                        var line = new Frame() { Padding = new Thickness(0, 1, 0, 0), Margin = new Thickness(0, 0, 0, 0), VerticalOptions = LayoutOptions.Start, BackgroundColor = Color.LightGray };
                        itemStack.Children.Add(line);
                    }

                    stack.Children.Add(itemStack);
                } 
            }
        }
    }

    /*
      <StackLayout Padding="15,15,15,15" Orientation="Horizontal" HorizontalOptions="FillAndExpand">
                                    <Label Text="Name" />
                                    <Label HorizontalOptions="EndAndExpand" Text="James Roche" />
                                </StackLayout>
                                <Frame Padding="0,0,0,0" Margin="0,0,0,0" VerticalOptions="Start" BackgroundColor="LightGray" />
     */
}