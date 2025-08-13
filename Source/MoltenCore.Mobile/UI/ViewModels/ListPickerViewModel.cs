using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class ListPickerViewModel : BasePageViewModel
    {
        string _search;
        public string Search
        {
            get { return _search; }
            set { _search = value; OnPropertyChanged(nameof(Options)); }
        }
        public MobileFormField Field { get; set; }
        public SelectionSheetModel SelectionSheet { get; set; }
        public List<PickerItem> Options
        {
            get
            {
                if(Field != null)
                {
                    var ret = Field.Options.Select(s => new PickerItem { 
                        Name = s.Name,
                        Icon = (s.Icon != null) ? FontAwesomeIcons.UnicodeForCssClass(s.Icon) : null,
                        Selected = Field.Value.Value == s.Value,
                        Color = (Field.Value.Value == s.Value) ? ShellTheme.Primary : ShellTheme.Dark,
                        Item = s
                    }).ToList();

                    if(!String.IsNullOrEmpty(Search))
                    {
                        ret = ret.Where(w => w.Name.ToLower().Contains(Search.ToLower())).ToList();
                    }
                    return ret;
                }
                if(SelectionSheet != null)
                {
                    var ret = SelectionSheet.Buttons.Select(s => new PickerItem
                    {
                        Name = s.Title,
                        Icon = (s.Icon != null) ? FontAwesomeIcons.UnicodeForCssClass(s.Icon) : null,
                        Color =  ShellTheme.Dark,
                        SelectionSheetItem = s
                    }).ToList();

                    if (!String.IsNullOrEmpty(Search))
                    {
                        ret = ret.Where(w => w.Name.ToLower().Contains(Search.ToLower())).ToList();
                    }
                    return ret;
                }
                return new List<PickerItem>();
            }
        }
        Action Finish;
        Action<ListItem> SelectionSheetFinish;
        public Command CancelCommand { get; set; }
        public bool ShowSearch
        {
            get { return Options.Count > 8; }
        }
        public ListPickerViewModel(BasePage page, MobileFormField field, Action finish) : base(page)
        {
            Field = field;
            Finish = finish;
            page.Title = field.Title;
            CancelCommand = new Command(async () => {
                Page.Navigation.PopModalAsync();
                Finish = null;
            });
        }


        public ListPickerViewModel(BasePage page, SelectionSheetModel model, Action<ListItem> finish) : base(page)
        {
            SelectionSheet = model;
            SelectionSheetFinish = finish;
            page.Title = model.Title;
            CancelCommand = new Command(async () => {
                Page.Navigation.PopModalAsync();
                SelectionSheetFinish(null);
                SelectionSheetFinish = null;
            });
        }

        internal void Selected(PickerItem formFieledAnswerOption)
        {
            if(formFieledAnswerOption != null)
            {
                if(Field != null)
                {
                    Field.Value.Value = formFieledAnswerOption.Item.Value;
                    OnPropertyChanged(nameof(Options));
                    Page.Navigation.PopModalAsync();
                    Finish();
                    Finish = null;
                }
                if(SelectionSheet != null)
                {
                    OnPropertyChanged(nameof(Options));
                    Page.Navigation.PopModalAsync();
                    SelectionSheetFinish(formFieledAnswerOption.SelectionSheetItem);
                    SelectionSheetFinish = null;
                }
            }
        }
        public class PickerItem
        {
            public string Name { get; internal set; }
            public string Icon { get; internal set; }
            public bool Selected { get; internal set; }
            public bool ShowIcon
            {
                get { return Icon != null; }
            }
            public Color Color { get; internal set; }
            public FormFieledAnswerOption Item { get; internal set; }
            public ListItem SelectionSheetItem { get; internal set; }
        }
    }
}
