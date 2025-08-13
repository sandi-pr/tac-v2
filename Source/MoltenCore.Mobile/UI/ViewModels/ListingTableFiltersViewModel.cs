using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class ListingFiltersViewModel : BasePageViewModel
    {
        public Command CancelCommand { get; set; }
        Action Finish { get; set; }

        string _search;
        public string Search
        {
            get { return _search; }
            set { _search = value; OnPropertyChanged(nameof(Filters)); }
        }
        public ListingViewModelContext Context { get; set; }
        public List<FilterModel> Filters
        {
            get
            {
                var ret = Context?.Filters.Where(w => w.Options.Any()).Select(s => new FilterModel() { 
                    Icon = FontAwesomeIcons.UnicodeForCssClass(s.Icon),
                    Name = s.DisplayNane,
                    Item = s
                }).ToList();

                if(!String.IsNullOrEmpty(Search))
                {
                    ret = ret.Where(w => w.Name.ToLower().Contains(Search.ToLower())).ToList(); ;
                }

                return ret;
            }
        }
        public ListingFiltersViewModel(BasePage page, ListingViewModelContext context, Action finish) : base(page)
        {
            Context = context;
            page.Title = "Filters";
            Finish = finish;
            CancelCommand = new Command(async ()=> {
                Page.Navigation.PopModalAsync();
                Finish = null;
            });
        }

        public class FilterModel
        {
            public string Icon { get; internal set; }
            public string Name { get; internal set; }
            public FilterItem Item { get; internal set; }
        }
    }
}
