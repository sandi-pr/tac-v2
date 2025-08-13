using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Logic;
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;

namespace MoltenCore.Web.UI.ViewModels
{
    public class InputDialogueModelWebOLD : InteractionBase
    {
        public InputDialogueModelWebOLD() { }
        public InputDialogueModelWebOLD(string title, string text, string inputtitle, InputDialogueInputType inputType, string placeholder, string defaultValue = null, string ok = "Ok", string cancel = "Cancel")
        {
            Title = title;
            Text = text;
            Ok = ok;
            Cancel = cancel;
            Inputs.Add(new Input() { Name = inputtitle, Type = inputType, Placeholder = placeholder, StringValue = defaultValue });
        }

        public InputDialogueModelWebOLD(string title, string text, string ok = "Ok", string cancel = "Cancel")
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
            public Input(string name, InputDialogueInputType type = InputDialogueInputType.Text)
            {
                Name = name;
                Type = type;
            }

            public Input(string name, Type typeClass)
            {
                Name = name;
                if (typeClass == typeof(string))
                {
                    Type = InputDialogueInputType.Text;
                }
            }

            public string Name { get; set; }
            public WebIcon Icon { get; set; }
            public string Help { get; set; }

            public string StringValue { get; set; }

            [DataType(DataType.MultilineText)]
            public string MultilineTextValue { get; set; }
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

            public Type EntityType { get; set; }

            public class InputDialogueListSource : IListSource
            {
                public List<ListItem> Items(object session, object context)
                {
                    var s = session as ISessionService;
                    var field = context as Input;
                    if (field.EntityType == null) { return new List<ListItem>(); }
                    var set = field.EntityType.GetBaseEntityLogic().GetModels(s.Data, s, false);
                    return set.Select(s => new ListItem(s.ToString(), s, null)).ToList();
                }
            }

            [ListSource(typeof(InputDialogueListSource))]
            public BaseEntity EntityValue { get; set; }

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
                    case InputDialogueInputType.Entity:
                        return EntityValue;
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
                    case InputDialogueInputType.Entity:
                        return nameof(EntityValue);
                }
                return null;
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
                    case InputDialogueInputType.MultilineText:
                        MultilineTextValue = (string)value;
                        return;
                    case InputDialogueInputType.Entity:
                        EntityValue = value as BaseEntity;
                        return;
                }
            }
            public InputDialogueInputType Type { get; set; }
        }

    }
  
}
