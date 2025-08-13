using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Foundation;
using MoltenCore.Mobile.UI;
using UIKit;

using Plugin.PushNotification;
using MoltenCore.Mobile.Session;

namespace MoltenCore.Mobile.iOS
{
    public  class CoreAppDelegate : global::Xamarin.Forms.Platform.iOS.FormsApplicationDelegate
    {
        public override bool FinishedLaunching(UIApplication uiApplication, NSDictionary launchOptions) 
        {
            PushNotificationManager.Initialize(launchOptions, new PushHandler(), true);
            return base.FinishedLaunching(uiApplication, launchOptions);
        }

        [Export("gestureRecognizer:shouldReceiveTouch:")]
        public bool ShouldReceiveTouch(UIGestureRecognizer gestureRecognizer, UITouch touch)
        {
            BasePage.CurrentPage?.OnTouch();
            return false;
        }

        public override void RegisteredForRemoteNotifications(UIApplication application, NSData deviceToken)
        {
            PushNotificationManager.DidRegisterRemoteNotifications(deviceToken);
        }

        public override void FailedToRegisterForRemoteNotifications(UIApplication application, NSError error)
        {
            PushNotificationManager.RemoteNotificationRegistrationFailed(error);

        }
        // To receive notifications in foregroung on iOS 9 and below.
        // To receive notifications in background in any iOS version
        public override void DidReceiveRemoteNotification(UIApplication application, NSDictionary userInfo, Action<UIBackgroundFetchResult> completionHandler)
        {

            PushNotificationManager.DidReceiveMessage(userInfo);
        }
    }
}