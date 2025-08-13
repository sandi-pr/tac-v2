using Microsoft.EntityFrameworkCore;
using MoltenCore.Constants;
using MoltenCore.Attributes;
using MoltenCore.Data;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Utility;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static MoltenCore.Data.DTO.SearchResult;
using MoltenCore.Data.SQL.Entities.Dynamic;
using MoltenCore.Data.DTO.Mobile.UI;
using System.Text.RegularExpressions;
using MoltenCore.Data.SQL.Entities.Owned;

namespace MoltenCore.Logic
{
    public class DynamicEntityLogic
    {
        DynamicEntity Entity;
        ISessionService Session;
        BaseDB Data
        {
            get
            {
                return Session?.Data;
            }
        }
        DBUser CurrentUser
        {
            get
            {
                return Session?.CurrentUser;
            }
        }

        public DynamicEntityLogic(DynamicEntity entity, ISessionService session)
        {
            Entity = entity;
            Session = session;
        }



        public string Url
        {
            get
            {
                return "/core/d_" + Entity.Type.Name + "/details/" + Entity.Id;
            }
        }

        public string QRCodeUrl()
        {
            return QRCodes.GenerateQRCodeUrl(Settings.Current().Platform.RootUrl + Url);
        }

        public string SearchResultTitle
        {
            get
            {
                return Entity.ToString();
            }
        }

        public static string TableForm(DynamicDefinition type, ISessionService session)
        {
            var fake = new DynamicEntity() { Type = type };
            var logic = fake.DynamicLogic(session);
            return logic.TableFormFields;
        }

        public DynamicDefinition Type
        {
            get { return Entity.Type; }
        }

        public string CreateFormFields
        {
            get
            {
                try
                {
                    var props = Session.Data.Set<DynamicPropertyDefinition>().Where(w => w.Parent.Definition.Id == Entity.Type.Id && w.ShowOnCreate).OrderBy(o => o.DisplayOrder).ToList().Select(s => s.Id.ToString());
                    return String.Join(",", props);
                }
                catch(Exception e)
                {
                    return null;
                }
            }
        }

        public string InfoFormFields
        {
            get
            {
                try
                {
                    var props = Session.Data.Set<DynamicPropertyDefinition>().Where(w => w.Parent.Definition.Id == Entity.Type.Id && w.ShowOnInfo).OrderBy(o => o.DisplayOrder).ToList().Select(s => s.Id.ToString());
                    return String.Join(",", props);
                }
                catch (Exception e)
                {
                    return null;
                }
            }
        }

        public string EditFormFields
        {
            get
            {
                try
                {
                    var db = Session.NewContext();
                    var props = db.Set<DynamicPropertyDefinition>().Where(w => w.Parent.Definition.Id == Entity.Type.Id && w.ShowOnEdit).OrderBy(o => o.DisplayOrder).ToList().Select(s => s.Id.ToString());
                    return String.Join(",", props);
                }
                catch (Exception e)
                {
                    return null;
                }
            }
        }

        public string TableFormFields
        {
            get
            {
                try
                {
                    var db = Session.NewContext();
                    var props = db.Set<DynamicPropertyDefinition>().Where(w => w.Parent.Definition.Id == Entity.Type.Id && w.ShowOnTable).ToList().Select(s => s.Id.ToString());
                    return String.Join(",", props);
                }
                catch (Exception e)
                {
                    return null;
                }
            }
        }

        public class DynamicPropertyValidationResult
        {
            public bool Valid { get; set; }
            public string Error { get; set; }
        }

        public DynamicPropertyValidationResult Validate(string propertyId)
        {
            var prop = Entity.Properties.Single(s => s.Property.Id.ToString() == propertyId);
            var val = prop.GetPropertyValue<object>();
            switch (prop.Property.Type)
            {
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Text:
                    return ValidateText(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.MultlineText:
                    return ValidateMultlineText(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Number:
                    return ValidateNumber(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Boolean:
                    return ValidateBoolean(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Decimal:
                    return ValidateDecimal(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.LongNumber:
                    return ValidateLongNumber(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.DateTime:
                    return ValidateDateTime(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.TimeSpan:
                    return ValidateTimeSpan(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.EmailAddress:
                    return ValidateEmailAddress(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Tags:
                    return ValidateTags(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.MapLocation:
                    return ValidateMapLocation(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Date:
                    return ValidateDate(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Time:
                    return ValidateTime(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Currency:
                    return ValidateCurrency(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Percentage:
                    return ValidatePercentage(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.PhoneNumber:
                    return ValidatePhoneNumber(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.WebsiteAddress:
                    return ValidateWebsiteAddress(prop, val);
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Dictionary:
                    return ValidateDictionary(prop, val);
            }
            return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is unable to validate due to no configured validators." };
        }

        private DynamicPropertyValidationResult ValidateDictionary(DynamicEntityProperty prop, object val)
        {
            if(prop.Property.IsRequired)
            {
                if(val == null || val.ToString() == "")
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }
            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidateWebsiteAddress(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null || val.ToString() == "")
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }
            if (!String.IsNullOrEmpty(val?.ToString() ?? ""))
            {
                try
                {
                    var regex = new Regex(@"^(ht|f)tp(s?)\:\/\/[0-9a-zA-Z]([-.\w]*[0-9a-zA-Z])*(:(0-9)*)*(\/?)([a-zA-Z0-9\-\.\?\,\'\/\\\+&%\$#_]*)?$");
                    var valid = regex.Match(val?.ToString() ?? "");
                    if (!valid.Success) { return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is not a valid web address." }; }
                }
                catch
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " regular expression is faulty." };
                }
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidatePhoneNumber(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null || val.ToString() == "")
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }
            if (!String.IsNullOrEmpty(val?.ToString() ?? ""))
            {
                try
                {
                    var regex = new Regex(@"^(?:0|\+?44)(?:\d\s?){9,10}$");
                    var valid = regex.Match(val?.ToString() ?? "");
                    if (!valid.Success) { return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is not a valid uk phone number." }; }
                }
                catch
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " regular expression is faulty." };
                }
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidatePercentage(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null)
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidateCurrency(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null)
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidateTime(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null)
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidateDate(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null)
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidateMapLocation(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null)
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
                if (val as GeoLocation !=  null)
                {
                    var loc = (val as GeoLocation);
                    if(loc.Latitiude == 0 && loc.Longitude == 0)
                    {
                        return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                    }
                }
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidateTags(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null || val.ToString() == "")
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidateEmailAddress(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null || val.ToString() == "")
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }
            if (!String.IsNullOrEmpty(val?.ToString() ?? ""))
            {
                try
                {
                    var regex = new Regex(@"\b[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}\b");
                    var valid = regex.Match(val?.ToString() ?? "");
                    if (!valid.Success) { return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is not a valid email address." }; }
                }
                catch
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " regular expression is faulty." };
                }
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidateTimeSpan(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null)
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidateDateTime(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null)
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidateLongNumber(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null)
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidateDecimal(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null)
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidateBoolean(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null)
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidateNumber(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null)
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidateMultlineText(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null || val.ToString() == "")
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }
            if (!String.IsNullOrEmpty(prop.Property.RegularExpression))
            {
                try
                {
                    var regex = new Regex(prop.Property.RegularExpression);
                    var valid = regex.Match(val?.ToString() ?? "");
                    if (!valid.Success) { return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is not valid." }; }
                }
                catch
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " regular expression is faulty." };
                }
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        private DynamicPropertyValidationResult ValidateText(DynamicEntityProperty prop, object val)
        {
            if (prop.Property.IsRequired)
            {
                if (val == null || val.ToString() == "")
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is a required field." };
                }
            }
            if(!String.IsNullOrEmpty(prop.Property.RegularExpression))
            {
                try
                {
                    var regex = new Regex(prop.Property.RegularExpression);
                    var valid = regex.Match(val?.ToString() ?? "");
                    if (!valid.Success) { return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " is not valid." }; }
                }
                catch
                {
                    return new DynamicPropertyValidationResult() { Valid = false, Error = prop.Property.DisplayName + " regular expression is faulty." };
                }                
            }

            return new DynamicPropertyValidationResult() { Valid = true };
        }

        public async Task<bool> Delete()
        {
            Data.Remove(Entity);
            await Session.SaveChangesAsync();
            return true;
        }

        public void BeforeCreate()
        {
            InvokeMethod(nameof(BeforeCreate), new object[] { Session });
        }

        public void OnAfterChildCreated(BaseEntity entity)
        {
            InvokeMethod(nameof(OnAfterChildCreated), new object[] { Session, entity });
            OnAfterChildUpdatedOrCreated(entity);
        }

        public void OnAfterChildUpdated(BaseEntity entity)
        {
            InvokeMethod(nameof(OnAfterChildUpdated), new object[] { Session, entity });
            OnAfterChildUpdatedOrCreated(entity);
        }

        public void OnAfterChildUpdatedOrCreated(BaseEntity entity)
        {
            InvokeMethod(nameof(OnAfterChildUpdatedOrCreated), new object[] { Session, entity });
        }

        public void AfterCreate()
        {
            OnUpdateOrCreate();
            InvokeMethod(nameof(AfterCreate), new object[] { Session });
            /*
            if (Entity is UserGroup)
            {
                var finished = false;
                Task.Run(async delegate {
                    if (!(await Session.RoleExists((Entity as UserGroup).RoleKey)))
                    {
                        var ret = await Session.RoleManager.CreateAsync(new Microsoft.AspNetCore.Identity.IdentityRole((Entity as UserGroup).RoleKey));
                    }
                    finished = true;
                });
                while (!finished)
                {
                    System.Threading.Thread.Sleep(1);
                }
            }*/
            CoreLogic.Events.Entity.Handlers.TriggerEntityCreated(new CoreLogic.Events.Entity.Handlers.EntityCreatedEvent(Entity));
        }

        public void OnSave()
        {
            OnUpdateOrCreate();
            var type = Entity.GetType();
            var meta = type.Meta();
            //Notify(meta.Name + " <b>" + Entity.ToString() + "</b>" + " has been updated by <b>" + (CurrentUser?.DisplayName ?? "System") + "</b>.", "fad fa-edit");
            InvokeMethod(nameof(OnSave), new object[] { Session });
            CoreLogic.Events.Entity.Handlers.TriggerEntityUpdated(new CoreLogic.Events.Entity.Handlers.EntityUpdatedEvent(Entity));
        }

        public void OnUpdateOrCreate()
        {
            var type = Entity.GetType();
            var meta = type.Meta();
            InvokeMethod(nameof(OnUpdateOrCreate), new object[] { Session });
        }
        /*
        public void Notify(string message, string icon = "fad fa-bell", string url = null)
        {
            Entity.Logic(Session).Notify(message, icon, url);
        }*/

        public void OnDelete()
        {
            CoreLogic.Events.Entity.Handlers.TriggerEntityDeleted(new CoreLogic.Events.Entity.Handlers.EntityDeletedEvent(Entity));
            var type = Entity.GetType();
            var meta = type.Meta();
            //Notify(meta.Name + " <b>" + Entity.ToString() + "</b>" + " has been deleted by <b>" + (CurrentUser?.DisplayName ?? "System") + "</b>.", "fad fa-trash");
            // ClearSubscribers();
            InvokeMethod(nameof(OnDelete), new object[] { Data, CurrentUser });

            var files = type.GetProperties().Where(w => w.IsFileUpload() || w.IsImageUpload()).ToList();
            foreach (var item in files)
            {
                var path = item.GetValue(Entity) as string;
                if (path != null)
                {
                    var filePath = Session.ConvertToFilePath(path);
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }
                }
            }
            /*
            if(Entity is UserGroup)
            {
                var finished = false;
                Task.Run(async delegate{
                    if (await Session.RoleExists((Entity as UserGroup).RoleKey))
                    {
                        var role = await Session.RoleManager.FindByNameAsync((Entity as UserGroup).RoleKey);
                        var ret = await Session.RoleManager.DeleteAsync(role);
                    }
                    finished = true;
                });
                while(!finished)
                {
                    System.Threading.Thread.Sleep(1);
                }                
            }*/
        }

        private object InvokeMethod(string name, object[] args = null)
        {
            var method = Entity.GetType().GetMethod(name);
            if (method != null)
            {
                return method.Invoke(Entity, args);
            }
            return null;
        }

        private object ReturnProperty(string name)
        {
            var prop = Entity.GetType().GetProperty(name);
            if (prop != null)
            {
                return prop.GetValue(Entity);
            }
            return null;
        }

        public void InitializeProperties()
        {
            if (Entity.HasInitialized) { return; }
            if (Entity.Properties == null) { Entity.Properties = new List<DynamicEntityProperty>(); }
            foreach(var def in Session.Data.Set<DynamicPropertyDefinition>().Where(w => w.Parent.Definition.Id == Entity.Type.Id))
            {
                var found = Entity.Properties.SingleOrDefault(s => s.Property == def);
                if(found == null)
                {
                    found = new DynamicEntityProperty() { Property = def, Entity = Entity };
                    Entity.Properties.Add(found);
                }
            }
            Entity.HasInitialized = true;
        }
    }
}
