using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Authentication;
using MoltenCore.Data.DTO.Mobile;
using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Data.DTO.Mobile.UI.Shell;
using MoltenCore.Mobile.Data;
using MoltenCore.Mobile.Session;
using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Mobile.Network.Services
{
    public class CoreClient : ServiceClientBase
    {
        public CoreClient(string baseurl = null) : base(baseurl)
        {

        }

        public async Task<ShellNavigationContext> ShellContext()
        {
            var result = await base.Get<ShellNavigationContext>("/api/core/ShellContext");
            if (result.Success)
            {
                ShellCache.Current.Shell = result.Data;
                ShellCache.Current.Save();
                return result.Data;
            }
            else
            {
                var error = result.ApiErrors();
            }
            return ShellCache.Current.Shell;
        }

        internal async Task<FormFieldChangedResponse>FormFieldChanged(string type, string id, MobileFormField field, List<MobileFormField> fields)
        {
            var result = await base.Post<FormFieldChangedResponse>("/api/core/formfieldchanged", new FormFieldChangedRequest()
            {
                FormField = field,
                Fields = fields,
                Id = id,
                Type = type
            }, null);
            if (result.Success)
            {
               return result.Data;
            }
            else
            {
                var error = result.ApiErrors();
            }
            return null;
        }

        public async Task<ListingViewModelContext> ListingContext(string type)
        {
            var args = new Dictionary<string, object>();
            args.Add("type", type);

            var result = await base.Get<ListingViewModelContext>("/api/core/listingcontext", args);
            if (result.Success)
            {
                return result.Data;
            }
            else
            {
                var error = result.ApiErrors();
            }
            return null;
        }


        public async Task<InfoPanelContext> InfoContext(string type, string id)
        {
            var args = new Dictionary<string, object>();
            args.Add("type", type);
            args.Add("id", id);

            var result = await base.Get<InfoPanelContext>("/api/core/info", args);
            if (result.Success)
            {
                return result.Data;
            }
            else
            {
                var error = result.ApiErrors();
            }
            return null;
        }

        public async Task<DetailsContext> DetailsContext(string type, string id)
        {
            var args = new Dictionary<string, object>();
            args.Add("type", type);
            args.Add("id", id);

            var result = await base.Get<DetailsContext>("/api/core/details", args);
            if (result.Success)
            {
                return result.Data;
            }
            else
            {
                var error = result.ApiErrors();
            }
            return null;
        }

        public async Task<List<EntityImage>> Images(string type, string id)
        {
            var args = new Dictionary<string, object>();
            args.Add("type", type);
            args.Add("id", id);

            var result = await base.Get<List<EntityImage>>("/api/core/photos", args);
            if (result.Success)
            {
                return result.Data;
            }
            else
            {
                var error = result.ApiErrors();
            }
            return null;
        }

        public async Task<EntityScanResults> Scanned(string type, string data)
        {
            var args = new Dictionary<string, object>();
            args.Add("data", data);
            args.Add("type", type);

            var result = await base.Get<EntityScanResults>("/api/core/scanned", args);
            if (result.Success)
            {
                return result.Data;
            }
            else
            {
                var error = result.ApiErrors();
            }
            return null;
        }

        /*
public async Task<List<EntityFile>> Files(string type, string id)
{
   var args = new Dictionary<string, object>();
   args.Add("type", type);
   args.Add("id", id);

   var result = await base.Get<List<EntityFile>>("/api/core/files", args);
   if (result.Success)
   {
       return result.Data;
   }
   else
   {
       var error = result.ApiErrors();
   }
   return null;
}*/
        /*
        public async Task<List<EntityComment>> Comments(string type, string id)
        {
            var args = new Dictionary<string, object>();
            args.Add("type", type);
            args.Add("id", id);

            var result = await base.Get<List<EntityComment>>("/api/core/comments", args);
            if (result.Success)
            {
                return result.Data;
            }
            else
            {
                var error = result.ApiErrors();
            }
            return null;
        }*/

        public async Task<List<ListingItem>> ListingPage(string type, int pagesize = 100, int page = 0, string search = null, string sort = null, bool desc = false, List<FilterItem> filters = null)
        {
            var req = new ListingViewPageRequest()
            {
                Type = type,
                PageSize = pagesize,
                Page = page,
                Search = search,
                Sort = sort,
                Descending = desc,
                Filters = filters ?? new List<FilterItem>()
            };

            var result = await base.Post<List<ListingItem>>("/api/core/listingpage",req, null);
            if (result.Success)
            {
                return result.Data;
            }
            else
            {
                var error = result.ApiErrors();
            }
            return null;
        }

        public async Task<List<ListingItem>> ChildListingPage(string parentId, string parentType, string type, int pagesize = 100, int page = 0, string search = null, string sort = null, bool desc = false, List<FilterItem> filters = null)
        {
            var req = new ListingViewPageRequest()
            {
                ParentId = parentId,
                ParentType = parentType,
                Type = type,
                PageSize = pagesize,
                Page = page,
                Search = search,
                Sort = sort,
                Descending = desc,
                Filters = filters ?? new List<FilterItem>()
            };

            var result = await base.Post<List<ListingItem>>("/api/core/childlistingpage", req, null);
            if (result.Success)
            {
                return result.Data;
            }
            else
            {
                var error = result.ApiErrors();
            }
            return null;
        }

        public async Task<MobileFormContext> Form(string type, string id = null, string parentType = null, string parentId = null)
        {
            var args = new Dictionary<string, object>();
            args.Add("type", type);
            args.Add("parentType", parentType);
            args.Add("parentId", parentId);
            if (id != null) { args.Add("id", id); }

            var result = await base.Get<MobileFormContext>("/api/core/form", args);
            if (result.Success)
            {

                return result.Data;
            }
            return null;
        }

        public async Task<MobileFormContext> Saveform(MobileFormContext form)
        {
            var args = new Dictionary<string, object>();

            var result = await base.Post<MobileFormContext>("/api/core/saveform", form, args);
            if (result.Success)
            {
                return result.Data;
            }
            return null;
        }

        public async Task<List<EntityAction>> GetActions(string id, string type)
        {
            var args = new Dictionary<string, object>();
            args.Add("id", id);
            args.Add("type", type);
            var result = await base.Get<List<EntityAction>>("/api/core/actions", args);
            if (result.Success)
            {
                return result.Data;
            }
            return null;
        }

        public async Task<object> Dashboard(string type)
        {
            var args = new Dictionary<string, object>();
            args.Add("type", type);

            var result = await base.Get<object>("/api/core/dashboard", args);
            if (result.Success)
            {

                return new LoginResult() { Success = true };
            }
            else
            {
                var error = result.ApiErrors();
            }
            return new LoginResult() { Error = result.Error };
        }

        public async Task<MobileTheme> UpdateTheme()
        {
            var result = await base.Get<MobileTheme>("/api/core/Theme");
            if (result.Success && result.Data != null)
            {
                MobileSession.Current.UpdateTheme(result.Data);
            }
            return MobileSession.Current.Theme;
        }
    }
}
