using Xamarin.Forms;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Collections;

namespace MoltenCore.Mobile.Test
{
    public class XamarinReflection
    {
        static List<Type> ProprtyTypes = new List<Type>() {
            typeof(Color), typeof(string),
            typeof(DateTime), typeof(int),
            typeof(bool), typeof(double),
            typeof(decimal), typeof(float),
            typeof(Aspect),
            typeof(ImageSource),
            typeof(Thickness),
            typeof(LayoutOptions),
            typeof(IEnumerable),
            typeof(StackOrientation),
            typeof(DataTemplate),
            typeof(TextType),
            typeof(TextAlignment),
            typeof(FontAttributes),
            typeof(LineBreakMode),
            typeof(TextTransform)
        };

        public static void Run()
        {
            var controlTypes = new List<Type>()
            {
                typeof(BoxView),
                typeof(Expander),
                typeof(Label),
                typeof(Image),
                typeof(MediaElement),
                typeof(WebView),
                //Action related
                typeof(Button),
                typeof(ImageButton),
                typeof(RadioButton),
                typeof(RefreshView),
                typeof(SearchBar),
                typeof(SwipeView),
                //Edit related
                typeof(CheckBox),
                typeof(Slider),
                typeof(Stepper),
                typeof(Switch),
                typeof(DatePicker),
                typeof(TimePicker),
                typeof(Entry),
                typeof(Editor),
                //Activity
                typeof(ActivityIndicator),
                typeof(ProgressBar),
                //Collectyions
                typeof(CarouselView),
                typeof(CollectionView),
                typeof(IndicatorView),
                typeof(ListView),
                typeof(Picker),
                typeof(TableView)
            };

            var layoutType = new List<Type>() {
                typeof(ContentView),
                typeof(Frame),
                typeof(ScrollView),
                typeof(TemplatedView),
                typeof(ContentPresenter),
                typeof(StackLayout),
                typeof(Grid),
                typeof(AbsoluteLayout),
                typeof(RelativeLayout),
                typeof(FlexLayout)
            };

            var classes = new List<string>();
            classes.Add("//Core #######################################################################################################################################");
            classes.Add(GenerateClass(typeof(VisualElement), false, "object, IDataStoreEntity"));
            classes.Add(GenerateClass(typeof(Layout), false, "View"));
            classes.Add(GenerateClass(typeof(View), false, "VisualElement"));

            classes.Add("//Layouts #######################################################################################################################################");
            foreach (var type in layoutType)
            {
                var classData = GenerateClass(type, true, "Layout");
                classes.Add(classData);
            }

            classes.Add("//Controls #######################################################################################################################################");
            foreach (var type in controlTypes)
            {
                var classData = GenerateClass(type);
                classes.Add(classData);
            }

            var output = "using System;" + Environment.NewLine;
            output += "using System.Collections;" + Environment.NewLine;
            output += "using System.Collections.Generic;" + Environment.NewLine;
            output += "namespace MoltenCore.Data.DTO.Mobile.UI" + Environment.NewLine;
            output += "{" + Environment.NewLine;
            output += String.Join(Environment.NewLine + Environment.NewLine, classes);
            output += "}" + Environment.NewLine;
            System.IO.File.WriteAllText(Environment.CurrentDirectory + "/ControlViewModels.cs", output);
        }

        static string GenerateClass(Type type, bool subtype = true, string baseClass = null)
        {
            var classData = "public class " + type.Name;
            if (baseClass == null)
            {
                baseClass = "View";
            }
            classData += " : " + baseClass;

            classData += Environment.NewLine + "{";

            classData += Environment.NewLine + "         public " + type.Name + "() { ClassType = this.GetType().AssemblyQualifiedName; }";
            classData += Environment.NewLine + "         public string ClassType { get; set; }";
            var props = type.GetProperties().Where(w => w.CanWrite);
            if (subtype)
            {
                props = props.Where(w => w.DeclaringType != typeof(View) && w.DeclaringType != typeof(VisualElement) && w.DeclaringType != typeof(Layout)).Where(w => w.Name != "AutomationId" && w.Name != "StyleId" && w.Name != "ClassId");
            }
            if (type == typeof(View))
            {
                props = props.Where(w => w.DeclaringType != typeof(VisualElement)).Where(w => w.Name != "AutomationId" && w.Name != "StyleId" && w.Name != "ClassId");
            }
            object instance = null;
            try
            {
                instance = Activator.CreateInstance(type);
            }
            catch { }

            foreach (var prop in props)
            {
                if (ProprtyTypes.Contains(prop.PropertyType))
                {
                    classData += Environment.NewLine + "        public " + prop.PropertyType.Name.Replace("Color", "string").Replace("DataTemplate", "View").Replace("ImageSource", "string").Replace("Boolean", "bool").Replace("Int32", "int").Replace("String", "string").Replace("Double", "double") + "? " + prop.Name + " { get; set; }";
                }
            }
            if (type == typeof(VisualElement))
            {
                classData += Environment.NewLine + "        public int Row { get; set; } = 0;";
                classData += Environment.NewLine + "        public int Column { get; set; } = 0;";
                classData += Environment.NewLine + "        public int RowSpan { get; set; } = 1;";
                classData += Environment.NewLine + "        public int ColumnSpan { get; set; } = 1;";
            }
            if (type == typeof(Grid))
            {
                classData += Environment.NewLine + "        public string RowDefinitions { get; set; }";
                classData += Environment.NewLine + "        public string ColumnDefinitions { get; set; }";
            }

            if (type != typeof(VisualElement) && type != typeof(View) && type != typeof(Layout))
            {
                if(true)
                {
                    classData += Environment.NewLine + "        public List<Binding> Binders { get; set; } = new List<Binding>();";
                    classData += Environment.NewLine + "        public " + type.Name + " Bind(" + type.Name + "Bindings type, string property){ Binders.Add(new Binding(type,property)); return this; }";
                    var bindable = type.GetFields().Where(w => w.FieldType.Name == "BindableProperty").ToList();
                    bindable.AddRange(typeof(View).GetFields().Where(w => w.FieldType.Name == "BindableProperty"));
                    bindable.AddRange(typeof(VisualElement).GetFields().Where(w => w.FieldType.Name == "BindableProperty"));
                    var bindableEnum = Environment.NewLine + "        public enum " + type.Name + "Bindings" + Environment.NewLine + "        {" + Environment.NewLine;
                    foreach (var bind in bindable)
                    {
                        bindableEnum += "                " + bind.Name.Replace("Property", "");
                        if (bind != bindable.Last())
                        {
                            bindableEnum += "," + Environment.NewLine;
                        }
                    }
                    bindableEnum += Environment.NewLine + "        }" + Environment.NewLine;
                    classData += bindableEnum;

                    classData += "                public class Binding : UIBinding" + Environment.NewLine + "        {" + Environment.NewLine;
                    classData += "                public Binding(){ }" + Environment.NewLine;
                    classData += "                public Binding(" + type.Name + "Bindings type, string propertyName)" + Environment.NewLine;
                    classData += "                {" + Environment.NewLine;
                    classData += "                        PropertyName = propertyName;" + Environment.NewLine;
                    classData += "                        Type = type;" + Environment.NewLine;
                    classData += "                }" + Environment.NewLine;

                    classData += "public " + type.Name + "Bindings Type { get; set; }" + Environment.NewLine;
                    classData += Environment.NewLine + "        }" + Environment.NewLine;
                }



                var eventHandlers = type.GetEvents().ToList();
                eventHandlers.AddRange(typeof(View).GetEvents());
                eventHandlers.AddRange(typeof(VisualElement).GetEvents());
                eventHandlers = eventHandlers.GroupBy(g => g.Name).Select(s => s.First()).ToList();
                if (eventHandlers.Any())
                {
                    classData += Environment.NewLine + "        public List<EventListener> Events { get; set; } = new List<EventListener>();";
                    classData += Environment.NewLine + "        public " + type.Name + " Listen(" + type.Name + "Events type, string property){ Events.Add(new EventListener(type,property)); return this; }";

                    var listenableEvents = Environment.NewLine + "        public enum " + type.Name + "Events" + Environment.NewLine + "        {" + Environment.NewLine;
                    foreach (var bind in eventHandlers)
                    {
                        listenableEvents += "                " + bind.Name;
                        if (bind != eventHandlers.Last())
                        {
                            listenableEvents += "," + Environment.NewLine;
                        }
                    }
                    listenableEvents += Environment.NewLine + "        }" + Environment.NewLine;
                    classData += listenableEvents;

                    classData += "                public class EventListener : UIEvent" + Environment.NewLine + "        {" + Environment.NewLine;
                    classData += "                public EventListener(){ }" + Environment.NewLine;
                    classData += "                public EventListener(" + type.Name + "Events type, string propertyName)" + Environment.NewLine;
                    classData += "                {" + Environment.NewLine;
                    classData += "                        PropertyName = propertyName;" + Environment.NewLine;
                    classData += "                        Type = type;" + Environment.NewLine;
                    classData += "                }" + Environment.NewLine;

                    classData += "public " + type.Name + "Events Type { get; set; }" + Environment.NewLine;
                    classData += Environment.NewLine + "        }" + Environment.NewLine;
                }
            }


            var multiChild = new List<Type>() { typeof(StackLayout), typeof(Grid), typeof(AbsoluteLayout), typeof(RelativeLayout), typeof(FlexLayout) };
            var singlechild = new List<Type>() { typeof(ContentView), typeof(Frame), typeof(ScrollView), typeof(TemplatedView), typeof(ContentPresenter) };
            if (multiChild.Contains(type))
            {
                classData += Environment.NewLine + "        public List<View> Children { get; set; } = new List<View>();";
            }
            if (singlechild.Contains(type))
            {
                classData += Environment.NewLine + "        public View Content { get; set; }";
            }
            if (type != typeof(View) && type != typeof(VisualElement))
            {
                classData += Environment.NewLine + "        public override Type ActualType(){ return Type.GetType(\"" + type.AssemblyQualifiedName + "\"); }";
                classData += Environment.NewLine + "        public override object GetView(){ return MobileAbstractionLogic.GetControlFromViewModel(this); }";
            }
            if (type == typeof(VisualElement))
            {
                classData += Environment.NewLine + "        public virtual Type ActualType(){ return Type.GetType(\"" + type.AssemblyQualifiedName + "\"); }";
                classData += Environment.NewLine + "        public virtual object GetView(){ return null; }";
            }
            classData += Environment.NewLine + "}" + Environment.NewLine;
            return classData;
        }
    }
}
