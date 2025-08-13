using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class ListingSortViewModel : BasePageViewModel
    {
        public Command AscendingCommand { get; set; }
        public Command DescendingCommand { get; set; }
        Action Finish { get; set; }

        string _search;
        public string Search
        {
            get { return _search; }
            set { _search = value; OnPropertyChanged(nameof(Fields)); }
        }
        public ListingViewModelContext Context { get; set; }
        public List<SortModel> Fields
        {
            get
            {
                var ret = Context?.SortFields.Select(s => new SortModel() { 
                    Icon = FontAwesomeIcons.UnicodeForCssClass(s.Icon),
                    Name = s.DisplayName,
                    Item = s,
                    IsEnabled = Context.SortField == s.Name
                }).ToList();

                if(!String.IsNullOrEmpty(Search))
                {
                    ret = ret.Where(w => w.Name.ToLower().Contains(Search.ToLower())).ToList(); ;
                }

                return ret;
            }
        }

        internal void Selected(SortModel sortModel)
        {
            Context.SortField = sortModel.Item.Name;
            OnPropertyChanged(nameof(Fields));
        }

        public ListingSortViewModel(BasePage page, ListingViewModelContext context, Action finish) : base(page)
        {
            Context = context;
            page.Title = "Sort by Field";
            Finish = finish;
            AscendingCommand = new Command(async () => {
                Page.Navigation.PopModalAsync();
                Finish = null;
            });
            DescendingCommand = new Command(async () => {
                Page.Navigation.PopModalAsync();
                Finish = null;
            });
        }

        public class SortModel
        {
            public string Icon { get;  set; }
            public string Name { get;  set; }
            public SortField Item { get;  set; }
            public bool IsEnabled { get;  set; }
        }
    }
}
