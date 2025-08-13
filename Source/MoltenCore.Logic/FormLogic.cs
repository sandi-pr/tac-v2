using MoltenCore.Constants;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Attributes;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.Dynamic;
using MoltenCore.Data.SQL.Entities.Owned;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using MoltenCore.Utility;
using MoltenCore.Web.UI;
using MoltenCore.Data.SQL.Entities.System;

namespace MoltenCore.Logic
{
    public class FormLogic
    {
        public object Model { get; set; }
        public string Fields { get; set; }
        public ISessionService Session { get; set; }
        public DataValidator Validator { get; set; }
        public FormLogic(object model, ISessionService session, string fields)
        {
            Fields = fields;
            Session = session;
            Model = model;
            Validator = new DataValidator(model, Fields, session);
        }

        public void LoadValuesFromMobileFormFieldCollection(List<MobileFormField> fields)
        {
            var model = Model;
            var session = Session;
            var realType = model.GetType();
            var allowed = realType.GetProperties().Where(w => w.CanWrite).Where(w => !w.GetCustomAttributes().Where(w => w.GetType().Name.Contains("NotMapped")).Any()).Where(w => w.Meta().ShowOnInfo || w.Meta().ShowOnTable || w.Meta().ShowOnEdit || w.Meta().ShowOnCreate).ToList();
            foreach (var field in fields)
            {
                var prop = realType.GetProperty(field.Name);
                if (prop != null && allowed.Contains(prop))
                {
                    var val = GetValueFromMobileFormField(field);
                    prop.SetValue(model, val);
                }
            }
        }

        public object GetValueFromMobileFormField(MobileFormField field)
        {
            var realType = Model.GetType();
            var prop = realType.GetProperty(field.Name);
            var allowed = realType.GetProperties().Where(w => w.CanWrite).Where(w => !w.GetCustomAttributes().Where(w => w.GetType().Name.Contains("NotMapped")).Any()).Where(w => w.Meta().ShowOnInfo || w.Meta().ShowOnTable || w.Meta().ShowOnEdit || w.Meta().ShowOnCreate).ToList();
            if (prop != null && allowed.Contains(prop))
            {
                var propType = prop.PropertyType;
                if(Nullable.GetUnderlyingType(prop.PropertyType) != null)
                {
                    propType = Nullable.GetUnderlyingType(prop.PropertyType);
                }
                if (field.Value.Value == null || field.Value.Value == "")
                {
                    return propType.GetDefault();
                }
                else
                {
                    if (propType == typeof(DBUser))
                    {
                        var user = Session.Data.Users.Single(s => s.Id == field.Value.Value);
                        return user;
                    }
                    else if (typeof(BaseEntity).IsAssignableFrom(propType))
                    {
                        var entity = Session.GetModel(propType.Name, field.Value.Value);
                        return entity;
                    }
                    else if (propType.GetCustomAttributes().Where(w => w.GetType().Name.Contains("Owned")).Any())
                    {
                        var currentPropValue = prop.GetValue(Model);
                        if (currentPropValue == null)
                        {
                            currentPropValue = Activator.CreateInstance(propType);
                        }
                        if (propType == typeof(GeoLocation))
                        {
                            var loc = (currentPropValue as GeoLocation);
                            if (field.Value.Value != null)
                            {
                                try
                                {
                                    var segs = field.Value.Value.Split(',').ToList();
                                    loc.Latitiude = Convert.ToDouble(segs[0]);
                                    loc.Longitude = Convert.ToDouble(segs[1]);
                                }
                                catch { }
                            }
                        }
                        if (propType == typeof(GeoLines))
                        {

                        }
                        if (propType == typeof(UploadedFile))
                        {

                        }
                        if (propType == typeof(UploadedImage))
                        {
                            var local = currentPropValue as UploadedImage;
                            var data = field.Value.ToImage();
                            if (!data.HasImage)
                            {
                                //Thumbs were cleared
                                if (data.HasData)
                                {
                                    //New Image
                                    var tmp = System.IO.Path.GetTempFileName();
                                    System.IO.File.WriteAllBytes(tmp, Convert.FromBase64String(data.Data));
                                    local.WriteFile(tmp, "mobilephoto." + data.LocalPath.Split('.').Last(), Session.WebUploadPath, prop);
                                    System.IO.File.Delete(tmp);
                                }
                                else
                                {
                                    local.ClearFile();
                                }
                            }
                        }
                        if (propType == typeof(UploadedVideo))
                        {

                        }
                        if (propType == typeof(Dimensions))
                        {

                        }
                        if (propType == typeof(Weight))
                        {

                        }
                        if (propType == typeof(Length))
                        {

                        }
                        return currentPropValue;
                    }
                    else if (propType.IsEnum)
                    {
                        return Enum.Parse(propType, field.Value.Value);
                    }
                    else
                    {
                        try
                        {
                            var converted = field.Value.Value.DetectPotentialTypes(new List<Type>() { propType }).FirstOrDefault(f => f.Type == propType).Result;
                            if (converted != null)
                            {
                                return converted;
                            }
                        }
                        catch (Exception e)
                        {
                            throw (new Exception("Error Materializing: " + prop.Name + " - " + e.Message + " - " + e.StackTrace));
                        }
                    }
                }
            }
            return null;
        }

        public void SetValue(FormEditorProperty formProp, object value)
        {
            var prop = formProp.Property;
            var target = Model;

            if (formProp.HasParentProperty)
            {
                target = formProp.ParentProperty.GetValue(Model);
                if (target == null)
                {
                    target = Activator.CreateInstance(formProp.ParentProperty.PropertyType);
                    formProp.ParentProperty.SetValue(Model, target);
                }
            }

            if (Model is DynamicEntity)
            {
                prop = formProp.DynamicProperty.GetProperty();
                target = formProp.DynamicProperty;
            }


            if (prop.PropertyType == typeof(string))
            {
                prop.SetValue(target, value);
            }
            if (prop.PropertyType == typeof(DBUser))
            {
                if (value is string)
                {
                    var user = Session.Data.Users.FirstOrDefault(f => f.Id == (value as string));
                    prop.SetValue(target, user);
                }

                if (value is DBUser)
                {
                    prop.SetValue(target, value);
                    
                }
            }
            if (prop.PropertyType.GetCustomAttribute(typeof(OwnedAttribute)) != null)
            {
                prop.SetValue(target, value);
            }
            if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
            {
                prop.SetValue(target, int.Parse(value.ToString()));
            }
            if (prop.PropertyType == typeof(float) || prop.PropertyType == typeof(float?))
            {
                prop.SetValue(target, float.Parse(value.ToString()));
            }
            if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
            {
                prop.SetValue(target, decimal.Parse(value.ToString()));
            }
            if (prop.PropertyType == typeof(double) || prop.PropertyType == typeof(double?))
            {
                prop.SetValue(target, double.Parse(value.ToString()));
            }
            if (prop.PropertyType == typeof(long) || prop.PropertyType == typeof(long?))
            {
                prop.SetValue(target, long.Parse(value.ToString()));
            }
            if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
            {
                prop.SetValue(target, DateTime.Parse(value.ToString()));
            }
            if (prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?))
            {
                if (value == null)
                {
                    prop.SetValue(target, null);
                }
                else
                {
                    prop.SetValue(target, bool.Parse(value.ToString()));
                }
            }
            if (prop.PropertyType.IsEnum)
            {
                prop.SetValue(target, Enum.Parse(prop.PropertyType, value.ToString()));
            }
            if (Nullable.GetUnderlyingType(prop.PropertyType)?.IsEnum ?? false)
            {
                if (value == null)
                {
                    prop.SetValue(target, null);
                }
                else
                {
                    prop.SetValue(target, Enum.Parse(Nullable.GetUnderlyingType(prop.PropertyType), value.ToString()));
                }
            }
            if (prop.PropertyType == typeof(TimeSpan) || prop.PropertyType == typeof(TimeSpan?))
            {
                prop.SetValue(target, value);
            }
            if (typeof(BaseEntity).IsAssignableFrom(prop.PropertyType) && value is BaseEntity)
            {
                prop.SetValue(target, value);
            }
            if (typeof(BaseEntity).IsAssignableFrom(prop.PropertyType) && value is Guid)
            {
                var g = (Guid)value;
                var m = Session.GetModel(prop.PropertyType.Name, g);
                prop.SetValue(target, m);
            }
            if (typeof(BaseEntity).IsAssignableFrom(prop.PropertyType) && value is string)
            {
                var g = Guid.Parse(value as string);
                var m = Session.GetModel(prop.PropertyType.Name, g);
                prop.SetValue(target, m);
            }


            Model.OnPropertyChanged(prop, Session);
            Validator.Validate();
        }

        public bool Save(Func<bool> postValidation)
        {
            if (Model is BaseEntity) { (Model as BaseEntity).LastUpdated = DateTime.Now; }
            if (Validator.Validate())
            {
                return postValidation();
            }
            return false;
        }

        public static List<Type> EditableTypes => new List<Type>() {
            typeof(string),
            typeof(DateTime),
            typeof(DateTime?),
            typeof(TimeSpan?),
            typeof(TimeSpan),
            typeof(DBUser),
            typeof(int),
            typeof(double),
            typeof(long),
            typeof(float),
            typeof(decimal),
            typeof(bool),
            typeof(int?),
            typeof(double?),
            typeof(float?),
            typeof(decimal?),
            typeof(bool?)
        };

        public void SetValueFromPI(PropertyInfo prop, object value)
        {
            var formProp = Sections.SelectMany(s => s.Properties).SingleOrDefault(s => s.Property == prop);
            SetValue(formProp, value);
        }

        public object GetValueFromPI(PropertyInfo prop)
        {
            var formProp = Sections.SelectMany(s => s.Properties).SingleOrDefault(s => s.Property == prop);
            return GetValue(formProp);
        }

        public object GetValue(FormEditorProperty prop)
        {
            object val = null;

            if (Model is DynamicEntity)
            {
                val = prop.DynamicProperty.GetPropertyValue<object>();
                if (prop.Property.PropertyType == typeof(DateTime?) && val == null) { return null; }
            }
            else
            {
                if (prop.HasParentProperty)
                {
                    var val1 = prop.ParentProperty.GetValue(Model);
                    if (val1 != null)
                    {
                        var val2 = prop.Property.GetValue(val1);
                        val = val2;
                    }
                }
                else
                {
                    val = prop.Property.GetValue(Model);
                    if (prop.Property.PropertyType == typeof(DateTime?) && val == null) { return null; }
                }
            }


            if (val != null)
            {
                return val;
            }
            var propType = (prop.Property?.PropertyType ?? prop.DynamicProperty?.GetProperty().PropertyType);
            return MoltenCore.Constants.ConcurrentBag.GetDefault(propType);
        }

        public class FormEditorSection
        {
            public string Name { get; set; }
            public string Icon { get; set; }
            public List<FormEditorProperty> Properties { get; set; } = new List<FormEditorProperty>();
        }

        public ValidationResponse Validate(FormEditorProperty prop)
        {
            if (Validator.IsDynamicEntityValidator)
            {
                return Validator.DynamicPropertyIsValid(prop.DynamicProperty.Property.Id);
            }
            else
            {
                return Validator.PropertyIsValid(prop.Property);
            }
        }

        List<PropertyInfo> _properties;
        public List<PropertyInfo> Properties
        {
            get
            {
                if (_properties != null) { return _properties; }
                if (Model != null)
                {
                    if (Fields != null)
                    {
                        var ret = new List<PropertyInfo>();
                        foreach (var f in Fields.Split(','))
                        {

                            var prop = Model.GetType().GetProperty(f);
                            if (prop != null)
                            {
                                if (EditableTypes.Contains(prop.PropertyType) || prop.PropertyType.GetCustomAttribute(typeof(OwnedAttribute)) != null || prop.PropertyType.IsEnum || (Nullable.GetUnderlyingType(prop.PropertyType)?.IsEnum ?? false) || prop.IsDropDown() || typeof(BaseEntity).IsAssignableFrom(prop.PropertyType))
                                {
                                    ret.Add(prop);
                                }
                            }
                        }
                        _properties = ret;
                        return ret;
                    }
                    else
                    {
                        var ret = Model.GetType().GetProperties().Where(w => EditableTypes.Contains(w.PropertyType) || w.PropertyType.GetCustomAttribute(typeof(OwnedAttribute)) != null || w.PropertyType.IsEnum || (Nullable.GetUnderlyingType(w.PropertyType)?.IsEnum ?? false) || w.IsDropDown() || typeof(BaseEntity).IsAssignableFrom(w.PropertyType)).ToList();
                        _properties = ret;
                        return ret;
                    }
                }
                return new List<System.Reflection.PropertyInfo>();
            }
        }

        List<FormEditorSection> _sections;
        public List<FormEditorSection> Sections
        {
            get
            {
                if (_sections != null)
                {
                    return _sections;
                }
                if (Model is DynamicEntity)
                {
                    (Model as DynamicEntity).DynamicLogic(Session).InitializeProperties();
                    foreach (var unloaded in (Model as DynamicEntity).Properties.Where(w => w.Property.Parent == null))
                    {
                        Session.Data.Entry(unloaded.Property).Navigation("Parent").Load();
                    }
                    var sections = (Model as DynamicEntity).Properties.GroupBy(g => g.Property.Parent);
                    var ret = new List<FormEditorSection>();
                    var fieldList = Fields.Split(',');
                    foreach (var sec in sections.OrderBy(o => o.Key.DisplayOrder))
                    {
                        var section = new FormEditorSection() { Name = sec.Key.Name, Icon = sec.Key.Icon };
                        ret.Add(section);
                        foreach (var field in sec.OrderBy(o => o.Property.DisplayOrder).Where(w => fieldList.Contains(w.Property.Id.ToString())))
                        {
                            var item = new FormEditorProperty() { Property = field.GetProperty(), DynamicProperty = field };
                            section.Properties.Add(item);
                        }
                    }

                    _sections = ret;
                    return _sections;
                }
                else
                {
                    var props = Properties;
                    if (props != null && props.Any())
                    {
                        var normalProps = props.Where(w => !w.Meta().DisplayAsFormSection).ToList();
                        var childSectionsProps = props.Where(w => w.Meta().DisplayAsFormSection).ToList();

                        var sections = normalProps.Select(g => new { Property = g, Meta = g.Meta() }).OrderBy(o => o.Property.Meta().GroupIndex).GroupBy(g => g.Meta.Group);
                        if (typeof(BaseEntity).IsAssignableFrom(Model.GetType()))
                        {
                            sections = sections.Where(w => w.ToList().Select(s => s.Property).Where(w => w.HasViewPermissions(Session)).Any()).ToList();
                        }
                        _sections = sections.Select(s => new FormEditorSection()
                        {
                            Name = s.Key,
                            Icon = s.FirstOrDefault()?.Meta.GroupIcon ?? "",
                            Properties = s.Select(s => new FormEditorProperty() { Property = s.Property }).OrderBy(o => o.Property.Meta().Index).ToList()
                        }).ToList();

                        if (childSectionsProps.Any())
                        {
                            foreach (var childSectionProp in childSectionsProps)
                            {
                                var childSection = new FormEditorSection() { Name = childSectionProp.Meta().DisplayName, Icon = childSectionProp.PropertyType.Meta().Icon, Properties = new List<FormEditorProperty>() };
                                var form = childSectionProp.PropertyType.Meta().DetailsForm();
                                if (Model is BaseEntity)
                                {
                                    var be = Model as BaseEntity;
                                    if (be.Ref == 0) { form = childSectionProp.PropertyType.Meta().CreateForm(); }
                                }
                                var subProperties = form.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(s => childSectionProp.PropertyType.GetProperty(s)).Where(w => w != null).ToList();
                                if (typeof(BaseEntity).IsAssignableFrom(childSectionProp.PropertyType))
                                {
                                    subProperties = subProperties.Where(w => w.HasViewPermissions(Session)).ToList();
                                }
                                childSection.Properties = subProperties.Select(s => new FormEditorProperty() { Property = s, ParentProperty = childSectionProp }).ToList();
                                _sections.Add(childSection);
                            }
                        }

                        return _sections;
                    }
                }
                return new List<FormEditorSection>();
            }

        }

        public class FormEditorProperty
        {
            public PropertyInfo Property { get; set; }
            public bool HasParentProperty
            {
                get { return ParentProperty != null; }
            }
            public bool IsDynamicProperty
            {
                get { return ParentProperty != null; }
            }
            public PropertyInfo ParentProperty { get; set; }
            public DynamicEntityProperty DynamicProperty { get; set; }
        }

        public void ProcessFormUpdate(FormFieldChangedRequest request)
        {
            var realType = Model.GetType();
            foreach(var field in request.Fields)
            {
                var val = GetValueFromMobileFormField(field);
                SetValueFromPI(realType.GetProperty(field.Name), val);
            }
        }

        public class InternalFormFieldContext
        {
            public PropertyInfo Property { get;  set; }
            public PropMeta Meta { get;  set; }
            public string GroupName { get; internal set; }
            public string GroupIcon { get; internal set; }
            public int GroupIndex { get; internal set; }
        }

        public MobileFormContext GenerateMobileForm(string title, string id, PropertyInfo parentProperty, string requestHost, string parentType, string parentId)
        {
            var instance = Model as BaseEntity;
            var realType = Model.GetType();
            var ret = new MobileFormContext() { Title = title, Type = realType.Name, Id = id };
            foreach (var section in Fields.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(s => realType.GetProperty(s)).Select(s => new InternalFormFieldContext() { Property = s, Meta = s.Meta(), GroupName = s.Meta().Group, GroupIcon = s.Meta().GroupIcon, GroupIndex = s.Meta().GroupIndex }).OrderBy(o => o.GroupIndex).Where(w => w.Property.HasViewPermissions(Session) || w.Property.HasWritePermission(Session)).GroupBy(g => g.GroupName))
            {
                if (section.Any())
                {
                    var formSection = new FormSection() { Title = section.Key, Icon = section.First().GroupIcon };
                    ret.Sections.Add(formSection);
                    foreach (var field in section.OrderBy(o => o.Meta.Index))
                    {
                        var hasViewPermissions = field.Property.HasViewPermissions(Session);
                        if (!hasViewPermissions) { continue; }
                        var hasEditPermissions = field.Property.HasWritePermission(Session);
                        var isEditable = field.Property.IsEditable(Session);
                        var allowEditing = isEditable && hasEditPermissions;
                        var isHidden = field.Property.IsHidden(Session, instance);
                        if (field.Property.HasReadOnlyConditions())
                        {
                            allowEditing = !field.Property.MeetsConditionalReadOnlyConditions(Session, instance);
                        }
                        var logic = instance.GetBaseEntityLogic();
                        if (!isHidden)
                        {
                            isHidden = logic.PropertyIsHiden(Session, instance as BaseEntity, field.Property.Name);
                        }
                        if (allowEditing)
                        {
                            allowEditing = !logic.PropertyIsReadOnly(Session, instance, field.Property.Name);
                        }
                        if (logic.IsReadOnly(Session, instance)) { allowEditing = false; }
                        if (!allowEditing) { ret.ReadOnly.Add(field.Property.Name); }
                        if (isHidden) { ret.Hidden.Add(field.Property.Name); }
                        var fieldModel = GenerateField(instance, field.Property, requestHost);
                        formSection.Fields.Add(fieldModel);
                    }
                }
            }

            if (parentProperty != null)
            {
                ret.ParentProperty = parentProperty.Name;
            }
            ret.ParentId = parentId;
            ret.ParentType = parentType;

            return ret;
        }


        public MobileFormField GenerateField(BaseEntity instance, PropertyInfo prop, string requestHost)
        {
            var field = new InternalFormFieldContext() { 
                 Property = prop, 
                 Meta = prop.Meta()                   
            };
            var fieldModel = new MobileFormField()
            {
                Icon = field.Meta.Icon,
                Name = field.Property.Name,
                Help = field.Meta.Help,
                Title = field.Meta.DisplayName,
                Valid = Validator.PropertyIsValid(prop).Success,
                Value = new FormFieldValue() { Type = field.Property.PropertyType.FullName, Value = field.Property.GetValue(instance)?.ToString() }
            };

            var nullable = Nullable.GetUnderlyingType(field.Property.PropertyType) != null;
            if (field.Property.IsEnum())
            {
                fieldModel.Type = FieldMetaType.Enum;
                var names = Enum.GetValues(field.Property.GetEnumType()).OfType<object>().ToList();
                fieldModel.Options = names.Select(s => new FormFieledAnswerOption()
                {
                    Name = s.ToString().AddSpaces(),
                    Value = s.ToString(),
                    Icon = s.EnumIcon()
                }).ToList();
                if (nullable)
                {
                    fieldModel.Options.Insert(0, new FormFieledAnswerOption() { Name = "Please Select..", Value = null });
                }
            }
            if (field.Property.PropertyType == typeof(DBUser))
            {
                fieldModel.Type = FieldMetaType.User;
                Session.Data.Entry(instance).Navigation(field.Property.Name).Load();
                fieldModel.Value.Value = (field.Property.GetValue(instance) as DBUser)?.Id;
                fieldModel.Options = Session.Data.SafeUsers.ToList().Select(s => new FormFieledAnswerOption()
                {
                    Name = s.DisplayName,
                    Value = s.Id,
                    Code = s.Initials,
                    Color = s.UserColor,
                    Avatar = s.Avatar
                }).ToList();
                fieldModel.Options.Insert(0, new FormFieledAnswerOption() { Name = "Please Select..", Value = null });
            }
            if (typeof(BaseEntity).IsAssignableFrom(field.Property.PropertyType))
            {
                fieldModel.Type = FieldMetaType.Entity;
                Session.Data.Entry(instance).Navigation(field.Property.Name).Load();
                fieldModel.Value.Value = (field.Property.GetValue(instance) as BaseEntity)?.Id.ToString();
                fieldModel.Options = Session.GetModels(field.Property.PropertyType.Name).Take(100).ToList().Select(s => new FormFieledAnswerOption()
                {
                    Name = s.ToString(),
                    Value = s.Id.ToString(),
                    Icon = field.Property.PropertyType.Meta().Icon
                }).ToList();
                fieldModel.Options.Insert(0, new FormFieledAnswerOption() { Name = "Please Select..", Value = null });
            }

            if (field.Property.PropertyType == typeof(bool) || field.Property.PropertyType == typeof(bool?))
            {
                fieldModel.Type = FieldMetaType.Bool;
                var style = field.Property.BoolStyle();
                fieldModel.Options = new List<FormFieledAnswerOption>() {
                                    new FormFieledAnswerOption(){ Name = style.True, Value = true.ToString(), Icon = WebIcon.Regular.CheckCircle.CssClass },
                                    new FormFieledAnswerOption(){ Name = style.False, Value = false.ToString(), Icon = WebIcon.Regular.TimesCircle.CssClass   }
                                };
                if (nullable)
                {
                    fieldModel.Options.Insert(0, new FormFieledAnswerOption() { Name = "Please Select..", Value = null });
                }
            }
            if (field.Property.PropertyType == typeof(string))
            {
                fieldModel.Type = FieldMetaType.Text;
            }
            if (field.Property.IsDictionary())
            {
                fieldModel.Type = FieldMetaType.Dictionary;
                var dicKey = field.Property.DictionaryKey();
                fieldModel.Options = Session.Data.Set < DictionaryItem>().Where(w => w.Dictionary.Key == dicKey).ToList().Select(s => new FormFieledAnswerOption()
                {
                    Name = s.Name,
                    Value = s.Value,
                    Icon = s.Icon
                }).ToList();
            }
            if (field.Property.PropertyType == typeof(int)
                || field.Property.PropertyType == typeof(double)
                || field.Property.PropertyType == typeof(long)
                || field.Property.PropertyType == typeof(float)
                || field.Property.PropertyType == typeof(decimal)
                || field.Property.PropertyType == typeof(int?)
                || field.Property.PropertyType == typeof(double?)
                || field.Property.PropertyType == typeof(long?)
                || field.Property.PropertyType == typeof(float?)
                || field.Property.PropertyType == typeof(decimal?))
            {
                fieldModel.Type = FieldMetaType.Number;
                fieldModel.NullableNumber = false;
                if (field.Property.PropertyType == typeof(int)) { fieldModel.NumberType = FieldNumberType.Int; }
                if (field.Property.PropertyType == typeof(double)) { fieldModel.NumberType = FieldNumberType.Double; }
                if (field.Property.PropertyType == typeof(long)) { fieldModel.NumberType = FieldNumberType.Long; }
                if (field.Property.PropertyType == typeof(float)) { fieldModel.NumberType = FieldNumberType.Float; }
                if (field.Property.PropertyType == typeof(decimal)) { fieldModel.NumberType = FieldNumberType.Decimal; }
                if (field.Property.PropertyType == typeof(int?)) { fieldModel.NumberType = FieldNumberType.Int; fieldModel.NullableNumber = true; }
                if (field.Property.PropertyType == typeof(double?)) { fieldModel.NumberType = FieldNumberType.Double; fieldModel.NullableNumber = true; }
                if (field.Property.PropertyType == typeof(long?)) { fieldModel.NumberType = FieldNumberType.Long; fieldModel.NullableNumber = true; }
                if (field.Property.PropertyType == typeof(float?)) { fieldModel.NumberType = FieldNumberType.Float; fieldModel.NullableNumber = true; }
                if (field.Property.PropertyType == typeof(decimal?)) { fieldModel.NumberType = FieldNumberType.Decimal; fieldModel.NullableNumber = true; }
            }
            if (field.Property.PropertyType == typeof(TimeSpan) || field.Property.PropertyType == typeof(TimeSpan?))
            {
                fieldModel.Type = FieldMetaType.Timespan;
            }
            if (field.Property.PropertyType == typeof(DateTime) || field.Property.PropertyType == typeof(DateTime?))
            {
                fieldModel.Type = FieldMetaType.DateTime;
                if (field.Property.IsDate())
                {
                    fieldModel.Type = FieldMetaType.Date;
                }
                if (field.Property.IsTime())
                {
                    fieldModel.Type = FieldMetaType.Time;
                }
            }
            if (field.Property.PropertyType == typeof(string) && field.Property.IsTextArea())
            {
                fieldModel.Type = FieldMetaType.TextArea;
            }
            if (field.Property.IsCurrency())
            {
                fieldModel.Type = FieldMetaType.Currency;
            }
            if (field.Property.IsHtml())
            {
                fieldModel.Type = FieldMetaType.Html;
            }
            if (field.Property.IsEmail())
            {
                fieldModel.Type = FieldMetaType.Email;
            }
            if (field.Property.IsPhoneNumber())
            {
                fieldModel.Type = FieldMetaType.Phone;
            }
            if (field.Property.IsWebAddress())
            {
                fieldModel.Type = FieldMetaType.Url;
            }
            if (field.Property.PropertyType == typeof(MoltenCore.Data.SQL.Entities.Owned.GeoLocation))
            {
                fieldModel.Type = FieldMetaType.GeoLocation;
            }
            if (field.Property.IsPercent())
            {
                fieldModel.Type = FieldMetaType.Percent;
            }
            if (field.Property.IsColor())
            {
                fieldModel.Type = FieldMetaType.Color;
            }
            if (field.Property.PropertyType.GetCustomAttributes().Where(w => w.GetType().Name.Contains("Owned")).Any())
            {
                var currentPropValue = field.Property.GetValue(instance);
                if (currentPropValue == null)
                {
                    field.Property.SetValue(instance, Activator.CreateInstance(field.Property.PropertyType));
                    currentPropValue = field.Property.GetValue(instance);
                }
                if (field.Property.PropertyType == typeof(GeoLocation))
                {
                    fieldModel.Type = FieldMetaType.GeoLocation;
                    var lat = (currentPropValue as GeoLocation).Latitiude;
                    var lon = (currentPropValue as GeoLocation).Longitude;
                    fieldModel.Value.Value = lat + "," + lon;
                }
                if (field.Property.PropertyType == typeof(GeoLines))
                {
                    fieldModel.Type = FieldMetaType.GeoLine;
                }
                if (field.Property.PropertyType == typeof(UploadedFile))
                {
                    fieldModel.Type = FieldMetaType.File;
                }
                if (field.Property.PropertyType == typeof(UploadedImage))
                {
                    fieldModel.Type = FieldMetaType.Image;
                    if ((currentPropValue as UploadedImage).HasFile)
                    {
                        fieldModel.Value.FromImage(new FormFieldImageWrapper()
                        {
                            Thumbnail = "https://" + requestHost + (currentPropValue as UploadedImage).ThumbnailFilePath,
                            Url = "https://" + requestHost + (currentPropValue as UploadedImage).FilePath
                        });
                    }
                }
                if (field.Property.PropertyType == typeof(UploadedVideo))
                {
                    fieldModel.Type = FieldMetaType.Video;
                }
                if (field.Property.PropertyType == typeof(Dimensions))
                {
                    fieldModel.Type = FieldMetaType.Dimensions;
                    var dim = (field.Property.GetValue(instance) as MoltenCore.Data.SQL.Entities.Owned.Dimensions) ?? new Dimensions();
                    fieldModel.Value.Value = dim.Width + "," + dim.Height + "," + dim.Depth;
                    fieldModel.Value.Unit = dim.Unit.ToString();
                }
                if (field.Property.PropertyType == typeof(Weight))
                {
                    fieldModel.Type = FieldMetaType.Weight;
                    var length = (field.Property.GetValue(instance) as MoltenCore.Data.SQL.Entities.Owned.Weight) ?? new Weight();
                    fieldModel.Value.Value = length.Value.ToString();
                    fieldModel.Value.Unit = length.Unit.ToString();
                }
                if (field.Property.PropertyType == typeof(Length))
                {
                    fieldModel.Type = FieldMetaType.Length;
                    var length = (field.Property.GetValue(instance) as MoltenCore.Data.SQL.Entities.Owned.Length) ?? new Length();
                    fieldModel.Value.Value = length.Measurement.ToString();
                    fieldModel.Value.Unit = length.Unit.ToString();
                }
            }
            return fieldModel;
        }
    }
}
