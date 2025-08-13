using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.DTO.Mobile;
using MoltenCore.Mobile.Network;
using MoltenCore.Mobile.Network.Services;
using MoltenCore.Mobile.Session;
using MoltenCore.Mobile.UI.ViewModels;
using MoltenCore.Mobile.UI.Views;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using ZXing.Net.Mobile.Forms;

namespace MoltenCore.Mobile.UI
{
    public class BasePage : ContentPage
    {
        public static List<Type> DefinedPages
        {
            get
            {
                var types = AppDomain.CurrentDomain.GetAssemblies().Where(w => !w.FullName.Contains("Pomelo")).SelectMany(s => s.GetTypes()).Where(w => w.BaseType == typeof(BasePage)).ToList();
                return types;
            }
        }
        View _CoreContent;
        public View CoreContent
        {
            get { return _CoreContent; }
            set { _CoreContent = value; ContentChanged(); }
        }
        public Grid ContentGrid { get; set; }

        public void SetupPage()
        {
            ContentGrid = new Grid();
            Content = ContentGrid;
            ContentGrid.Children.Add(CoreContent);
            GenerateGridItems();
        }
       
        public void GenerateGridItems()
        {
            ContentGrid.Children.Add(CreateModalContainer());
            ContentGrid.Children.Add(CreateLoadingGrid());
            ContentGrid.Children.Add(CreateToastContainer());
        }

        private Frame CreateLoadingGrid()
        {
            var frame = new Frame() { BackgroundColor = ShellTheme.Dark, IsVisible = false, VerticalOptions = LayoutOptions.FillAndExpand, HorizontalOptions = LayoutOptions.FillAndExpand , Padding = new Thickness(0,0,0,0), Margin = new Thickness(0,0,0,0)};
           // var inner = new Frame() { HeightRequest = 100, WidthRequest = 100, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center , BackgroundColor = Color.Transparent};
            var activity = new ActivityIndicator() { Color = Color.White, IsRunning = true, VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.Center, HeightRequest = 50, WidthRequest = 50 };

            frame.SetBinding(Frame.IsVisibleProperty, new Binding("IsBusy"));

            frame.Content = activity;
           // inner.Content = activity;
            return frame;
        }

        private StackLayout ModalContainer { get; set; }
        private StackLayout CreateModalContainer()
        {
            var frame = new StackLayout() { HeightRequest = Height, BackgroundColor = Color.FromRgba(0, 0, 0, 0.5), IsVisible = false, VerticalOptions = LayoutOptions.FillAndExpand, HorizontalOptions = LayoutOptions.FillAndExpand, Padding = new Thickness(0, 0, 0, 0), Margin = new Thickness(0, 0, 0, 0) };
            ModalContainer = frame;
            return frame;
        }
        public async Task<bool> ShowModal(string title, View content, bool showCancel, string cancelButton = "Cancel", string okButton = "Ok")
        {
            var frame = new Frame() { HorizontalOptions = LayoutOptions.FillAndExpand, VerticalOptions = LayoutOptions.CenterAndExpand, BackgroundColor = Color.White,  Padding = new Thickness(0, 0, 0, 0), Margin = new Thickness(20,20,20,20) };
            var finished = false;
            var result = false;
            var grid = new Grid() { VerticalOptions = LayoutOptions.CenterAndExpand, HorizontalOptions = LayoutOptions.FillAndExpand };
            grid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(45) });
            grid.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(45) });
            frame.Content = grid;

            var header = new StackLayout() { BackgroundColor = ShellTheme.Dark, Orientation = StackOrientation.Horizontal, Padding = new Thickness(10,0,10,0) };
            var titleView = new Label() { TextColor = Color.White, FontSize = 18, Text = title, VerticalOptions = LayoutOptions.Center };
            header.Children.Add(header);
            grid.Children.Add(header,0,0);

          
            var contentFrame = new ScrollView() { HorizontalOptions = LayoutOptions.FillAndExpand, Margin = new Thickness(0, 0, 0, 0), Padding = new Thickness(10, 10, 10, 10)};
            contentFrame.Content = content;
            contentFrame.SizeChanged += (s, e) =>
            {
                if(contentFrame.Height > Height - 200)
                {
                    contentFrame.HeightRequest = Height - 200;
                }
            };
            grid.Children.Add(contentFrame,0,1);



            var footer = new StackLayout() { BackgroundColor = Color.Transparent, Orientation = StackOrientation.Horizontal, HorizontalOptions = LayoutOptions.EndAndExpand, Padding = new Thickness(10, 0, 10, 0) };
            var success = new Label() { Margin = new Thickness(7,0,7,0), FontAttributes =  FontAttributes.Bold, FontSize = 16, TextTransform = TextTransform.Uppercase, TextColor = ShellTheme.Success, Text = okButton, HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Center };
            if(showCancel)
            {
                var cancel = new Label() { Margin = new Thickness(7, 0, 7, 0), FontAttributes = FontAttributes.Bold, FontSize = 16, TextTransform = TextTransform.Uppercase, TextColor = ShellTheme.Danger, Text = cancelButton, HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Center };
                footer.Children.Add(cancel);
               
                cancel.GestureRecognizers.Add(new TapGestureRecognizer(async (x, y) =>
                {
                    frame.FadeTo(0);
                    await frame.ScaleTo(0, 200);
                    ModalContainer.Children.Remove(frame);
                    ModalContainer.IsVisible = false;
                    result = false;
                    finished = true;
                }));
            }
            footer.Children.Add(success);
            grid.Children.Add(footer,0,2);

            success.GestureRecognizers.Add(new TapGestureRecognizer(async (x, y) =>
            {
                frame.FadeTo(0);
                await frame.ScaleTo(0, 200);
                ModalContainer.Children.Remove(frame);
                ModalContainer.IsVisible = false;
                result = true;
                finished = true;
            }));

            if (ModalContainer != null)
            {
                ModalContainer.IsVisible = true;
                ModalContainer.Children.Add(frame);
                frame.Opacity = 0;
                frame.Scale = 0;
                frame.FadeTo(1, 200);
                await frame.ScaleTo(1,200);                
            }

            while(!finished)
            {
                await Task.Delay(1);
            }

            return result;
        }

        private StackLayout ToastContainer { get; set; }
        private StackLayout CreateToastContainer()
        {
            var frame = new StackLayout() { BackgroundColor = Color.Transparent, IsVisible = false, VerticalOptions = LayoutOptions.End, HorizontalOptions = LayoutOptions.FillAndExpand, Padding = new Thickness(0, 0, 0, 0), Margin = new Thickness(1, 1, 1, 1) };
            
            ToastContainer = frame;
            return frame;
        }


        public async Task ShowToast(string message, Action click = null, string clickTitle = "View Details", string title = null, bool dark = true, int duration = 3000)
        {
            while(ToastContainer.Children.Count > 0)
            {
                await Task.Delay(1);
            }
            bool finished = false;
            var started = DateTime.Now;
            var frame = new Frame() { HorizontalOptions = LayoutOptions.FillAndExpand, BackgroundColor = Color.White, Margin = new Thickness(20, 20, 20, 20), Padding = new Thickness(10,10,10,10) };
            var stack = new StackLayout();
            if (dark) { frame.BackgroundColor = ShellTheme.Dark; }

            if (title != null)
            {
                var lblTitle = new Label() { Text = title.ToUpper(), FontAttributes = FontAttributes.Bold };
                stack.Children.Add(lblTitle);
                if (dark) { lblTitle.TextColor = Color.White; }
            }

            var lbl = new Label() { Text = message };
            stack.Children.Add(lbl);
            if (dark) { lbl.TextColor = Color.White; }

            if (click != null)
            {
                var btnFrame = new Frame() { BackgroundColor = ShellTheme.Success, Padding = new Thickness(5,4,5,4), Margin = new Thickness(0,0,0,0), HorizontalOptions = LayoutOptions.End};
                var btn = new Label() { FontAttributes = FontAttributes.Bold, FontSize = 14, Text = clickTitle, BackgroundColor = Color.Transparent, TextColor = Color.White  };
                btn.GestureRecognizers.Add(new TapGestureRecognizer((x,y) => { 
                    finished = true;
                    click();
                }));
                btnFrame.Content = btn;
                stack.Children.Add(btnFrame);
            }

            frame.Content = stack;


            frame.BorderColor = Color.Transparent;
            if (ToastContainer != null)
            {
                ToastContainer.IsVisible = true;
                var startx = frame.TranslationX;
                ToastContainer.Children.Add(frame);
                frame.TranslationX = -Width;
                frame.Opacity = 0;
                frame.FadeTo(1, 200);
                await frame.TranslateTo(startx, frame.TranslationY, 200);
                while(!finished)
                {
                    await Task.Delay(5);
                    if (started.AddMilliseconds(duration) < DateTime.Now) { break; }
                }
                await frame.FadeTo(0);
                ToastContainer.Children.Remove(frame);
                ToastContainer.IsVisible = false;
            }
        }

        private void ContentChanged()
        {
            SetupPage();
            OnContentChanged();
        }

        public virtual void OnContentChanged()
        {

        }

        protected override bool OnBackButtonPressed()
        {

            Back();
            return true;
            return base.OnBackButtonPressed();
        }

        public async Task Back()
        {
            var shell = (Shell.Current as BaseShell);
            if(shell != null)
            {
                await shell.GoBack();
            }
        }
        public async Task<ImagePickerResponse> ImagePicker(ImagePickerModel model)
        {
            ImagePickerResponse ret = null;
            var page = new PhotoPickerPage(model, (x) => {
                ret = x;
            });
            var nav = new NavigationPage(page);
            await Navigation.PushModalAsync(nav);
            while (true)
            {
                if (ret != null) { break; }
                await Task.Delay(100);
            }
            return ret;
        }
        public async Task Alert(string title, string message, string button = "Ok")
        {            
            await DisplayAlert(title, message, button);
        }

        public async Task<bool> Dialogue(string title, string message, string positive = "Ok", string negative = "Cancel")
        {
            return await DisplayAlert(title, message, positive, negative);
        }

        public async Task<string> SelectionSheet(string title, string[] buttons, string negative = "Cancel")
        {
            return await DisplayActionSheet(title, negative, null, buttons);
        }


        public async Task<string> SelectionSheet(SelectionSheetModel model)
        {
            string ret = null;
            bool done = false;
            var nav = new NavigationPage(new ListPickerPage(model, (item) => {
                ret = item?.Title;
                done = true;
            }));
            await Navigation.PushModalAsync(nav);
            while(true)
            {
                if (done) { break; }
                await Task.Delay(100);
            }
            return ret;
        }
        public async Task<RequestSignatureResponse> RequestSignature(RequestSignatureModel model)
        {
            RequestSignatureResponse ret = null;
            var nav = new NavigationPage(new SignaturePage(model, (x) => {
                ret = x;
            }));
            await Navigation.PushModalAsync(nav);
            while(true)
            {
                if (ret != null) { break; }
                await Task.Delay(100);
            }
            return ret;
        }
        public async Task<string> Scan(string title, string text, string negative = "Cancel")
        {
            bool hasComplete = false;
            string response = null;
            Device.BeginInvokeOnMainThread(async () =>
            {
                var scanPage = new ZXingScannerPage(new ZXing.Mobile.MobileBarcodeScanningOptions() { AutoRotate = true });
                scanPage.Appearing += delegate
                {
                    scanPage.IsScanning = true;
                };
                scanPage.OnScanResult += (result) =>
                {
                    response = result.Text;
                    hasComplete = true;
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        var nav = this.Navigation;
                        await this.Navigation.PopModalAsync();
                    });
                };

                await this.Navigation.PushModalAsync(scanPage);
                scanPage.IsScanning = true;
            });

            while(true)
            {
                if (hasComplete) { break; }
                await Task.Delay(100);
            }
            return response;
        }

        public async Task<RequestImageResponse> RequestImage(RequestImageModel model)
        {
            var photo = await MobileSession.Current.GetImage(model.Title, model.AllowSavedImage, model.AllowCamera, model.AskToSave, model.AllowCropping, model.RearCamera, model.MaxDimension, model.Compression);
            if (photo != null)
            {
                if (photo.Success)
                {
                    if (photo.Path != null)
                    {
                        var bytes = Convert.ToBase64String(System.IO.File.ReadAllBytes(photo.Path));
                        return new RequestImageResponse(true) { ImageBase64 = bytes, Format = RequestImageResponse.Formats.Jpg, Filename = Path.GetFileName(photo.Path) };
                    }
                }
            }
            return new RequestImageResponse(false);
        }

        public async Task<bool> EntityActionStarted(Guid model)
        {
            if(this is CommandPickerPage)
            {
                await ((this as CommandPickerPage).BindingContext as CommandPickerViewModel).ActionStarted(model);
            }
            return true;
        }

        public async Task<bool> EntityActionEnded(Guid model)
        {
            if (this is CommandPickerPage)
            {
                await ((this as CommandPickerPage).BindingContext as CommandPickerViewModel).ActionEnded(model);
            }
            return true;
        }

        public async Task<string> InputDialogue(string title, string message, string placeholder, string initialValue, Keyboard kb, int maxLength, string positive, string negative)
        {
            return await DisplayPromptAsync(title, message, positive, negative, placeholder, maxLength, kb, initialValue);
        }

        public async Task<InputDialogueResponse> InputDialogue(InputDialogueModel model)
        {
            var complete = false;
            InputDialogueResponse ret = null;
            var form = new FormPage(model, (x) => {
                ret = x;
                complete = true;
            });
            var nav = new NavigationPage(form);
            await Navigation.PushModalAsync(nav);
            while(true)
            {
                await Task.Delay(100);
                if (complete) { break; }
            }
            return ret;
            /*
            if(model.Inputs.Count == 999)
            {
                Keyboard kb = Keyboard.Text;
                if (model.Inputs[0].Type == InputDialogueInputType.Currency) { kb = Keyboard.Numeric; }
                if (model.Inputs[0].Type == InputDialogueInputType.Decimal) { kb = Keyboard.Numeric; }
                var ret = await DisplayPromptAsync(model.Title, model.Text, model.Ok, model.Cancel, model.Inputs[0].Placeholder, 9999, kb, model.Inputs[0].GetValue()?.ToString());
                if (ret != null) {
                    var response = new InputDialogueResponse(true);
                    (response as InputDialogueResponse).Inputs = model.Inputs.Select(s => new InputDialogueResponse.Output() { Name = s.Name, Type = s.Type, Value = s.GetValue() }).ToList();
                    return response;
                }
            }
            if(model.Inputs.Count > 0)
            {
                var ok = await DisplayAlert(model.Title, model.Text, model.Ok, model.Cancel);
                if(ok)
                {
                    foreach (var input in model.Inputs)
                    {
                        Keyboard kb = Keyboard.Text;
                        if (input.Type == InputDialogueInputType.Currency) { kb = Keyboard.Numeric; }
                        if (input.Type == InputDialogueInputType.Decimal) { kb = Keyboard.Numeric; }
                        if (input.Type == InputDialogueInputType.Email) { kb = Keyboard.Email; }
                        if (input.Type == InputDialogueInputType.Int) { kb = Keyboard.Numeric; }
                        if (input.Type == InputDialogueInputType.Password) { kb = Keyboard.Text; }
                        
                        var result = await DisplayPromptAsync(model.Title, input.DisplayName, "Next", "Cancel", input.Placeholder, -1, kb, input.GetValue()?.ToString());
                        if(result != null)
                        {
                            input.CastAndSetValue(result);
                        }
                        else
                        {
                            var response =  new InputDialogueResponse(false);
                            (response as InputDialogueResponse).Inputs = model.Inputs.Select(s => new InputDialogueResponse.Output() { Name = s.Name, Type = s.Type, Value = s.GetValue() }).ToList();
                            return response;
                        }
                    }
                    var final = new InputDialogueResponse(true);
                    (final as InputDialogueResponse).Inputs = model.Inputs.Select(s => new InputDialogueResponse.Output() { Name = s.Name, Type = s.Type, Value = s.GetValue() }).ToList();
                    return final;
                }

            }
            return new InputDialogueResponse(false);*/
        }

        public  Task<string> RequestPassword()
        {
            var tcs = new TaskCompletionSource<string>();
            Navigation.PushModalAsync(new LoginPasswordPage(tcs));
            return tcs.Task;
        }

        public static List<MobilePageMeta> PageMeta()
        {
            var ret = new List<MobilePageMeta>();
            var types = DefinedPages;
            foreach(var pageType in types)
            {
                var item = new MobilePageMeta();
                item.Name = pageType.Name;
                item.FullName = pageType.FullName;
                
                foreach(var con in pageType.GetConstructors())
                {
                    var args = con.GetParameters();
                    var structor = new MobilePageMeta.Constructor();
                    foreach(var arg in args)
                    {
                        structor.Arguments.Add(new MobilePageMeta.Constructor.Argument() { 
                            Index = args.IndexOf(arg),
                            Name = arg.Name,
                            Type = arg.ParameterType.FullName,
                            Assembly = arg.ParameterType.Assembly.FullName
                        });
                    }
                    item.Constructors.Add(structor);
                }
                ret.Add(item);
            }

            return ret;
        }

        public static List<BasePage> PageStack { get; set; } = new List<BasePage>();
        public static BasePage CurrentPage { get; set; }
        public DateTime Launched = DateTime.Now;

        public BasePage() { }



        public void OnTouch()
        {
            MobileSession.Current.OnTouch(this);
            Touches++;
        }

        int Touches { get; set; }
        public BasePageViewModel BindingContextModel
        {
            get
            {
                if (BindingContext != null && BindingContext as BasePageViewModel != null)
                {
                    return BindingContext as BasePageViewModel;
                }
                return null;
            }
        }
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            PageStack.Remove(this);
            var duration = DateTime.Now - Launched;
            MobileSession.Current.CompletedPageSession(this, duration, Touches);
            MobileSession.Current.OnPageDisappearing(this);
            BindingContextModel?.BaseOnDisappearing();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CurrentPage = this;
            PageStack.Add(this);
            Launched = DateTime.Now;
            MobileSession.Current.OnPageAppearing(this);
            BindingContextModel?.BaseOnAppearing();
           // ReadUI();
        }


        protected override void OnBindingContextChanged()
        {
            BindingContextModel?.BaseOnPageBindingContextChanged();
            base.OnBindingContextChanged();
        }

      
    }
}
