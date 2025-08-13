using MoltenCore.Mobile.UI;
using System;
using MoltenCore.Mobile.UI.Views;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using MoltenCore.Mobile.Network;
using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Mobile.Network.Services;
using System.Linq;
using Xamarin.Forms;
using MoltenCore.Mobile.Session;
using MoltenCore.Data.DTO.Interactions;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class FormViewModel : BasePageViewModel
    {
        public CoreClient Client = new CoreClient();
        public MobileFormContext Model { get; set; }

        public enum MobileFormModes
        {
            Entity,
            InputDialogue
        }
        public MobileFormModes Mode { get; set; } = MobileFormModes.Entity;
        public string Type { get; set; }
        public string Id { get; set; }

        public string ParentType { get; set; }
        public string ParentId { get; set; }

        public bool IsCreate
        {
            get
            {
                return Id == null;
            }
        }

        public bool IsParentCreate
        {
            get
            {
                return ParentId != null;
            }
        }

        public FormViewModel(BasePage page, string id, string type, string parentType = null, string parentId = null, bool redirectAfterCreate = true) : base(page)
        {
            Id = id;
            Type = type;
            RedirectAfterCreate = redirectAfterCreate;
            SaveCommand = new Command(() => { SaveForm(); });
            BackCommand = new Command(() => { Page?.Navigation.PopModalAsync(); });
            ParentType = parentType;
            ParentId = parentId;
        }

        public FormViewModel(BasePage page, InputDialogueModel model, Action<InputDialogueResponse> save) : base(page)
        {
            Mode = MobileFormModes.InputDialogue;
            var form = new MobileFormContext() { Sections = new List<FormSection>(), Title = model.Title };
            foreach(var sec in model.Inputs.GroupBy(g => g.Group))
            {
                var secUI = new FormSection() { Title = sec.Key, Fields = new List<MobileFormField>() };
                form.Sections.Add(secUI);
                foreach (var field in sec)
                {
                    var fieldUI = new MobileFormField() { Name = field.Name, Title = field.Name, Icon = field.Icon ?? "fa fa-circle", Type = FieldMetaType.Text, Value = new FormFieldValue() { Value = field.GetValue()?.ToString() } };
                    switch (field.Type)
                    {
                        case InputDialogueInputType.Text:
                            fieldUI.Type = FieldMetaType.Text;
                            break;
                        case InputDialogueInputType.DateTime:
                            fieldUI.Type = FieldMetaType.DateTime;
                            break;
                        case InputDialogueInputType.Time:
                            fieldUI.Type = FieldMetaType.Time;
                            break;
                        case InputDialogueInputType.Date:
                            fieldUI.Type = FieldMetaType.Date;
                            break;
                        case InputDialogueInputType.Password:
                            fieldUI.Type = FieldMetaType.Password;
                            break;
                        case InputDialogueInputType.Email:
                            fieldUI.Type = FieldMetaType.Email;
                            break;
                        case InputDialogueInputType.Int:
                            fieldUI.Type = FieldMetaType.Number;
                            break;
                        case InputDialogueInputType.Decimal:
                            fieldUI.Type = FieldMetaType.Number;
                            break;
                        case InputDialogueInputType.Currency:
                            fieldUI.Type = FieldMetaType.Currency;
                            break;
                        case InputDialogueInputType.MultilineText:
                            fieldUI.Type = FieldMetaType.TextArea;
                            break;
                        case InputDialogueInputType.Entity:
                            fieldUI.Type = FieldMetaType.Entity;
                            break;
                        case InputDialogueInputType.Picker:
                            fieldUI.Type = FieldMetaType.Dropdown;
                            fieldUI.Options = field.PickerOptions.Select(o => new FormFieledAnswerOption() { Name = o.Title, Value = o.Value?.ToString()  }).ToList();
                            break;
                    }
                    secUI.Fields.Add(fieldUI);
                }
            }
            Model = form;
            SaveCommand = new Command(() => { 
                var ret = new InputDialogueResponse(true);
                var allOuts = Model.Sections.SelectMany(s => s.Fields).Select(s => new { Title = s.Title, Value = s.Value.Value });
                foreach(var field in model.Inputs)
                {
                    var match = allOuts.FirstOrDefault(f => f.Title == field.Name);
                    field.CastAndSetValue(match?.Value);
                    ret.Inputs.Add(new InputDialogueResponse.Output() { Type = field.Type, Name = field.Name, Value = field.GetValue() });
                }
                Page?.Navigation.PopModalAsync();
                save(ret); 
            });
            BackCommand = new Command(() => { save(new InputDialogueResponse(false)); Page?.Navigation.PopModalAsync(); });
            FormView?.ReDrawForm();
        }
        public bool RedirectAfterCreate { get; set; }
        public Command SaveCommand { get; set; }
        public Command BackCommand { get; set; }
        public FormView FormView { get;  set; }

        public async Task FormFieldChanged(MoltenCore.Data.DTO.Mobile.UI.MobileFormField field)
        {
            if (Mode == MobileFormModes.InputDialogue) { return; }
            var all = Model.AllFields();
            var updateResults = await Client.FormFieldChanged(Model.Type, Model.Id, field, all);
            if (updateResults != null)
            {
                Model.Hidden = updateResults.Hidden;
                Model.ReadOnly = updateResults.ReadOnly;
                if(updateResults.Updates.Any())
                {
                    foreach (var update in updateResults.Updates)
                    {
                        var match = all.FirstOrDefault(s => s.Name == update.Name);
                        if (match != null)
                        {
                            match.Valid = update.Valid;
                            match.ValidationError = update.ValidationError;
                            match.Value = update.Value;
                            match.Options = update.Options;
                            match.HasChanged = false;
                        }
                    }
                }
                OnPropertyChanged(nameof(Model));
                FormView?.ReDrawForm();
            }
        }

        public async Task SaveForm()
        {
            try
            {
                IsBusy = true;
                var saved = await Client.Saveform(Model);
                IsBusy = false;
                if (saved != null)
                {
                    if(!saved.Success)
                    {
                        await Alert("Error", "Saving failed.");
                    }
                    else
                    {
                        var isCreate = Model.Id == null;
                        Model = saved;
                        if(Page is FormPage && isCreate)
                        {
                            if(RedirectAfterCreate)
                            {
                                IsBusy = true;
                                var details = new DetailsPage(Model.Id, Model.Type);
                                var done = await details.Populate();
                                IsBusy = false;
                                await Page.Navigation.PopModalAsync();
                                if (done)
                                {
                                    await MobileSession.Current.CurrentPage.Navigation.PushAsync(details);
                                }
                            }
                            else
                            {
                                await Page.Navigation.PopModalAsync();
                            }
                        }
                        OnPropertyChanged(nameof(Model));
                    }
                }
                else
                {
                    await Alert("Error", "Saving failed.");
                }
            }
            catch
            {

            }
            IsBusy = false;
        }

        internal void UpdateMetadata(string id, string type)
        {
            if (id != Id && Type != type)
            {
                Type = type;
                Id = id;
            }
        }

        public bool HasInit = false;
        public override async Task OnAppearing()
        {
            if(!HasInit)
            {
                await LoadData();
                HasInit = true;
            }
        }

        public async Task LoadData()
        {
            if (Mode == MobileFormModes.InputDialogue) { return; }
            if (HasInit) { return; }
            HasInit = true;
            IsBusy = true;
            try
            {
                var form = await Client.Form(Type, Id, ParentType, ParentId);
                if(form != null)
                {
                    Model = form;
                    OnPropertyChanged(nameof(Model));
                    FormView?.ReDrawForm();
                }
            }
            catch(Exception e)
            {

            }
            IsBusy = false;
        }
    }
}
 