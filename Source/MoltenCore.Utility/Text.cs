using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace MoltenCore.Utility
{
    public static class Text
    {
        public static string MergeTags(this object ob, string text, string emptyString = "..")
        {
            var ret = text;
            if (text == null) { return ""; }
            foreach(var item in ob.GetType().GetProperties())
            {
                var propertyName = item.Name;
                var spacedName = item.Name.AddSpaces();
                var metaName = item.Meta().DisplayName;
                try
                {
                    var val = item.GetValue(ob);
                    if (val != null)
                    {
                        var stringval = val.ToString();
                        if (item.IsDate())
                        {
                            stringval = val.ToString().Replace(" 00:00:00", "");
                        }
                        ret = ret.Replace("[" + propertyName + "]", stringval);
                        ret = ret.Replace("[" + propertyName.ToLower() + "]", stringval);
                        ret = ret.Replace("[" + spacedName + "]", stringval);
                        ret = ret.Replace("[" + spacedName.ToLower() + "]", stringval);
                        if (metaName != spacedName)
                        {
                            ret = ret.Replace("[" + metaName + "]", stringval);
                            ret = ret.Replace("[" + metaName.ToLower() + "]", stringval);
                        }
                    }
                    else
                    {
                        ret = ret.Replace("[" + propertyName + "]", emptyString);
                        ret = ret.Replace("[" + propertyName.ToLower() + "]", emptyString);
                        ret = ret.Replace("[" + spacedName + "]", emptyString);
                        ret = ret.Replace("[" + spacedName.ToLower() + "]", emptyString);
                        if (metaName != spacedName)
                        {
                            ret = ret.Replace("[" + metaName + "]", emptyString);
                            ret = ret.Replace("[" + metaName.ToLower() + "]", emptyString);
                        }
                    }
                }
                catch { }
                
            }

            return ret;
        }
        public static string RemoveSpecialCharacters(this string str)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in str)
            {
                if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == '.' || c == '_')
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
        public static string AddSpaces(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;
            StringBuilder newText = new StringBuilder(text.Length * 2);
            newText.Append(text[0]);
            for (int i = 1; i < text.Length; i++)
            {
                if (char.IsUpper(text[i]))
                    if ((text[i - 1] != ' ' && !char.IsUpper(text[i - 1])) ||
                        (char.IsUpper(text[i - 1]) &&
                         i < text.Length - 1 && !char.IsUpper(text[i + 1])))
                        newText.Append(' ');
                newText.Append(text[i]);
            }
            newText = newText.Replace("i OS", "iOS");
            return newText.ToString();
        }

        public static long ToNumberUnder(this string val, int max)
        {
            if (val == null) { val = "x"; }
            var hash = FNVConstants.CreateHash(val);
            var no = hash % max;
            if(no < 0)
            {
                no = Math.Abs(no);
            }
            return no;
        }

        public static class FNVConstants
        {
            public static readonly int OffsetBasis = unchecked((int)2166136261);
            public static readonly int Prime = 16777619;

            public static int CreateHash(params string[] objs)
            {
                var items = new List<string>() { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z" };
                var s = objs[0].RemoveExcept(alphas: true).ToLower();
                var i = 0;
                foreach(var x in s.ToArray())
                {
                    var index = items.IndexOf(new string(new char[] { x }));
                    i = i + index + 1;
                }
                return objs.Aggregate(OffsetBasis, (r, o) => (r ^ i) * Prime);
            }
        }

        public static string RemoveExcept(this string value, bool alphas = false, bool numerics = false, bool dashes = false, bool underlines = false, bool spaces = false, bool periods = false)
        {
            if (string.IsNullOrWhiteSpace(value)) return value;
            if (new[] { alphas, numerics, dashes, underlines, spaces, periods }.All(x => x == false)) return value;

            var whitelistChars = new HashSet<char>(string.Concat(
                alphas ? "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ" : "",
                numerics ? "0123456789" : "",
                dashes ? "-" : "",
                underlines ? "_" : "",
                periods ? "." : "",
                spaces ? " " : ""
            ).ToCharArray());

            var scrubbedValue = value.Aggregate(new StringBuilder(), (sb, @char) => {
                if (whitelistChars.Contains(@char)) sb.Append(@char);
                return sb;
            }).ToString();

            return scrubbedValue;
        }

        public static string AddCapital(this string str)
        {
            if (str == null) { return null; }
            return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(str.ToLower());
        }

        public static string CapitalizeFirstLetter(this string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }
            return char.ToUpper(s[0]) + s.Substring(1);
        }

        public static string RenderToTextFile(List<object> items, List<PropertyInfo> props)
        {
            var textData = "";
            foreach (var record in items)
            {
                var rec = "";
                var model = (IDictionary<string, object>)record;
                foreach (var prop in props)
                {
                    rec = rec + prop.Name + " : " + model[prop.Name] + Environment.NewLine;
                }
                rec = rec + "---------------------------------------" + Environment.NewLine;
                textData += rec;
            }
            return textData;
        }
    }
}
