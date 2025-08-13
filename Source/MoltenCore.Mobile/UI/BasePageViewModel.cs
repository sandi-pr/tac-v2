using MoltenCore.Mobile.Session;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI
{
    public class BaseViewModel : INotifyPropertyChanged, IDisposable
    {

        protected bool SetProperty<T>(ref T backingStore, T value,
            [CallerMemberName] string propertyName = "",
            Action onChanged = null)
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            onChanged?.Invoke();
            OnPropertyChanged(propertyName);
            return true;
        }
        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            var changed = PropertyChanged;
            if (changed == null)
                return;

            changed.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public async Task BaseOnDisappearing()
        {
            if (TimerMode == TimerModes.WhileVisible)
            {
                StopTimer();
            }
            OnDisappearing();
        }

        public virtual async Task OnDisappearing()
        {
        }

        public async Task BaseOnAppearing()
        {
            if (TimerMode == TimerModes.WhileVisible)
            {
                StartTimer(TimerInterval, TimerMode);
            }
            OnAppearing();
        }

        public virtual async Task OnAppearing()
        {

        }

        public async Task BaseOnPageBindingContextChanged()
        {
            OnPageBindingContextchanged();
        }

        public virtual async Task OnPageBindingContextchanged()
        {

        }



        private Timer Timer { get; set; }
        private TimerModes TimerMode { get; set; }
        private int TimerInterval { get; set; }
        public enum TimerModes
        {
            None,
            WhileVisible,
            WhileLoaded
        }

        public void StartTimer(int intervalSeconds, TimerModes mode = TimerModes.WhileVisible)
        {
            TimerMode = mode;
            TimerInterval = intervalSeconds;
            if (Timer == null)
            {
                Timer = new Timer(BaseTimerTicked, null, TimeSpan.Zero, TimeSpan.FromSeconds(intervalSeconds));
            }
            else
            {
                Timer.Change(TimeSpan.Zero, TimeSpan.FromSeconds(intervalSeconds));
            }
        }

        private void BaseTimerTicked(object state)
        {
            Task.Run(async delegate {
                await TimerTicked();
            });
        }
        public virtual async Task TimerTicked()
        {

        }

        public void StopTimer()
        {
            Timer?.Change(Timeout.Infinite, 0);
        }

        public void Dispose()
        {
            StopTimer();
            Timer = null;
        }
        #endregion
    }
    public class BaseControlViewModel : BaseViewModel, IDisposable
    {
        public View Control { get; set; }
        public BasePage Page { get; set; }
        public BasePageViewModel BasePageViewModel
        {
            get
            {
                if(Page != null)
                {
                    if (Page.BindingContext != null && Page.BindingContext is BasePageViewModel)
                    {
                        return Page.BindingContext as BasePageViewModel;
                    }
                }
                return null;
            }
        }
        public BaseControlViewModel(View control, BasePage page)
        {
            Page = page;
            Control = control;
            MobileSession.Current.Log("Initialized Control View Model : " + this.GetType().Name + " with Page : " + (page?.GetType().Name ?? "NO PAGE"));
        }
        public void Dispose()
        {
            Control = null;
            Page = null;
            base.Dispose();
        }
    }
    public class BasePageViewModel : BaseViewModel, IDisposable
    {
        public void Dispose()
        {
            Page = null;
            base.Dispose();
        }
        public BasePage Page { get;  set; }
        public BasePageViewModel(BasePage page)
        {
            Page = page;
            MobileSession.Current.Log("Initialized Page View Model : " + this.GetType().Name + " with Page : " + (page?.GetType().Name ?? "NO PAGE"));
        }

        public async Task Push(BasePage page)
        {
            await Page.Navigation.PushAsync(page);
        }

        public async Task PushModal(BasePage page)
        {
            await Page.Navigation.PushModalAsync(page);
        }

        public async Task Back()
        {
            await Page.Navigation.PopAsync();
        }

        public async Task BackToRoot()
        {
            await Page.Navigation.PopToRootAsync();
        }

        public async Task ModalBac()
        {
            await Page.Navigation.PopModalAsync();
        }

        public MobileSession Session
        {
            get { return MobileSession.Current; }
        }

        public async Task Toast(string message, string title = null, Action clicked = null, string button = "View Details", int duration = 3000)
        {
            await Page.ShowToast(message, clicked, button,title, true,duration);
        }

        public async Task ToastLight(string message, string title = null, Action clicked = null, string button = "View Details", int duration = 3000)
        {
            await Page.ShowToast(message, clicked, button, title, false, duration);
        }

        public async Task<bool> Modal(string title, View content, bool showCancel, string cancelButton = "Cancel", string okButton = "Ok")
        {
            return await Page.ShowModal(title, content, showCancel, cancelButton, okButton);
        }

        public async Task Alert(string title, string message, string button = "Ok")
        {
            await Page.Alert(title,message,button);
        }

        public async Task<bool> Dialogue(string title, string message, string positive = "Ok", string negative = "Cancel")
        {
            return await Page.Dialogue(title,message,positive,negative);
        }

        public async Task<string> SelectionSheet(string title, string[] buttons,  string negative = "Cancel")
        {
            return await Page.SelectionSheet(title,buttons,negative);
        }

        public async Task<string> InputDialogue(string title, string message, string placeholder, string initialValue, Keyboard kb, int maxLength, string positive, string negative)
        {
            return await Page.InputDialogue(title,message,placeholder,initialValue,kb,maxLength,positive,negative);
        }
        public async Task<string> InputBox()
        {
            return await Page.RequestPassword();
        }
        

        bool isBusy = false;
        public bool IsBusy
        {
            get { return isBusy; }
            set { SetProperty(ref isBusy, value); OnPropertyChanged(nameof(NotBusy)); }
        }

        public bool NotBusy
        {
            get { return !IsBusy; }
        }

        string title = string.Empty;
        public string Title
        {
            get { return title; }
            set { SetProperty(ref title, value); }
        }
    }
}
