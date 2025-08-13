using MoltenCore.Mobile.Session;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Xamarin.Forms;
using MoltenCore.Mobile.UI.ViewModels;
namespace MoltenCore.Mobile.UI.Controls.Form
{
    public class ImageFormControl : BaseFormControl
    {
        public ImageFormControl(FormViewModel vm, MoltenCore.Data.DTO.Mobile.UI.MobileFormField field) : base(vm, field)
        {
        }
        public StackLayout ValueStack { get; private set; }
        public Image Image { get; private set; }
        public StackLayout ButtonStack { get; private set; }
        public Button ChangeButton { get; private set; }
        public Button ClearButton { get; private set; }

        public override void GenerateField()
        {
            var bg = OuterContainer.BackgroundColor;
            ValueStack = new StackLayout() { Orientation = StackOrientation.Vertical, HorizontalOptions = LayoutOptions.FillAndExpand, Spacing = 5 };
            InnerContainer.Content = ValueStack;
            InnerContainer.Padding = new Thickness(0, 0, 0, 0);
            InnerContainer.Margin = new Thickness(0, 0, 0, 0);
            OuterContainer.BackgroundColor = Color.Transparent;

            var imageData = Field.Value.ToImage();
            var frame = new Frame() { HeightRequest = 140, Padding = new Thickness(0,0,0,0),BackgroundColor = bg,  Margin = new Thickness(0,0,0,0), CornerRadius = 2, HorizontalOptions = LayoutOptions.Fill, VerticalOptions = LayoutOptions.Fill };
            Image = new Image() { HeightRequest = 140, BackgroundColor = ShellTheme.Dark, HorizontalOptions =  LayoutOptions.Fill, VerticalOptions = LayoutOptions.Fill };
            if (imageData.HasImage) { Image.Source = ImageSource.FromUri(new Uri(imageData.Thumbnail)); }
            else if (imageData.HasLocalPath) { 
                Image.Source = ImageSource.FromFile(imageData.LocalPath); 
            }
            frame.Content = Image;
            
            ButtonStack = new StackLayout() { Orientation = StackOrientation.Horizontal, HorizontalOptions = LayoutOptions.FillAndExpand };
            ChangeButton = new Button() { Text = "Change..", BackgroundColor = ShellTheme.Success, HorizontalOptions = LayoutOptions.FillAndExpand };
            if (Field.Value.Value == null) { ChangeButton.Text = "Pick.."; }
            ClearButton = new Button() { Text = "Clear", BackgroundColor = ShellTheme.Danger, HorizontalOptions = LayoutOptions.FillAndExpand };
            ClearButton.Clicked += (x,y) => {
                Field.Value.FromImage(null);
                Image.Source = null;
            };
            ChangeButton.Clicked += async (x, y) => {
                var file = await MobileSession.Current.GetImage(Field.Name);
                if(file != null && file.Success)
                {
                    imageData.Thumbnail = null;
                    imageData.Url = null;
                    imageData.LocalPath = file.Path;
                    imageData.Data = file.ToBase64();
                    Field.Value.FromImage(imageData);
                    Image.Source = ImageSource.FromFile(imageData.LocalPath);
                }
            };
            ButtonStack.Children.Add(ChangeButton);
            ButtonStack.Children.Add(ClearButton);

            ValueStack.Children.Add(frame);
            ValueStack.Children.Add(ButtonStack);

            DidRender = true;
        }
    }
}
