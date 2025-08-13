using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;  
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MoltenCore.Constants
{
    public static class ConcurrentBag
    {
        static Object locker = new object();

        public static void Clear<T>(this ConcurrentBag<T> bag)
        {
            bag = new ConcurrentBag<T>();
        }



        public static object GetDefault(this Type t)
        {
            var defaultValue = typeof(ConcurrentBag)  
                .GetRuntimeMethod(nameof(GetDefaultGeneric), new Type[] { })
                .MakeGenericMethod(t).Invoke(null, null);
            return defaultValue;
        }

        public static T GetDefaultGeneric<T>()
        {
            return default(T);
        }


        public static void Remove<T>(this ConcurrentBag<T> bag, List<T> itemlist)
        {
            try
            {
                lock (locker)
                {
                    List<T> removelist = bag.ToList();

                    Parallel.ForEach(itemlist, currentitem =>
                    {
                        removelist.Remove(currentitem);
                    });

                    bag = new ConcurrentBag<T>();


                    Parallel.ForEach(removelist, currentitem =>
                    {
                        bag.Add(currentitem);
                    });
                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        public static void Remove<T>(this ConcurrentBag<T> bag, T removeitem)
        {
            try
            {
                lock (locker)
                {
                    List<T> removelist = bag.ToList();
                    removelist.Remove(removeitem);

                    bag = new ConcurrentBag<T>();

                    Parallel.ForEach(removelist, currentitem =>
                    {
                        bag.Add(currentitem);
                    });
                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }
    }
        public static class Extensions
    {
        public static void  SetPropertyValueFromString(this object target, string propertyName, string propertyValue)
        {
            PropertyInfo oProp = target.GetType().GetProperty(propertyName);
            Type tProp = oProp.PropertyType;
            try
            {
                var matched = false;
                if((tProp == typeof(bool) || tProp == typeof(bool?)) && propertyValue != null)
                {
                    var trues = new string[] { "yes", "y", "enabled", "yup", "on", };
                    var falses = new string[] { "no", "n", "disabled", "nope", "off" };
                    if (trues.Contains(propertyValue.ToLower().Trim())) 
                    {
                        oProp.SetValue(target, true);
                    }
                    if (falses.Contains(propertyValue.ToLower().Trim())) 
                    {
                        oProp.SetValue(target, false);
                    }
                }
                if(!matched)
                {
                    if (tProp.IsEnum)
                    {
                        var names = Enum.GetNames(tProp);
                        var match = names.FirstOrDefault(w => w == propertyValue);
                        if (match != null)
                        {
                            oProp.SetValue(target, Enum.Parse(tProp, propertyValue));
                        }
                    }
                    else
                    {
                        //Nullable properties have to be treated differently, since we 
                        //  use their underlying property to set the value in the object
                        if (tProp.IsGenericType && tProp.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
                        {
                            //if it's null, just set the value from the reserved word null, and return
                            if (propertyValue == null)
                            {
                                oProp.SetValue(target, null, null);
                                return;
                            }

                            //Get the underlying type property instead of the nullable generic
                            tProp = new NullableConverter(oProp.PropertyType).UnderlyingType;
                        }

                        //use the converter to get the correct value
                        oProp.SetValue(target, Convert.ChangeType(propertyValue, tProp), null);
                    }
                }
            }
            catch (Exception e)
            {

            }
        }

        public class ConversionResult
        {
            public ConversionResult(Type type, object result) { Type = type;Result = result; }
            public Type Type { get; set; }
            public object Result { get; set; }

            public override string ToString()
            {
                return Type.Name + " [" + Result.ToString() + "]";
            }
        }

        private static List<Type> _ConvertableTypes;
        private static List<Type> ConvertableTypes
        {
            get
            {
                if (_ConvertableTypes != null)
                {
                    return _ConvertableTypes;
                }
                _ConvertableTypes = new List<Type>() {
                 typeof(int), typeof(double), typeof(long), typeof(decimal), typeof(float),
                 typeof(DateTime), typeof(TimeSpan),typeof(bool)};
                _ConvertableTypes.AddRange(Assembly.GetEntryAssembly().GetTypes().Where(w => w.IsEnum).ToList());
                _ConvertableTypes.AddRange(AppDomain.CurrentDomain.GetAssemblies().Where(w => w.FullName.Contains("MoltenCore.")).SelectMany(s => s.GetTypes().Where(w => w.IsEnum).ToList()));
                return _ConvertableTypes;
            }
        }

        public static object GetDefaultValue(this Type t)
        {
            if (t.IsValueType)
                return Activator.CreateInstance(t);

            return null;
        }
        public static ConversionResult[] DetectPotentialTypes(this string value, List<Type> types = null)
        {
            if(types == null)
            {
                types = _ConvertableTypes;
            }
            types = types.Where(w => !w.FullName.Contains("List") && !w.FullName.Contains("Collection") && !w.FullName.Contains("Array")).ToList();
            if (value == null || value == "") { return new List<ConversionResult>() { new ConversionResult(typeof(string), value ) }.ToArray(); }
            var ret = new List<ConversionResult>();
            //ret.Add(new ConversionResult(typeof(string), value));

            foreach(var type in types)
            {
               
                    try
                    {
                        if (type.IsEnum)
                        {
                            var names = Enum.GetNames(type);
                            var match = names.FirstOrDefault(w => w == value.Replace(" ", ""));
                            if (match != null)
                            {
                                var p = Enum.Parse(type, value.Replace(" ", ""));
                                ret.Add(new ConversionResult(type, p));
                            }

                            int iout = 0;
                            if (int.TryParse(value, out iout))
                            {
                                if (iout <= names.Length) { ret.Add(new ConversionResult(type, Enum.Parse(type, names[iout]))); }
                            }
                        }
                        else if (type == typeof(DateTime) || type == typeof(DateTime?))
                        {
                            DateTime iout = DateTime.Now;
                            if (DateTime.TryParse(value, out iout))
                            {
                                ret.Add(new ConversionResult(type, iout));
                            }
                        }
                        else if (type.BaseType != null && type.BaseType.Name == "BaseEntity")
                        {
                            
                        }
                        else if (type.Name == "DBUser")
                        {

                        }
                        else if (type.Name == "BaseEntityMeta")
                        {

                        }
                        else if (type.Name == "GeoLocation")
                        {

                        }
                        else if (type == typeof(bool) || type == typeof(bool?))
                        {
                            bool iout = false;
                            if (bool.TryParse(value, out iout))
                            {
                                ret.Add(new ConversionResult(type, iout));
                            }
                        }
                        else if (type == typeof(Guid) || type == typeof(Guid?))
                        {
                            Guid iout = default(Guid);
                            if (Guid.TryParse(value, out iout))
                            {
                                ret.Add(new ConversionResult(type, iout));
                            }
                        }
                        else if (type == typeof(TimeSpan) || type == typeof(TimeSpan?))
                        {
                            TimeSpan iout = TimeSpan.Zero;
                            if (TimeSpan.TryParse(value, out iout))
                            {
                                ret.Add(new ConversionResult(type, iout));
                            }
                        }
                        else if (type == typeof(int) || type == typeof(int?))
                        {
                            int iout = 0;
                            if (int.TryParse(value, out iout))
                            {
                                ret.Add(new ConversionResult(type, iout));
                            }
                        }
                        else if (type == typeof(decimal) || type == typeof(decimal?))
                        {
                            decimal iout = 0;
                            if (decimal.TryParse(value, out iout))
                            {
                                ret.Add(new ConversionResult(type, iout));
                            }
                        }
                        else
                        {

                            var p = Convert.ChangeType(value, type);
                            ret.Add(new ConversionResult(type, p));
                        }
                    }
                    catch(Exception e)
                    {

                    }
               
            }
      
           // var ss = "Value '" + value + "' can be successfully converted to types [" + String.Join(", ", ret.Select(s => s.Type.Name)) + "]";
          // Trace.WriteLine(ss);
          if(!ret.Where(w => w.Type == typeof(bool)).Any())
            {
                var trues = new string[] { "yes",  "y",  "enabled",  "yup",  "on", };
                var falses = new string[] { "no", "n", "disabled", "nope",  "off" };
                if (trues.Contains(value.ToLower().Trim())) { ret.Add(new ConversionResult(typeof(bool), true)); }
                if (falses.Contains(value.ToLower().Trim())) { ret.Add(new ConversionResult(typeof(bool), false)); }

            }
            return ret.ToArray();
        }
        public static string ToReadableTimespan(this TimeSpan ts)
        {
            // formats and its cutoffs based on totalseconds
            var cutoff = new SortedList<long, string> {
       {59, "{3:S}" },
       {60, "{2:M}" },
       {60*60-1, "{2:M}, {3:S}"},
       {60*60, "{1:H}"},
       {24*60*60-1, "{1:H}, {2:M}"},
       {24*60*60, "{0:D}"},
       {Int64.MaxValue , "{0:D}, {1:H}"}
     };

            // find nearest best match
            var find = cutoff.Keys.ToList()
                          .BinarySearch((long)ts.TotalSeconds);
            // negative values indicate a nearest match
            var near = find < 0 ? Math.Abs(find) - 1 : find;
            // use custom formatter to get the string
            var ret = String.Format(
                new HMSFormatter(),
                cutoff[cutoff.Keys[near]],
                ts.Days,
                ts.Hours,
                ts.Minutes,
                ts.Seconds);
            if (ret == "0 Seconds") 
            {
                return ts.TotalMilliseconds.ToString().Split('.').First() + " Milliseconds";
            }
            return ret;
        }

        // formatter for forms of
        // seconds/hours/day
        public class HMSFormatter : ICustomFormatter, IFormatProvider
        {
            // list of Formats, with a P customformat for pluralization
            static Dictionary<string, string> timeformats = new Dictionary<string, string> {
        {"S", "{0:P:Seconds:Second}"},
        {"M", "{0:P:Minutes:Minute}"},
        {"H","{0:P:Hours:Hour}"},
        {"D", "{0:P:Days:Day}"}
    };

            public string Format(string format, object arg, IFormatProvider formatProvider)
            {
                return String.Format(new PluralFormatter(), timeformats[format], arg);
            }

            public object GetFormat(Type formatType)
            {
                return formatType == typeof(ICustomFormatter) ? this : null;
            }
        }

        // formats a numeric value based on a format P:Plural:Singular
        public class PluralFormatter : ICustomFormatter, IFormatProvider
        {

            public string Format(string format, object arg, IFormatProvider formatProvider)
            {
                if (arg != null)
                {
                    var parts = format.Split(':'); // ["P", "Plural", "Singular"]

                    if (parts[0] == "P") // correct format?
                    {
                        // which index postion to use
                        int partIndex = (arg.ToString() == "1") ? 2 : 1;
                        // pick string (safe guard for array bounds) and format
                        return String.Format("{0} {1}", arg, (parts.Length > partIndex ? parts[partIndex] : ""));
                    }
                }
                return String.Format(format, arg);
            }

            public object GetFormat(Type formatType)
            {
                return formatType == typeof(ICustomFormatter) ? this : null;
            }
        }
        public static List<List<T>> SplitList<T>(this List<T> locations, int nSize)
        {
            var list = new List<List<T>>();

            for (int i = 0; i < locations.Count; i += nSize)
            {
                list.Add(locations.GetRange(i, Math.Min(nSize, locations.Count - i)));
            }

            return list;
        }

        public static byte[] ReadToByteArray(this System.IO.Stream stream)
        {
            long originalPosition = 0;

            if (stream.CanSeek)
            {
                originalPosition = stream.Position;
                stream.Position = 0;
            }

            try
            {
                byte[] readBuffer = new byte[4096];

                int totalBytesRead = 0;
                int bytesRead;

                while ((bytesRead = stream.Read(readBuffer, totalBytesRead, readBuffer.Length - totalBytesRead)) > 0)
                {
                    totalBytesRead += bytesRead;

                    if (totalBytesRead == readBuffer.Length)
                    {
                        int nextByte = stream.ReadByte();
                        if (nextByte != -1)
                        {
                            byte[] temp = new byte[readBuffer.Length * 2];
                            Buffer.BlockCopy(readBuffer, 0, temp, 0, readBuffer.Length);
                            Buffer.SetByte(temp, totalBytesRead, (byte)nextByte);
                            readBuffer = temp;
                            totalBytesRead++;
                        }
                    }
                }

                byte[] buffer = readBuffer;
                if (readBuffer.Length != totalBytesRead)
                {
                    buffer = new byte[totalBytesRead];
                    Buffer.BlockCopy(readBuffer, 0, buffer, 0, totalBytesRead);
                }
                return buffer;
            }
            finally
            {
                if (stream.CanSeek)
                {
                    stream.Position = originalPosition;
                }
            }
        }
        public static string ToViewString(this object ob)
        {
            if (ob == null) { return "..."; }
            if (ob is string) { return ob.ToString(); }
            if (ob is decimal) { return Math.Round((decimal)ob, 2).ToString(); }
            if (ob is DateTime) { return ((DateTime)ob).ToString("dd/MM/yyyy @ HH:mm"); }
            if (ob.GetType().IsEnum) { return ob.ToString().AddSpacesC(); }
            return ob.ToString();
        }
        public static string AddSpacesC(this string text)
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
        public static string ConstractingColorFromColorString(this string hex)
        {
            Color original = Color.FromArgb(int.Parse(hex.Replace("#", ""), System.Globalization.NumberStyles.AllowHexSpecifier));
            var c = ConstractingColorFromColor(original);
            return "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2");
            /*
            try
            {
                var color = System.Drawing.ColorTranslator.FromHtml(hex);
                var ret = color.ConstractingColorFromColor();
                return System.Drawing.ColorTranslator.ToHtml(ret);
            }
            catch {
                var color = Color.White;
                var ret = color.ConstractingColorFromColor();
                return System.Drawing.ColorTranslator.ToHtml(ret);
            }*/
        }
        public static Color ConstractingColorFromColor(this Color value)
        {
            Color color = (Color)value;
            double Y = 0.2126 * (color.R / 255) + 0.7152 * (color.G / 255) + 0.0722 * (color.B / 255);
            return Y > 0.4 ? Color.Black : Color.White;
        }
    }
    public static class EnumHelper
    {
        /// <summary>
        /// Gets an attribute on an enum field value
        /// </summary>
        /// <typeparam name="T">The type of the attribute you want to retrieve</typeparam>
        /// <param name="enumVal">The enum value</param>
        /// <returns>The attribute of type T that exists on the enum value</returns>
        /// <example><![CDATA[string desc = myEnumVariable.GetAttributeOfType<DescriptionAttribute>().Description;]]></example>
        public static T GetAttributeOfType<T>(this Enum enumVal) where T : System.Attribute
        {
            var type = enumVal.GetType();
            var memInfo = type.GetMember(enumVal.ToString());
            var attributes = memInfo[0].GetCustomAttributes(typeof(T), false);
            return (attributes.Length > 0) ? (T)attributes[0] : null;
        }

        public static List<object> SelectedValues(this Enum val)
        {
            var t = val.GetType();
            var values = Enum.GetValues(t);
            var active = new List<object>();
            foreach(var value in values)
            {
                long lValue = Convert.ToInt64(value);
                long lFlag = Convert.ToInt64(val);
                if ((lValue & lFlag) != 0)
                {
                    active.Add(value);
                }
            }
            return active;
        }

        private static void CheckIsEnum<T>(bool withFlags)
        {
            if (!typeof(T).IsEnum)
                throw new ArgumentException(string.Format("Type '{0}' is not an enum", typeof(T).FullName));
            if (withFlags && !Attribute.IsDefined(typeof(T), typeof(FlagsAttribute)))
                throw new ArgumentException(string.Format("Type '{0}' doesn't have the 'Flags' attribute", typeof(T).FullName));
        }

        public static bool IsFlagSet<T>(this T value, T flag) where T : struct
        {
            CheckIsEnum<T>(true);
            long lValue = Convert.ToInt64(value);
            long lFlag = Convert.ToInt64(flag);
            return (lValue & lFlag) != 0;
        }

        public static IEnumerable<T> GetFlags<T>(this T value) where T : struct
        {
            CheckIsEnum<T>(true);
            foreach (T flag in Enum.GetValues(typeof(T)).Cast<T>())
            {
                if (value.IsFlagSet(flag))
                    yield return flag;
            }
        }

        public static T SetFlags<T>(this T value, T flags, bool on) where T : struct
        {
            CheckIsEnum<T>(true);
            long lValue = Convert.ToInt64(value);
            long lFlag = Convert.ToInt64(flags);
            if (on)
            {
                lValue |= lFlag;
            }
            else
            {
                lValue &= (~lFlag);
            }
            return (T)Enum.ToObject(typeof(T), lValue);
        }

        public static T SetFlags<T>(this T value, T flags) where T : struct
        {
            return value.SetFlags(flags, true);
        }

        public static T ClearFlags<T>(this T value, T flags) where T : struct
        {
            return value.SetFlags(flags, false);
        }

        public static T CombineFlags<T>(this IEnumerable<T> flags) where T : struct
        {
            CheckIsEnum<T>(true);
            long lValue = 0;
            foreach (T flag in flags)
            {
                long lFlag = Convert.ToInt64(flag);
                lValue |= lFlag;
            }
            return (T)Enum.ToObject(typeof(T), lValue);
        }

        public static string GetDescription<T>(this T value) where T : struct
        {
            CheckIsEnum<T>(false);
            string name = Enum.GetName(typeof(T), value);
            if (name != null)
            {
                FieldInfo field = typeof(T).GetField(name);
                if (field != null)
                {
                    DescriptionAttribute attr = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) as DescriptionAttribute;
                    if (attr != null)
                    {
                        return attr.Description;
                    }
                }
            }
            return null;
        }
    }

    public static class StringExtensions
    {
        public static string AddCapitals(this string str)
        {
            if (str == null) { return null; }
            return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(str.ToLower());
        }
    }

    public static class ListExtensions
    {
        public static void Move<T>(this IList<T> list, int iIndexToMove,
            MoveDirection direction) 
        {

            if (direction == MoveDirection.Up)
            {
                if (iIndexToMove == 0) { return; }
                var old = list[iIndexToMove - 1];
                list[iIndexToMove - 1] = list[iIndexToMove];
                list[iIndexToMove] = old;
            }
            else
            {
                if (iIndexToMove == (list.Count - 1)){ return; }
                var old = list[iIndexToMove + 1];
                list[iIndexToMove + 1] = list[iIndexToMove];
                list[iIndexToMove] = old;
            }
        }
    }

    public enum MoveDirection
    {
        Up,
        Down
    }
}
