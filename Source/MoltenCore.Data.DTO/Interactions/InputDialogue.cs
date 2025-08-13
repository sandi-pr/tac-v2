using MoltenCore.Constants;
using MoltenCore.Constants.Enums;
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class InputDialogueModel: InteractionBase
    {
        public InputDialogueModel() { }
        public InputDialogueModel(string title, string text, string inputtitle, InputDialogueInputType inputType, string placeholder, string defaultValue = null, string ok = "Ok", string cancel = "Cancel")
        {
            Title = title;
            Text = text;
            Ok = ok;
            Cancel = cancel;
            Inputs.Add(new Input() { Name = inputtitle, DisplayName = inputtitle, Type = inputType, Placeholder = placeholder, StringValue = defaultValue });
            try { Inputs[0].SetValue(int.Parse(defaultValue)); } catch { }
        }

        public InputDialogueModel(string title, string text, string ok = "Ok", string cancel = "Cancel")
        {
            Title = title;
            Text = text;
            Ok = ok;
            Cancel = cancel;
            Size = SizeType.Large;
        }

        public string Title { get; set; } = "";
        public string Text { get; set; } = "";
        public string Ok { get; set; } = "";
        public string Cancel { get; set; } = "";

        public List<Input> Inputs = new List<Input>();

        public class Input
        {
            public Input() { }
            public Input(string name, InputDialogueInputType type = InputDialogueInputType.Text, List<ListItem> options = null)
            {
                Name = name;
                Type = type;
                DisplayName = name;
                if (options != null)
                {
                    PickerOptions = options;
                }

                switch (type)
                {
                    case InputDialogueInputType.Text:
                        Icon = WebIcon.Duotone.Pen.CssClass;
                        break;
                    case InputDialogueInputType.DateTime:
                        Icon = WebIcon.Duotone.Calendar.CssClass;
                        break;
                    case InputDialogueInputType.Time:
                        Icon = WebIcon.Duotone.CLock.CssClass;
                        break;
                    case InputDialogueInputType.Date:
                        Icon = WebIcon.Duotone.Calendar.CssClass;
                        break;
                    case InputDialogueInputType.Password:
                        Icon = WebIcon.Duotone.key.CssClass;
                        break;
                    case InputDialogueInputType.Email:
                        Icon = WebIcon.Duotone.At.CssClass;
                        break;
                    case InputDialogueInputType.Int:
                        Icon = WebIcon.Duotone.Calculator.CssClass;
                        break;
                    case InputDialogueInputType.Decimal:
                        Icon = WebIcon.Duotone.AlternateCalculator.CssClass;
                        break;
                    case InputDialogueInputType.Currency:
                        Icon = WebIcon.Duotone.MoneyBill.CssClass;
                        break;
                    case InputDialogueInputType.MultilineText:
                        Icon = WebIcon.Duotone.StickyNote.CssClass;
                        break;
                    case InputDialogueInputType.Entity:
                        Icon = WebIcon.Duotone.Circle.CssClass;
                        break;
                    case InputDialogueInputType.Picker:
                        Icon = WebIcon.Duotone.List.CssClass;
                        break;
                    case InputDialogueInputType.MultiSelect:
                        Icon = WebIcon.Duotone.List.CssClass;
                        break;
                    case InputDialogueInputType.Icon:
                        Icon = WebIcon.Duotone.Circle.CssClass;
                        break;
                }
            }

            public Input(string name, Type typeClass)
            {
                Name = name;
                DisplayName = name;
                if (typeClass == typeof(string))
                {
                    Type = InputDialogueInputType.Text;
                }
            }

            public string Name { get; set; }
            public string Group { get; set; }
            public string DisplayName { get; set; }
            public string Icon { get; set; }
            public string Help { get; set; }
            public string HelpUrl { get; set; }

            public string StringValue { get; set; }

            [DataType(DataType.MultilineText)]
            public string MultilineTextValue { get; set; }

            public string PickerValue { get; set; }
            public string MultiSelectValue { get; set; }
            public int ColumnSpan { get; set; } = 12;

            public List<ListItem> PickerOptions { get; set; } = new List<ListItem>();

            public DateTime DateTimeValue { get; set; }
            [DataType(DataType.Date)]
            public DateTime DateValue { get; set; }
            [DataType(DataType.Time)]
            public DateTime TimeValue { get; set; }

            [DataType(DataType.Password)]
            public string PasswordValue { get; set; }

            [DataType(DataType.EmailAddress)]
            public string EmailValue { get; set; }

            public int IntValue { get; set; }
            public decimal DecimalValue { get; set; }
            [DataType(DataType.Currency)]
            public decimal CurrencyValue { get; set; }
            public string Placeholder { get; set; }

            public object GetValue()
            {
                switch (Type)
                {
                    case InputDialogueInputType.Text:
                        return StringValue;
                    case InputDialogueInputType.DateTime:
                        return DateTimeValue;
                    case InputDialogueInputType.Time:
                        return TimeValue;
                    case InputDialogueInputType.Date:
                        return DateValue;
                    case InputDialogueInputType.Password:
                        return PasswordValue;
                    case InputDialogueInputType.Email:
                        return EmailValue;
                    case InputDialogueInputType.Int:
                        return IntValue;
                    case InputDialogueInputType.Decimal:
                        return DecimalValue;
                    case InputDialogueInputType.Currency:
                        return CurrencyValue;
                    case InputDialogueInputType.MultilineText:
                        return MultilineTextValue;
                    case InputDialogueInputType.Picker:
                        return PickerValue;
                    case InputDialogueInputType.MultiSelect:
                        return MultiSelectValue;
                    case InputDialogueInputType.Icon:
                        return StringValue;
                }
                return null;
            }

            public PropertyInfo GetProperty()
            {
                return this.GetType().GetProperty(GetPropertyName());
            }

            public string GetPropertyName()
            {
                switch (Type)
                {
                    case InputDialogueInputType.Text:
                        return nameof(StringValue);
                    case InputDialogueInputType.DateTime:
                        return nameof(DateTimeValue);
                    case InputDialogueInputType.Time:
                        return nameof(TimeValue);
                    case InputDialogueInputType.Date:
                        return nameof(DateValue);
                    case InputDialogueInputType.Password:
                        return nameof(PasswordValue);
                    case InputDialogueInputType.Email:
                        return nameof(EmailValue);
                    case InputDialogueInputType.Int:
                        return nameof(IntValue);
                    case InputDialogueInputType.Decimal:
                        return nameof(DecimalValue);
                    case InputDialogueInputType.Currency:
                        return nameof(CurrencyValue);
                    case InputDialogueInputType.MultilineText:
                        return nameof(MultilineTextValue);
                    case InputDialogueInputType.Picker:
                        return nameof(PickerValue);
                    case InputDialogueInputType.MultiSelect:
                        return nameof(MultiSelectValue);
                    case InputDialogueInputType.Icon:
                        return nameof(StringValue);
                }
                return nameof(MultiSelectValue);
            }
            public void CastAndSetValue(string value)
            {
                switch (Type)
                {
                    case InputDialogueInputType.Text:
                        StringValue = (string)value;
                        return;
                    case InputDialogueInputType.DateTime:
                        DateTime dt = DateTime.Now;
                        if(DateTime.TryParse(value, out dt))
                        {
                            DateTimeValue = dt;
                        }
                        return;
                    case InputDialogueInputType.Time:
                        DateTime dt2 = DateTime.Now;
                        if (DateTime.TryParse(value, out dt2))
                        {
                            TimeValue = dt2;
                        }
                        return;
                    case InputDialogueInputType.Date:
                        DateTime dt3 = DateTime.Now;
                        if (DateTime.TryParse(value, out dt3))
                        {
                            DateValue = dt3;
                        }
                        return;
                    case InputDialogueInputType.Password:
                        PasswordValue = (string)value;
                        return;
                    case InputDialogueInputType.Email:
                        EmailValue = (string)value;
                        return;
                    case InputDialogueInputType.Int:
                        int i = 0;
                        if (int.TryParse(value, out i))
                        {
                            IntValue = i;
                        }
                        return;
                    case InputDialogueInputType.Decimal:
                        decimal d = 0;
                        if (decimal.TryParse(value, out d))
                        {
                            DecimalValue = d;
                        }
                        return;
                    case InputDialogueInputType.Currency:
                        decimal c = 0;
                        if (decimal.TryParse(value, out c))
                        {
                            CurrencyValue = c;
                        }
                        return;
                    case InputDialogueInputType.MultilineText:
                        MultilineTextValue = (string)value;
                        return;
                    case InputDialogueInputType.Icon:
                        StringValue = (string)value;
                        return;
                    case InputDialogueInputType.Picker:
                        PickerValue = (string)value;
                        return;
                    case InputDialogueInputType.MultiSelect:
                        MultiSelectValue = (string)value;
                        return;
                }
            }
            public void SetValue(object value)
            {
                switch (Type)
                {
                    case InputDialogueInputType.Text:
                        StringValue = (string)value;
                        return;
                    case InputDialogueInputType.DateTime:
                        DateTimeValue = (DateTime)value;
                        return;
                    case InputDialogueInputType.Time:
                        TimeValue = (DateTime)value;
                        return;
                    case InputDialogueInputType.Date:
                        DateValue = (DateTime)value;
                        return;
                    case InputDialogueInputType.Password:
                        PasswordValue = (string)value;
                        return;
                    case InputDialogueInputType.Email:
                        EmailValue = (string)value;
                        return;
                    case InputDialogueInputType.Int:
                        IntValue = (int)value;
                        return;
                    case InputDialogueInputType.Decimal:
                        DecimalValue = (decimal)value;
                        return;
                    case InputDialogueInputType.Currency:
                        CurrencyValue = (decimal)value;
                        return;
                    case InputDialogueInputType.Icon:
                        StringValue = (string)value;
                        return;
                    case InputDialogueInputType.MultilineText:
                        MultilineTextValue = (string)value;
                        return;
                    case InputDialogueInputType.Picker:
                        PickerValue = (string)value;
                        return;
                    case InputDialogueInputType.MultiSelect:
                        MultiSelectValue = (string)value;
                        return;
                }
            }
            public InputDialogueInputType Type { get; set; }
        }

    }
    public enum InputDialogueInputType
    {
        Text,
        DateTime,
        Time,
        Date,
        Password,
        Email,
        Int,
        Decimal,
        Currency,
        MultilineText,
        Entity,
        Picker,
        MultiSelect,
        Icon
    }

    public class InputDialogueResponse
    {
        public bool Confirmed { get; set; }
        public List<Output> Inputs = new List<Output>();
        public class Output
        {
            public string Name { get; set; }
            public object Value { get; set; }
            public InputDialogueInputType Type { get; set; }

            public T GetValue<T>()
            {
                if (Value == null) { return default(T); }
                if(Value.GetType() != typeof(T))
                {
                    var results = Value.ToString().DetectPotentialTypes(new List<Type>() { typeof(T) });
                    if(results.FirstOrDefault(f => f.Type == typeof(T)) != null)
                    {
                        return (T)results.FirstOrDefault(f => f.Type == typeof(T)).Result;
                    }
                }
                return (T)Value;
            }
        }

        public T GetValue<T>(string name)
        {
            return (T)Inputs.Single(s => s.Name == name).GetValue<T>();
        }

        public T GetValue<T>(int index)
        {
            return (T)Inputs[index].GetValue<T>();
        }
        public InputDialogueResponse(bool confirm = false)
        {
            Confirmed = confirm;
        }
    }
}
