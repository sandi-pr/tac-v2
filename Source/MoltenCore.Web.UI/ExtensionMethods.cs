using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;
using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.Owned;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic; 
using MoltenCore.Web.UI.Components;
using MoltenCore.Web.UI.Components.Core;
using MoltenCore.Web.UI.Components.Core.ListingView;
using MoltenCore.Web.UI.Components.FormControls;
using MoltenCore.Web.UI.ViewContext;
using MoltenCore.Web.UI.ViewModels;
using MoltenCore.Web.UI.ViewModels.ModalStack;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading; 
using System.Threading.Tasks;

namespace MoltenCore.Web.UI
{
    public static class ExtensionMethods
    {
        public static bool TryGetQueryString<T>(this NavigationManager navManager, string key, out T value)
        {
            var uri = navManager.ToAbsoluteUri(navManager.Uri);

            if (QueryHelpers.ParseQuery(uri.Query).TryGetValue(key, out var valueFromQueryString))
            {
                if (typeof(T) == typeof(int) && int.TryParse(valueFromQueryString, out var valueAsInt))
                {
                    value = (T)(object)valueAsInt;
                    return true;
                }

                if (typeof(T) == typeof(string))
                {
                    value = (T)(object)valueFromQueryString.ToString();
                    return true;
                }

                if (typeof(T) == typeof(decimal) && decimal.TryParse(valueFromQueryString, out var valueAsDecimal))
                {
                    value = (T)(object)valueAsDecimal;
                    return true;
                }
            }

            value = default;
            return false;
        }


        public static async Task<object> Upload(this FileInput input)
        {
            return await input.Utility.ModalHost.ShowForResult<object>(new FormFieldUploadModalStackItem(input));
        }

        public static async Task<object> ListingViewFilters(this ListingViewComponent2 listing, FilterItem item)
        {
            return await listing.Utility.ModalHost.ShowForResult<object>(new ListingViewModalStackItem(listing, ListingViewModalStackItem.Mode.Filters, item));
        }

        public static async Task<object> ListingViewReports(this ListingViewComponent2 listing)
        {
            return await listing.Utility.ModalHost.ShowForResult<object>(new ListingViewModalStackItem(listing, ListingViewModalStackItem.Mode.QucikFilters));
        }
        public static async Task<object> ListingViewFields(this ListingViewComponent2 listing)
        {
            return await listing.Utility.ModalHost.ShowForResult<object>(new ListingViewModalStackItem(listing, ListingViewModalStackItem.Mode.Fields));
        }
        public static async Task<object> ListingViewExport(this ListingViewComponent2 listing)
        {
            return await listing.Utility.ModalHost.ShowForResult<object>(new ListingViewModalStackItem(listing, ListingViewModalStackItem.Mode.Export));
        }

        public static async Task<object> ListingViewImport(this ListingViewComponent2 listing)
        {
            return await listing.Utility.ModalHost.ShowForResult<object>(new ListingViewModalStackItem(listing, ListingViewModalStackItem.Mode.Import));
        }

        public static async Task<object> CreateEntity(this BaseUIUtility utility, Type type, bool offerRedirect = false, bool successAlert = false, BaseEntity parent = null)
        {
            return await utility.ModalHost.ShowForResult<object>(new CreateEntityModalStackItem(type, successAlert, offerRedirect, parent));
        }

        public static async Task<T> CreateEntity<T>(this BaseUIUtility utility, bool offerRedirect = false, bool successAlert = false, BaseEntity parent = null)
        {
            var type = typeof(T);
            return (T)await utility.ModalHost.ShowForResult<object>(new CreateEntityModalStackItem(type, successAlert, offerRedirect, parent));
        }

        public static async Task TwoFactorSettings(this BaseUIUtility utility)
        {
            await utility.ModalHost.ShowForResult<object>(new TwoFactorSetupModalStackItem(utility.Session, utility));
        }

        public static async Task<BaseEntity> EditEntity(this BaseUIUtility utility, BaseEntity model, string fields = null, bool successPopup = true, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await utility.ModalHost.ShowForResult<BaseEntity>(new EditEntityModalStackItem(model, fields, successPopup, color, location));
        }

      

        public static async Task<BaseEntity> EditObject(this BaseUIUtility utility, object model, string fields = null, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await utility.ModalHost.ShowForResult<BaseEntity>(new EditObjectModalStackItem(model, fields, color, location));
        }


        public static async Task<object> Alert(this BaseUIUtility utility, string title, string text, string button = "Ok", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await utility.ModalHost.ShowForResult<object>(new AlertModalStackItem(title, text, button, size, color, location));
        }

        public static async Task<object> UploadFile(this BaseUIUtility utility, string title, string text, string allowedExtensions, string button = "Ok", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await utility.ModalHost.ShowForResult<object>(new FileUploadModalStackItem(title, text, allowedExtensions, button, size, color, location));
        }

        public static async Task EntityDetails(this BaseUIUtility utility, BaseEntity entity, SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            await utility.ModalHost.ShowForResult<object>(new EntityDetailsModalStackItem(entity, color, location));
        }

        public static async Task LocationPicker(this BaseUIUtility utility, GeoLocation location)
        {
            await utility.ModalHost.ShowForResult<object>(new MapLocationPickerStackItem(location));
        }

        public static async Task<AlertResponse> IconAlert(this BaseUIUtility utility, string title, string text, WebIcon icon, string button = "Ok", ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await utility.ModalHost.ShowForResult<AlertResponse>(new IconAlertModalStackItem(title,text,icon,button,color,location));
        }
        public static async Task<DialogueResponse> IconDialogue(this BaseUIUtility utility, string title, string text, WebIcon icon, string ok = "Ok", string cancel = "Cancel", ColorType color = ColorType.Dark)
        {
            return await utility.ModalHost.ShowForResult<DialogueResponse>(new IconDialogueModalStackItem(title,text,icon,ok,cancel,color));
        }
        
        public static async Task<DBUser> CreateUser(this BaseUIUtility utility)
        {
            return await utility.ModalHost.ShowForResult<DBUser>(new CreateUserModalStackItem());
        }
        public static async Task<DialogueResponse> Dialogue(this BaseUIUtility utility, string title, string text, string ok = "Ok", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await utility.ModalHost.ShowForResult<DialogueResponse>(new DialogueModalStackItem(title,text,ok,cancel,size,color,location));
        }


        public static async Task<bool> DeleteEntity(this BaseUIUtility utility, BaseEntity entity)
        {
            return await utility.ModalHost.ShowForResult<bool>(new DeleteEntityModalStackItem(entity, utility.Session));
        }

        public static async Task<bool> DeleteEntities(this BaseUIUtility utility, List<BaseEntity> entity)
        {
            return await utility.ModalHost.ShowForResult<bool>(new DeleteEntityModalStackItem(entity));
        }

        public static async Task<object> EntityListing(this BaseUIUtility utility, Type type, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await utility.ModalHost.ShowForResult<object>(new ListEntityModalStackItem(type,null,null, color, location));
        }

        public static async Task<object> EntityListing(this BaseUIUtility utility, Type type, BaseEntity parent, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await utility.ModalHost.ShowForResult<object>(new ListEntityModalStackItem(type, parent, utility.Session, color, location));
        }

        public static async Task<object> ImageEditor(this BaseUIUtility utility, ImageAttachment image)
        {
            return await utility.ModalHost.ShowForResult<object>(new ImageEditorModalStackItem(image));
        }

        public static async Task<InputDialogueResponse> InputDialogue(this BaseUIUtility utility, string title, string text, string inputName, InputDialogueInputType type = InputDialogueInputType.Text, string placeholder = null, string defaultvalue = null, string ok = "Ok", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await utility.ModalHost.ShowForResult<InputDialogueResponse>(new InputDialogueModalStackItem(title,text,inputName,type,placeholder, defaultvalue, ok, cancel, size, color,location));
        }

        public static async Task<InputDialogueResponse> InputDialogue(this BaseUIUtility utility, InputDialogueModel model)
        {
            return await utility.ModalHost.ShowForResult<InputDialogueResponse>(new InputDialogueModalStackItem(model));
        }

        public static async Task<SelectionSheetResponse> SelectionSheet(this BaseUIUtility utility, string title, List<ListItem> buttons, string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center, SelectionSheetDisplayMode mode = SelectionSheetDisplayMode.List)
        {
            return await utility.ModalHost.ShowForResult<SelectionSheetResponse>(new SelectionSheetModalStackItem(title, buttons, cancel, size, color, location, mode));
        }

        public static async Task<ImagePickerResponse> ImagePicker(this BaseUIUtility utility, string title, List<ImagePickerItem> images, int maxSelections, string confirm = "Done", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await utility.ModalHost.ShowForResult<ImagePickerResponse>(new ImagePickerModalStackItem(title, images, maxSelections, confirm, cancel, size, color, location));
        }

        public static async Task<UserPickerResponse> UserPicker(this BaseUIUtility utility, string title, List<DBUser> users, string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await utility.ModalHost.ShowForResult<UserPickerResponse>(new UserPickerModalStackItem(title, users, cancel, size, color, location));
        }

        public static async Task<ScanDialogueResult> Scan(this BaseUIUtility utility, ScanDialogueModel model)
        {
            return await utility.ModalHost.ShowForResult<ScanDialogueResult>(new ScanDialogueModalStackItem(model));
        }

        public static async Task<RequestSignatureResponse> RequestSignature(this BaseUIUtility utility, RequestSignatureModel model)
        {
            return await utility.ModalHost.ShowForResult<RequestSignatureResponse>(new RequestSignatureModalStackItem(model));
        }

        public static async Task<RequestImageResponse> RequestImage(this BaseUIUtility utility, RequestImageModel model)
        {
            return await utility.ModalHost.ShowForResult<RequestImageResponse>(new RequestImageModalStackItem(model));
        }

        public static async Task UserInfo(this BaseUIUtility utility, DBUser user)
        {
            await utility.ModalHost.ShowForResult<bool>(new UserInfoModalStackItem(user));
        }

        public static async Task<WizardResponse> Wizard(this BaseUIUtility utility, WizardModel wizard)
        {
            return await utility.ModalHost.ShowForResult<WizardResponse>(new WizardModalStackItem(wizard));
        }
        


    }
}
