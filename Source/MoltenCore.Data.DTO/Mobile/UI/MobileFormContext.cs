using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MoltenCore.Data.DTO.Mobile.UI
{
    public class MobileFormContext
    {
        public string Title { get; set; }
        public string Type { get; set; }
        public string Id { get; set; }
        public List<string> Hidden { get; set; } = new List<string>();
        public List<string> ReadOnly { get; set; } = new List<string>();
        public List<FormSection> Sections { get; set; } = new List<FormSection>();

        public bool Success { get; set; }
        public string Message { get; set; }
        public string ParentProperty { get; set; }
        public string ParentId { get; set; }
        public string ParentType { get; set; }

        public List<string> ValidationErrors()
        {
            return Sections.SelectMany(s => s.Fields.Where(w => !Hidden.Contains(w.Name) && !ReadOnly.Contains(w.Name) && !w.Valid)).Select(s => s.ValidationError).ToList();
        }

        public bool IsValid()
        {
            return !ValidationErrors().Any();
        }

        public List<MobileFormField> AllFields()
        {
            return Sections?.SelectMany(s => s.Fields).ToList() ??  new List<MobileFormField>();
        }
    }

    public class FormSection
    {
        public string Title { get; set; }
        public string Icon { get; set; }
        public string BackgroundColor { get; set; }
        public string Textcolor { get; set; }
        public List<MobileFormField> Fields { get; set; } = new List<MobileFormField>();
    }

    public class MobileFormField
    {
        public string Title { get; set; }
        public string Name { get; set; }
        public string Help { get; set; }
        public string Icon { get; set; }
        public bool Valid { get; set; }
        public string ValidationError { get; set; }
        public FormFieldValue Value { get; set; }
        public FieldMetaType Type { get; set; }
        public FieldNumberType? NumberType {get;set;}
        public List<FormFieledAnswerOption> Options { get; set; }
        public bool? NullableNumber { get; set; }
        public bool HasChanged { get; set; }
    }

    public class FormFieldImageWrapper
    {
        public string Thumbnail { get; set; }
        public string Url { get; set; }
        public string Data { get; set; }
        public string Ext { get; set; }
        public string LocalPath { get; set; }

        [JsonIgnore]
        public bool HasImage
        {
            get { return Url != null || Thumbnail != null; }
        }

        [JsonIgnore]
        public bool HasData
        {
            get { return Data != null; }
        }

        [JsonIgnore]
        public bool HasLocalPath
        {
            get { return LocalPath != null; }
        }
    }

    public class FormFieldChangedResponse
    {
        public List<string> Hidden { get; set; } = new List<string>();
        public List<string> ReadOnly { get; set; } = new List<string>();
        public List<MobileFormField> Updates { get; set; } = new List<MobileFormField>();
    }

    public class FormFieldChangedRequest
    {
        public MobileFormField FormField { get; set; } = new MobileFormField();
        public List<MobileFormField> Fields { get; set; } = new List<MobileFormField>();
        public string Id { get; set; }
        public string Type { get; set; }
    }
    public class FormFieledAnswerOption
    {
        public string Icon { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }

        public bool ShowIcon
        {
            get { return Icon != null; }
        }

        public string Code { get; set; }
        public string Color { get; set; }
        public string Avatar { get; set; }
    }

    public enum FieldNumberType
    {
        Double,
        Decimal,
        Long,
        Int,
        Float,
    }
    public enum FieldMetaType
    {
        Tags,
        Dictionary,
        Currency,
        Icon,
        GeoLocation,
        Timespan,
        Percent,
        CreditCard,
        User,
        Color,
        SimpleColor,
        Html,
        Dropdown,
        TextArea,
        Time,
        Date,
        DateTime,
        Password,
        Text,
        Enum,
        Bool,
        Number,
        Email,
        Phone,
        Url,
        Dimensions,
        Length,
        Image,
        Video,
        File,
        Weight,
        GeoLine,
        Entity
    }

    public class FormFieldValue
    {
        public string Value { get; set; }
        public string Type { get; set; }
        public string Unit { get; set; }

        public FormFieldImageWrapper ToImage()
        {
            try
            {
                return JsonConvert.DeserializeObject<FormFieldImageWrapper>(Value);
            }
            catch
            {
                return new FormFieldImageWrapper();
            }
        }

        public void FromImage(FormFieldImageWrapper image)
        {
            try
            {
                Value = JsonConvert.SerializeObject(image);
            }
            catch
            {
                Value = null;
            }
        }
    }
}
