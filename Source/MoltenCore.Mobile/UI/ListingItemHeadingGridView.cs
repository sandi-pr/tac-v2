using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Xamarin.Forms;

namespace MoltenCore.Mobile.UI
{
    public class ListingItemHeadingGridView : FlexLayout
    {
        public ListingItemHeadingGridView()
        {
            var grid = this;
            this.Direction = FlexDirection.Row;
            this.AlignItems = FlexAlignItems.Start;
            this.Wrap = FlexWrap.Wrap;

            //grid.RowDefinitions.Add(new RowDefinition());
           // grid.ColumnDefinitions.Add(new ColumnDefinition());
           // grid.ColumnDefinitions.Add(new ColumnDefinition());
           // grid.ColumnDefinitions.Add(new ColumnDefinition());
        }

        protected override void OnBindingContextChanged()
        {
            var font = (OnPlatform<string>)Application.Current.Resources["FontAwesome"];
            var context = BindingContext as MoltenCore.Data.DTO.Mobile.UI.ListingItem;
            if (context == null) { return; }

            int i = 0;
            foreach (var item in context.Values)
            {
                if(item.Value == null || item.Value == "" ||  item.Value == "...")
                {
                    continue;
                }
                var frame = new Frame() { BackgroundColor = Color.FromHex("#eaeaea"), CornerRadius = 5, Padding  = new Thickness(3,3,3,3), Margin = new Thickness(0,5,8,5)  };
                var cont = new StackLayout() { Orientation = StackOrientation.Horizontal, Spacing = 2};
                var icon = new Label() { TextColor = ShellTheme.Dark, VerticalOptions = LayoutOptions.Center, Text = FontAwesomeIcons.UnicodeForCssClass(item.Icon), FontFamily = font, FontSize = 10 };
                var title = new Label() { TextColor = ShellTheme.Dark, MaxLines = 1, FontSize = 10, FontAttributes = FontAttributes.Bold, Text = item.Title};
                var value = new Label() { TextColor = ShellTheme.Dark, MaxLines = 1, FontSize = 10, Text = item.Value };
                cont.Children.Add(icon);
                cont.Children.Add(title);
                cont.Children.Add(value);
                frame.Content = cont;
                if (i == 0)
                {
                    Children.Add(frame);
                }
                if (i == 1)
                {
                    Children.Add(frame);
                }
                if (i == 2)
                {
                    Children.Add(frame);
                }
                i++;
                if (i == 3) { i = 0; }
            }

            base.OnBindingContextChanged();
        }
    }

    /*
     public class ListingItemHeadingGridView : Grid
    {
        public ListingItemHeadingGridView()
        {
            var grid = this;
            grid.RowDefinitions.Add(new RowDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition() );
            grid.ColumnDefinitions.Add(new ColumnDefinition() );
            grid.ColumnDefinitions.Add(new ColumnDefinition() );
        }

        protected override void OnBindingContextChanged()
        {
            var context = BindingContext as MoltenCore.Data.DTO.Mobile.UI.ListingItem;
            if (context == null) { return; }
            var col0 = new StackLayout() { Spacing =8};
            var col1 = new StackLayout() { Spacing =8 };
            var col2 = new StackLayout() { Spacing = 8 };
            Children.Add(col0);
            Children.Add(col1);
            Children.Add(col2);

            SetColumn(col0, 0);
            SetColumn(col1, 1);
            SetColumn(col2, 2);

            int i = 0;
            foreach(var item in context.Values)
            {
                var cont = new StackLayout();
                var title = new Label() { MaxLines = 1, FontSize = 10, FontAttributes = FontAttributes.Bold,  Text = item.Title};
                var value = new Label() { MaxLines = 1, FontSize = 10, Text = item.Value };
                cont.Children.Add(title);
                cont.Children.Add(value);
                if (i == 0)
                {
                    col0.Children.Add(cont);
                }
                if (i == 1)
                {
                    col1.Children.Add(cont);
                }
                if (i == 2)
                {
                    col2.Children.Add(cont);
                }
                i++;
                if (i == 3) { i = 0; }
            }

            base.OnBindingContextChanged();
        }
    }
     */
}