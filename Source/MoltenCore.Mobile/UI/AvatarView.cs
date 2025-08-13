using MoltenCore.Data.DTO.Users;
using MoltenCore.Mobile.Session;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Xamarin.Forms;
using Xamarin.Forms.Shapes;

namespace MoltenCore.Mobile.UI
{
    public class AvatarView : ContentView
    {
        public static readonly BindableProperty UserProperty = BindableProperty.Create(nameof(User), typeof(User), typeof(AvatarView), default(User));

    
        public User User { get => (User)GetValue(UserProperty); set { SetValue(UserProperty, value); Draw(); } }
   
        int _size = 100;
        public int Size
        {
            get { return _size; }
            set { _size = value;Draw(); }
        }
        public AvatarView() { }
        public AvatarView(User user) { User = user; }

        bool HasImage
        {
           get { return User?.Avatar != null; }
        }
        protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            base.OnPropertyChanged(propertyName);
            if(propertyName == "User")
            {
                Draw();
            }
        }

        public void Draw()
        {
            var avatar = User?.Avatar;
            var color = Color.FromHex(User?.UserColor ?? "#000000");
            var initials = User?.Initials ?? "??";
            if (HasImage)
            {
                var image = new Image() { HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center };
                image.WidthRequest = Size;
                image.HeightRequest = Size;
                image.Clip = new EllipseGeometry() { Center = new Point(Size / 2, Size / 2), RadiusX = Size/2, RadiusY = Size /2 };
                image.Source = new UriImageSource() { Uri = new Uri(MobileSession.ApiUrl + avatar) };
                Content = image;
            }
            else
            {
                var Stack = new StackLayout() { HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center };
                Stack.BackgroundColor = color;
                Stack.Clip = new EllipseGeometry() { Center = new Point(Size / 2, Size / 2), RadiusX = Size / 2, RadiusY = Size / 2 };
                Stack.WidthRequest = Size;
                Stack.HeightRequest = Size;
                var lbl = new Label() { FontSize = Size / 3, Text = initials, TextColor = Color.White, BackgroundColor = color, HorizontalOptions = LayoutOptions.FillAndExpand, VerticalOptions = LayoutOptions.FillAndExpand, HorizontalTextAlignment = TextAlignment.Center, VerticalTextAlignment = TextAlignment.Center};
                Stack.Children.Add(lbl);
                Content = Stack;
            }
        }
    }
}
