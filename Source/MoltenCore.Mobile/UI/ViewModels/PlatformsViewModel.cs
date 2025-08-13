using MoltenCore.Mobile.UI;
using System;
using MoltenCore.Mobile.UI.Views;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;
using System.Threading.Tasks;
using Xamarin.Essentials;
using System.Linq;
using MoltenCore.Data.DTO.Mobile;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using MoltenCore.Mobile.Core.UI.Models;
using ZXing.Net.Mobile.Forms;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class PlatformsViewModel : BasePageViewModel
    {
        public PlatformsViewModel(PlatformsPage page) : base(page)
        {
            UpdateList();
            AddCommand = new Command(async () => {
                var selected = await SelectionSheet("Add Platform", new string[] { "Scan QR Code", "Enter Manualy" });
                if (selected == "Scan QR Code")
                {
                    Scan();
                }
                if (selected == "Enter Manualy")
                {
                    var name = await InputDialogue("Name", "", "name..", "", Keyboard.Default, 999, "Next", "Cancel");
                    var url = await InputDialogue("Base Url", "", "url..", "", Keyboard.Default, 999, "Next", "Cancel");
                    var email = await InputDialogue("Email", "", "name..", "", Keyboard.Default, 999, "Finish", "Cancel");
                    var platform = new Platform() { BaseUrl = url, Email = email, Name = name, UserName = "" };
                    Storage.Current.Platforms.Add(platform);
                    Storage.Current.Save();
                    UpdateList();
                    OnPropertyChanged(nameof(Data));
                }
            });
        }

        public void UpdateList()
        {
            Data.Clear();
            Storage.Current.Platforms.ForEach(f => Data.Add(f));
        }

        public Command AddCommand { get; set; }

        public ObservableCollection<Platform> Data { get; set; } = new ObservableCollection<Platform>();

        public async Task Scan()
        {
            var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
            if (status == PermissionStatus.Granted)
            {
                var scanPage = new ZXingScannerPage(new ZXing.Mobile.MobileBarcodeScanningOptions() { AutoRotate = true });
                scanPage.Appearing += delegate {
                    scanPage.IsScanning = true;
                };
                scanPage.OnScanResult += (result) => {
                    Device.BeginInvokeOnMainThread(async () => {
                        var full = result.Text;
                        var success = false;
                        try
                        {
                            var platform = JsonConvert.DeserializeObject<Platform>(full);
                            if(platform.BaseUrl != null && platform.Name != null)
                            {
                                success = true;
                                Storage.Current.Platforms.Add(platform);
                                Storage.Current.Save();
                                UpdateList();
                            }
                        }
                        catch
                        {

                        }

                        if (success)
                        {
                        }
                        else
                        {
                            Page.DisplayAlert("Invalid QR Code", "This QR code does not contain a valid platform description", "Ok");
                        }
                        await Page.Navigation.PopModalAsync();
                    });
                };

                await Page.Navigation.PushModalAsync(scanPage);
            }
            else
            {
                var request = await Permissions.RequestAsync<Permissions.Camera>();
                if (request == PermissionStatus.Granted)
                {
                    await Scan();
                }
            }
        }

        internal async Task Selected(Platform platform)
        {
            Storage.Current.CurrentPlatform = platform;
            Storage.Current.Save();
            await Page.Navigation.PopAsync();
        }
    }
}
