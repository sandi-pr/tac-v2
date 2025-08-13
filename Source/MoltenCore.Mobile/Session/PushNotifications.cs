using Plugin.PushNotification;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Mobile.Session
{
    public class PushHandler : IPushNotificationHandler
    {
        public void OnAction(NotificationResponse response)
        {

        }

        public void OnError(string error)
        {

        }

        public void OnOpened(NotificationResponse response)
        {
             MobileSession.Current.NotificationRecieved(response.Data);
        }

        public void OnReceived(IDictionary<string, object> parameters)
        {
            MobileSession.Current.NotificationRecieved(parameters);
        }

    }
}
