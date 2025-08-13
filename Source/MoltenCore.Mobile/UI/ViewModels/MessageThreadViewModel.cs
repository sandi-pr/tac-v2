using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Mobile.UI.Views;
using System.Threading.Tasks;
using Xamarin.Forms;
using MoltenCore.Mobile.Network.Services;
using MoltenCore.Data.DTO.Users;
using System.Collections.ObjectModel;
using System.Linq;
using MoltenCore.Mobile.Network.Hubs;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class MessageThreadViewModel : BasePageViewModel
    {
        public string Id { get; set; }
        public MessageThreadViewModel(MessageThreadPage page, Guid id) : base(page)
        {
            Id = id.ToString();
            SendCommand = new Command((x) =>{ SendMessage(x); });
            Load();
        }

        public Command SendCommand { get; set; }
        public string Message { get; set; }

        public override async Task OnAppearing()
        {
            ChatHub.Current.MessageRecieved += Current_MessageRecieved;
            Task.Run(async delegate
            {
                await Task.Delay(500);
                Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(() =>
                {
                    (Page as MessageThreadPage).FocusEntry();
                });
            });
        }

        private void Current_MessageRecieved(object sender, ChatHub.Events.MessageRecievedArgs e)
        {
            if(e.Thread == Id)
            {
                var bottom = AtBottom();
                Messages.Add(e.Message);
                if(bottom)
                {
                    ScrollToBottom(true);
                }
            }
        }

        public override async Task OnDisappearing()
        {
            ChatHub.Current.MessageRecieved -= Current_MessageRecieved;
        }

        internal async Task Typing()
        {
            await ChatHub.Current.Typing(Id);
        }

        public ObservableCollection<ChatMessage> Messages { get; private set; } = new ObservableCollection<ChatMessage>();

        public async Task Load()
        {
            var thread = await ChatHub.Current.Room(Id);
            Page.Title = thread.Name;
            if(thread != null)
            {
                var messages = await ChatHub.Current.MessagesBefore(Id, DateTime.Now);
                if(messages != null)
                {
                    messages.ForEach(f => Messages.Add(f));
                    ScrollToBottom(true);
                }
            }
        }

        public void ScrollToBottom(bool animated)
        {
            var atBottom = (Page as MessageThreadPage).AtBottom();
            (Page as MessageThreadPage).ScrollTo(Messages.Last(), animated);
        }

        public bool AtBottom()
        {
            return (Page as MessageThreadPage).AtBottom();
        }

         
        public async Task SendMessage(object sender)
        {
            var sent = await ChatHub.Current.SendMessage(Id, Message.Trim().Replace(Environment.NewLine, ""));
            if(sent)
            {
                Message = null;
                OnPropertyChanged(nameof(Message));
            }
            else
            {
                Alert("Error","Message did not send.");
            }
        }
    }
}
