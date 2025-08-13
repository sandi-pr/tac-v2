using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PushSharp.Apple;
using PushSharp.Common;
using PushSharp.Google;

namespace MoltenCore.Utility.Communication
{
    public class PushProvider
    {
        public ProviderTypes Provider { get; set; }
        ApnsServiceBroker Apns { get; set; }
        GcmServiceBroker Fcm { get; set; }
        public string Key { get; set; }

        public static Dictionary<string, PushProvider> Providers = new Dictionary<string, PushProvider>();
        static object _locker = new object();
        static Dictionary<INotification,AwaitedNotification> AwaitedNotifications = new Dictionary<INotification,AwaitedNotification>();
        public class AwaitedNotification
        {
            public INotification Notification { get; set; } 
            public bool Success { get; set; }
            public bool Finished { get; set; }
        }
        public static PushProvider GetAppleProvider(string appname, Guid appid, string certPath, string certPassword, bool sandbox)
        {
            var key = appname + "_" + appid.ToString() + "_apple";
            if(Providers.ContainsKey(key))
            {
                return Providers[key];
            }
            else
            {
                Trace.WriteLine("Initializing push notifications broker for " + key);
                ApnsConfiguration.ApnsServerEnvironment mode = ApnsConfiguration.ApnsServerEnvironment.Production;
                if (sandbox) { mode = ApnsConfiguration.ApnsServerEnvironment.Sandbox; }
                var n = new PushProvider() { Provider = ProviderTypes.Apple, Key = key };
                n.Apns = new ApnsServiceBroker(new ApnsConfiguration(mode,certPath, certPassword));
                n.Apns.OnNotificationFailed += (notification, aggregateEx) => {
                    n.ApnsFailed(notification, aggregateEx);
                };
                n.Apns.OnNotificationSucceeded += (notification) => {
                    n.ApnsSucceeded(notification);
                };
                n.Apns.Start();
                Providers[key] = n;
                return n;
            }
        }

        public void ApnsSucceeded(ApnsNotification notification)
        {
            AwaitedNotifications[notification].Success = true;
            AwaitedNotifications[notification].Finished = true;
            Trace.WriteLine("APNS Message send success for " + Key);
        }

        public void ApnsFailed(ApnsNotification notification, AggregateException error)
        {
            AwaitedNotifications[notification].Success = false;
            AwaitedNotifications[notification].Finished = true;
            error.Handle(ex => {
                // See what kind of exception it was to further diagnose
                if (ex is ApnsNotificationException notificationException)
                {
                    // Deal with the failed notification
                    var apnsNotification = notificationException.Notification;
                    var statusCode = notificationException.ErrorStatusCode;
                    Trace.WriteLine("APNS Message send fail for " + Key + " - " + notificationException.ErrorStatusCode.ToString());
                }
                else
                {
                    // Inner exception might hold more useful information like an ApnsConnectionException	
                    Trace.WriteLine("APNS Message send fail for " + Key + " - " + ex.InnerException.Message);
                }
                // Mark it as handled
                return true;
            });
        }

        public void GcmSucceeded(GcmNotification notification)
        {
            AwaitedNotifications[notification].Success = true;
            AwaitedNotifications[notification].Finished = true;
            Trace.WriteLine("APNS Message send success for " + Key);
        }

        public void GcmFailed(GcmNotification notification, AggregateException error)
        {
            AwaitedNotifications[notification].Success = false;
            AwaitedNotifications[notification].Finished = true;
            error.Handle(ex => {
                // See what kind of exception it was to further diagnose
                if (ex is GcmNotificationException notificationException)
                {
                    // Deal with the failed notification
                    var apnsNotification = notificationException.Notification;
                    var statusCode = notificationException.Description;
                    Trace.WriteLine("APNS Message send fail for " + Key + " - " + statusCode);
                }
                else
                {
                    // Inner exception might hold more useful information like an ApnsConnectionException	
                    Trace.WriteLine("APNS Message send fail for " + Key + " - " + ex.InnerException.Message);
                }
                // Mark it as handled
                return true;
            });
        }

        public static PushProvider GetAndroidProvider(string appname, Guid appid, string apikey, string clientid, string bundle)
        {
            var key = appname + "_" + appid.ToString() + "_apple";
            if (Providers.ContainsKey(key))
            {
                return Providers[key];
            }
            else
            {
                Trace.WriteLine("Initializing push notifications broker for " + key);
                var n = new PushProvider() { Provider = ProviderTypes.Google, Key = key };
                var config = new GcmConfiguration(clientid, apikey, bundle);
                config.GcmUrl = "https://fcm.googleapis.com/fcm/send";
                
                n.Fcm = new GcmServiceBroker(config);
                n.Fcm.OnNotificationFailed += (notification, aggregateEx) => {
                    n.GcmFailed(notification, aggregateEx);
                };
                n.Fcm.OnNotificationSucceeded += (notification) => {
                    n.GcmSucceeded(notification);
                };
                n.Fcm.Start();
                Providers[key] = n;
                return n;
            }
        }


        public async Task<SendPushResult> Send(string token, string message, string subject, object body)
        {
            if (Provider == ProviderTypes.Apple)
            {
                var payload = new ExpandoObject() as dynamic;
                payload.aps = new ExpandoObject() as dynamic;
                payload.aps.alert = new ExpandoObject() as dynamic;
                payload.aps.alert.title = subject;
                payload.aps.alert.body = message;
                payload.aps.extra = body;
                var json = JsonConvert.SerializeObject(payload);
                var not = new ApnsNotification()
                {
                    DeviceToken = token,
                    Payload = JObject.Parse(json)
                };
                lock (_locker)
                {
                    AwaitedNotifications.Add(not, new AwaitedNotification() { Notification = not });
                }
                Apns.QueueNotification(not);
                var waitedFrom = DateTime.Now;
                while (true)
                {
                    if (AwaitedNotifications[not].Finished)
                    {
                        var result = AwaitedNotifications[not];
                        lock (_locker)
                        {
                            AwaitedNotifications.Remove(not);
                        }
                        return new SendPushResult() { Success = result.Success };
                    }
                    await Task.Delay(1);
                }
            }
            else
            {
                var payload = new ExpandoObject() as dynamic;
                payload.title = subject;
                payload.body = message;
                var notification = JsonConvert.SerializeObject(payload);

                var dataPayload = new ExpandoObject() as dynamic;
                dataPayload.title = subject;
                dataPayload.body = message;
                dataPayload.extra = body;
                string dataJson = JsonConvert.SerializeObject(dataPayload);

                var not = new GcmNotification()
                {
                    RegistrationIds = new List<string>() { token },
                    Notification = JObject.Parse(notification),
                   // Data = JObject.Parse(dataJson)
                };

                lock(_locker)
                {
                    AwaitedNotifications.Add(not, new AwaitedNotification() { Notification = not });
                }
                Fcm.QueueNotification(not);
                var waitedFrom = DateTime.Now;
                while (true)
                {
                    if (AwaitedNotifications[not].Finished)
                    {
                        var result = AwaitedNotifications[not];
                        lock (_locker)
                        {
                            AwaitedNotifications.Remove(not);
                        }
                        return new SendPushResult() { Success = result.Success };
                    }
                    await Task.Delay(5);
                }
            }
        }

        public class SendPushResult
        {
            public bool Success { get; set; }
        }

        public enum ProviderTypes
        {
            Apple,
            Google
        }
    }
}
