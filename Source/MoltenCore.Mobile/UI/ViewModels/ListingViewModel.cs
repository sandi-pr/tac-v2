using MoltenCore.Mobile.UI;
using System;
using MoltenCore.Mobile.UI.Views;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Mobile.Network;
using System.Linq;
using System.Collections.ObjectModel;
using MoltenCore.Mobile.Network.Services;
using ZXing.Net.Mobile.Forms;
using MoltenCore.Mobile.Session;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class ListingViewModel : BasePageViewModel
    {
        public ListingViewModelContext Model { get; set; }
        public string Context { get; set; }
        public string ParentId { get; set; }
        public string ParentType { get; set; }
        public CoreClient Client = new CoreClient();
        public ObservableCollection<ListingItem> Data { get; set; } = new ObservableCollection<ListingItem>();

        public ObservableCollection<ListingItem> ListData
        {
            get
            {
                if (Model?.DisplayMode == ListingDisplayMode.List) { return Data; }
                return null;
            }
        }

        public ObservableCollection<ListingItem> GridData
        {
            get
            {
                if (Model?.DisplayMode == ListingDisplayMode.Grid) { return Data; }
                return null;
            }
        }

        public bool ShowGrid
        {
            get
            {
                if (Model?.DisplayMode == ListingDisplayMode.Grid) { return true; }
                return false;
            }
        }

        public bool ShowList
        {
            get
            {
                if (Model?.DisplayMode == ListingDisplayMode.List) { return true; }
                return false;
            }
        }


        public ListingViewModel(BasePage page, string context, string parentId = null, string parentType = null) : base(page)
        {
            ParentId = parentId;
            ParentType = parentType;
            Context = context;

            RefreshCommand = new Command(() => {
                this.LoadData();
            });

            AddCommand = new Command(async () => {
               await Page.Navigation.PushModalAsync(new NavigationPage(new FormPage(null, context, parentId, parentType) {  }));
            });

            FiltersCommand = new Command(async () => {
               await  Page.Navigation.PushModalAsync(new NavigationPage(new ListingFiltersPage(Model, delegate {
                    LoadData();
                })));
            });

            SortCommand = new Command(async () => {
                await Page.Navigation.PushModalAsync(new NavigationPage(new ListingSortPage(Model, delegate
                {
                    LoadData();
                })));
            });

            SearchCommand = new Command(async () =>
            {
                var search = await InputDialogue("Search", "", "search..", Model.SearchTerm, Keyboard.Default, 999, "Search", "Cancel");
                if (search != null)
                {
                    Model.SearchTerm = search;
                    LoadData();
                }
            });

            ScanCommand = new Command(async () =>
            {
                bool isProcessing = false;
                Device.BeginInvokeOnMainThread(async () =>
                {
                    var scanPage = new ZXingScannerPage(new ZXing.Mobile.MobileBarcodeScanningOptions() { AutoRotate = true });
                    scanPage.Appearing += delegate
                    {
                        scanPage.IsScanning = true;
                    };
                    scanPage.OnScanResult += (result) =>
                    {
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            if(!isProcessing)
                            {
                                isProcessing = true;
                                var full = result.Text;
                                var serverScanResult = await Client.Scanned(Context, full);
                                var nav = Page.Navigation;
                                await Page.Navigation.PopModalAsync();
                                if(serverScanResult.Items.Any())
                                {
                                    if(serverScanResult.Items.First().Action == MoltenCore.Data.DTO.EntityScanResults.ActionType.ViewDetails)
                                    {
                                        var details = new DetailsPage(serverScanResult.Items.First().Id.ToString(), serverScanResult.Items.First().Type);
                                        var done = await details.Populate();
                                        if (done)
                                        {
                                            await Page.Navigation.PushAsync(details);
                                        }
                                    }
                                }
                                isProcessing = false;
                            }
                        });
                    };

                    await Page.Navigation.PushModalAsync(scanPage);
                    scanPage.IsScanning = true;
                });
            });
        }

        DateTime LastAutoLoad = DateTime.Now.AddDays(-1);
        public override async Task OnAppearing()
        {
            if (LastAutoLoad < DateTime.Now.AddSeconds(-15))
            { 
                await LoadData();
                LastAutoLoad = DateTime.Now;
            }
        }

        bool HasSetup = false;
        public async Task Setup()
        {
            IsBusy = true;
            if (!HasSetup) { await Task.Delay(100);  HasSetup = true; }
            Model = await Client.ListingContext(Context);
            if(Model != null)
            {
                if (Model.Actions.Any() && !Page.ToolbarItems.Any())
                {
                    var actions = new ToolbarItem();
                    actions.Command = new Command(async () => {
                        // var clicked = await SelectionSheet("Actions", data.Actions.Select(s => s.Name).ToArray());
                        await MobileSession.Current.CurrentPage.Navigation.PushModalAsync(new NavigationPage(new CommandPickerPage(Model)) { BarBackgroundColor = ShellTheme.Primary });
                    });
                    actions.IconImageSource = new FontImageSource() { Glyph = FontAwesomeIcons.EllipsisV, FontFamily = (OnPlatform<string>)Application.Current.Resources["FontAwesome"], Size = 22 };
                    Page.ToolbarItems.Add(actions);
                }
                await LoadData();
            }
            IsBusy = false;
        }

        internal async Task ItemSelected(ListingItem selectedItem)
        {
            if (selectedItem == null) { return; }
            IsBusy = true;
            try
            {
                if (Model.ActionType == ListingActionType.Details)
                {
                    // await Shell.Current.GoToAsync(selectedItem.Route);
                    var details = new DetailsPage(selectedItem.Id, selectedItem.Type);
                    var done = await details.Populate();
                    if (done)
                    {
                        await Page.Navigation.PushAsync(details);
                    }
                }
                else
                {
                    await Page.Navigation.PushModalAsync(new NavigationPage(new FormPage(selectedItem.Id, Context)));
                }
            }
            catch(Exception e)
            {

            }

            IsBusy = false;
        }

        public async Task LoadData()
        {
            if(Model == null)
            {
                await Setup();
            }
            else
            {
                IsBusy = true;
                try
                {
                    if(ParentId != null)
                    {
                        var result = await Client.ChildListingPage(ParentId,ParentType ,Context, Model?.PageSize ?? 100, Model.Page, Model?.SearchTerm ?? "", Model?.SortField ?? "", Model?.Descending ?? false, Model.Filters.Where(w => w.Enabled).ToList());
                        if (result != null)
                        {
                            Data = new ObservableCollection<ListingItem>(result);
                            OnPropertyChanged(nameof(Data));
                            OnPropertyChanged(nameof(ShowGrid));
                            OnPropertyChanged(nameof(ShowList));
                            OnPropertyChanged(nameof(ListData));
                            OnPropertyChanged(nameof(GridData));
                        }
                    }
                    else
                    {
                        var result = await Client.ListingPage(Context, Model?.PageSize ?? 100, Model.Page, Model?.SearchTerm ?? "", Model?.SortField ?? "", Model?.Descending ?? false, Model.Filters.Where(w => w.Enabled).ToList());
                        if (result != null)
                        {
                            Data = new ObservableCollection<ListingItem>(result);
                            OnPropertyChanged(nameof(Data));
                            OnPropertyChanged(nameof(ShowGrid));
                            OnPropertyChanged(nameof(ShowList));
                            OnPropertyChanged(nameof(ListData));
                            OnPropertyChanged(nameof(GridData));
                        }
                    }
                }
                catch
                {
                    await Alert("Error","Oops something went wrong.");
                }
                IsBusy = false;

            }
        }
        bool IsLoadingNextPage = false;
        public async Task NextPage()
        {
            if(!IsLoadingNextPage)
            {
                IsLoadingNextPage = true;

                if (ParentId != null)
                {
                    var result = await Client.ChildListingPage(ParentId, ParentType, Context, Model?.PageSize ?? 100, Model.Page + 1, Model?.SearchTerm ?? "", Model?.SortField ?? "", Model?.Descending ?? false, Model.Filters.Where(w => w.Enabled).ToList());
                    if (result != null)
                    {
                        if (result.Any())
                        {
                            Model.Page = Model.Page + 1;
                            foreach (var item in result)
                            {
                                Data.Add(item);
                            }
                            OnPropertyChanged(nameof(Data));
                            OnPropertyChanged(nameof(ShowGrid));
                            OnPropertyChanged(nameof(ShowList));
                            OnPropertyChanged(nameof(ListData));
                            OnPropertyChanged(nameof(GridData));
                        }
                    }
                }
                else
                {
                    var result = await Client.ListingPage(Context, Model.PageSize, Model.Page + 1, Model.SearchTerm ?? "", Model.SortField ?? "", Model?.Descending ?? false, Model.Filters.Where(w => w.Enabled).ToList());
                    if (result != null)
                    {
                        if (result.Any())
                        {
                            Model.Page = Model.Page + 1;
                            foreach (var item in result)
                            {
                                Data.Add(item);
                            }
                            OnPropertyChanged(nameof(Data));
                            OnPropertyChanged(nameof(ShowGrid));
                            OnPropertyChanged(nameof(ShowList));
                            OnPropertyChanged(nameof(ListData));
                            OnPropertyChanged(nameof(GridData));
                        }
                    }
                }
               
                IsLoadingNextPage = false;
            }
        }

        internal void ItemAppearing(int itemIndex)
        {
            if(itemIndex == Data.Count - 1)
            {
                NextPage();
            }
        }

        internal void Scrolled()
        {
            
        }


        public Command AddCommand { get; set; }

        public Command RefreshCommand { get; set; }

        public Command FiltersCommand { get; set; }
        public Command SortCommand { get; set; }

        public Command DownloadCommand { get; set; }

        public Command SearchCommand { get; set; }
        public Command ScanCommand { get; set; }
    }
}
