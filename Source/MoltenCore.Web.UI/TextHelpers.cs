using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace MoltenCore.Web.UI
{
    public static class TextHelpers
    {
        public static string AddSpacesBeforeCapitalizedWords2(string text, bool preserveAcronyms = true)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;
            StringBuilder newText = new StringBuilder(text.Length * 2);
            newText.Append(text[0]);
            for (int i = 1; i < text.Length; i++)
            {
                if (char.IsUpper(text[i]))
                    if ((text[i - 1] != ' ' && !char.IsUpper(text[i - 1])) ||
                        (preserveAcronyms && char.IsUpper(text[i - 1]) &&
                         i < text.Length - 1 && !char.IsUpper(text[i + 1])))
                        newText.Append(' ');
                newText.Append(text[i]);
            }
            return newText.ToString();
        }

        public static string CounterGroupLegendNameFromKey(string text, PropertyInfo prop,  bool preserveAcronyms = true)
        {
            if (text == null) { return "Unknown"; }
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;
            StringBuilder newText = new StringBuilder(text.Length * 2);
            newText.Append(text[0]);
            for (int i = 1; i < text.Length; i++)
            {
                if (char.IsUpper(text[i]))
                    if ((text[i - 1] != ' ' && !char.IsUpper(text[i - 1])) ||
                        (preserveAcronyms && char.IsUpper(text[i - 1]) &&
                         i < text.Length - 1 && !char.IsUpper(text[i + 1])))
                        newText.Append(' ');
                newText.Append(text[i]);
            }
            if(prop.PropertyType == typeof(bool))
            {
                var boolStyle = prop.BoolStyle();
                return newText.ToString().Replace("True", boolStyle.True).Replace("False", boolStyle.False);
            }
            return newText.ToString().Replace("i OS", "iOS");
        }
    }
}
