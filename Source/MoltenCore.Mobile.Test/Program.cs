using Autofac;
using Microsoft.Extensions.DependencyInjection;
using MoltenCore.Mobile.Network;
using MoltenCore.Mobile.Session;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xamarin.Essentials.Implementation;
using Xamarin.Essentials.Interfaces;
using Microsoft.AspNetCore.SignalR.Client;
using MoltenCore.Mobile.Network.Services;
using System.Diagnostics;

namespace MoltenCore.Mobile.Test
{
    class Program
    {
        static HubClientBase client = new HubClientBase("https://portal.clickride.app/hubs/chat?access_token=eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiamFtZXMucm9jaGVAbW9sdGVubW91c2UuY28udWsiLCJqdGkiOiI2MWVmYzZkYi0xOTE0LTQ5YjEtOTRmZi1jNTQ4M2Y1NzY4NjAiLCJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDYvaWRlbnRpdHkvY2xhaW1zL3JvbGUiOlsibW9sdGVubW91c2UiLCJzdGFmZiIsInVzZXIiLCJzdXBlcmFkbWluIl0sImV4cCI6MTU5OTU1MjkyMSwiaXNzIjoiaHR0cHM6Ly9sb2NhbGhvc3Q6NDQzMTMiLCJhdWQiOiJodHRwczovL2xvY2FsaG9zdDo0NDMxMyJ9.yQOUsFBXyrxqAd5K6EiHA4YSNgHtPgnnqbsxMYHak-Y");
        static void Main(string[] args)
        {
            Doit();
           // XamarinReflection.Run();
           // MobileSession.ApiUrl = "https://localhost:44313";
           // MobileSession.ApiUrl = "https://coredev.moltenmouse.uk";
           // Derp();
            Console.ReadLine();
        }

        public static async Task Doit()
        {
            await client.Connect();
            client.Hub.On<string>("Hello", (x) => {
                var xs = "";
            });
            client.Hub.On<string>("UserInfo", (x) => {
                var xs = "";
            });
            client.Hub.On<string>("Info", (x) => {
                var xs = "";
            });
            var ret = await client.Invoke<string>("UserInfo", 5);
            var re2t = await client.Invoke<string>("Info", 5);
        }

        static async Task Derp()
        {
            int i = 0;
            while (i < 1000)
            {
                i++;
                await DoIt();
            }
        }

        static async Task DoIt()
        {
            try
            {
               // var login = await MobileSession.Current.Login("", "");
               if(!MobileSession.Current.IsLoggedIn)
                {
                    var login2 = await MobileSession.Current.Login("james.roche@moltenmouse.co.uk", "Pa$$word001!");
                }
                var core = new CoreClient();
                var start = DateTime.Now;
              
                var end = DateTime.Now;
                Trace.WriteLine(end - start);
            }
            catch (Exception e)
            {
                var s = "";
            }
        }
    }
}
