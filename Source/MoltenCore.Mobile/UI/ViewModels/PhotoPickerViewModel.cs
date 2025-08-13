using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class PhotoPickerViewModel : BasePageViewModel
    {
        public ImagePickerModel Model { get; set; }
        public ImagePickerResponse Response { get; set; } = new ImagePickerResponse() { Items = new List<MoltenCore.Data.DTO.ImagePickerItem>(), SelectedIndexes = new List<int>() };


        ObservableCollection<PickerItem> _Options;
        public ObservableCollection<PickerItem> Options
        {
            get
            {
                if (_Options != null) { return _Options; }

                _Options = new ObservableCollection<PickerItem>( Model.Images.Select(s => new PickerItem { 
                    Selected = Response.Items.Contains(s),
                    Item = s,
                    ImageUrl = s.ImageUrl
                }));

                return _Options;
            }
        }
        Action<ImagePickerResponse> Finish;
        public Command CancelCommand { get; set; }
        public Command ConfirmCommand { get; set; }

        public string CancelText
        {
            get { return Model?.Cancel ?? "Cancel"; }
        }

        public string ConfirmText
        {
            get { return Model?.Confirm ?? "Confirm"; }
        }

        public PhotoPickerViewModel(BasePage page, ImagePickerModel model, Action<ImagePickerResponse> finish) : base(page)
        {
            Model = model;
            Finish = finish;
            page.Title = model.Title ?? "Image Picker";
            if (page.Title == "") { page.Title  = "Image Picker"; }
            CancelCommand = new Command(async () => {
                Cancel();
            });
            ConfirmCommand = new Command(async () => {
                Confirm();
            });
        }

        internal void Selected(PickerItem selectedItem)
        {
            if(selectedItem != null)
            {
                if(Response.Items.Contains(selectedItem.Item))
                {
                    Response.Items.Remove(selectedItem.Item);
                    selectedItem.Selected = false;
                }
                else
                {
                    selectedItem.Selected = true;
                    Response.Items.Add(selectedItem.Item);
                }
                Response.SelectedIndexes = Response.Items.Select(s => Model.Images.IndexOf(s)).ToList();

                int index = Options.IndexOf(selectedItem);
                Options.Remove(selectedItem);
                Options.Insert(index, selectedItem);
            }
        }

        public async Task Confirm()
        {
            Response.Confirmed = true;
            Page.Navigation.PopModalAsync();
            Finish(Response);
            Finish = null;
        }

        public async Task Cancel()
        {
            Page.Navigation.PopModalAsync();
            Finish(Response);
            Finish = null;
        }
        public class PickerItem
        {
            public bool Selected { get;  set; }
            public ImagePickerItem Item { get;  set; }
            public string ImageUrl { get;  set; }

            public Color Color
            {
                get { return Selected ? ShellTheme.Success : Color.Transparent; }
            }
        }
    }
}
