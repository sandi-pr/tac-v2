/*using System;
using System.Collections;
using System.Collections.Generic;
namespace MoltenCore.Data.DTO.Mobile.UI
{
    //Core #######################################################################################################################################
    
    public class VisualElement : object, IDataStoreEntity
    {
        public VisualElement() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public double? AnchorX { get; set; }
        public double? AnchorY { get; set; }
        public string? BackgroundColor { get; set; }
        public double? Height { get; set; }
        public double? HeightRequest { get; set; }
        public bool? InputTransparent { get; set; }
        public bool? IsEnabled { get; set; }
        public bool? IsVisible { get; set; }
        public double? MinimumHeightRequest { get; set; }
        public double? MinimumWidthRequest { get; set; }
        public double? Opacity { get; set; }
        public double? Rotation { get; set; }
        public double? RotationX { get; set; }
        public double? RotationY { get; set; }
        public double? Scale { get; set; }
        public double? ScaleX { get; set; }
        public double? ScaleY { get; set; }
        public int? TabIndex { get; set; }
        public bool? IsTabStop { get; set; }
        public double? TranslationX { get; set; }
        public double? TranslationY { get; set; }
        public double? Width { get; set; }
        public double? WidthRequest { get; set; }
        public double? X { get; set; }
        public double? Y { get; set; }
        public bool? DisableLayout { get; set; }
        public bool? IsInNativeLayout { get; set; }
        public bool? IsNativeStateConsistent { get; set; }
        public bool? IsPlatformEnabled { get; set; }
        public string? AutomationId { get; set; }
        public string? ClassId { get; set; }
        public string? StyleId { get; set; }
        public int Row { get; set; } = 0;
        public int Column { get; set; } = 0;
        public int RowSpan { get; set; } = 1;
        public int ColumnSpan { get; set; } = 1;
        public virtual Type ActualType() { return Type.GetType("Xamarin.Forms.VisualElement, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public virtual object GetView() { return null; }
    }


    public class Layout : View
    {
        public Layout() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public bool? IsClippedToBounds { get; set; }
        public Thickness? Padding { get; set; }
        public bool? CascadeInputTransparent { get; set; }
        public LayoutOptions? HorizontalOptions { get; set; }
        public Thickness? Margin { get; set; }
        public LayoutOptions? VerticalOptions { get; set; }
        public double? AnchorX { get; set; }
        public double? AnchorY { get; set; }
        public string? BackgroundColor { get; set; }
        public double? HeightRequest { get; set; }
        public bool? InputTransparent { get; set; }
        public bool? IsEnabled { get; set; }
        public bool? IsVisible { get; set; }
        public double? MinimumHeightRequest { get; set; }
        public double? MinimumWidthRequest { get; set; }
        public double? Opacity { get; set; }
        public double? Rotation { get; set; }
        public double? RotationX { get; set; }
        public double? RotationY { get; set; }
        public double? Scale { get; set; }
        public double? ScaleX { get; set; }
        public double? ScaleY { get; set; }
        public int? TabIndex { get; set; }
        public bool? IsTabStop { get; set; }
        public double? TranslationX { get; set; }
        public double? TranslationY { get; set; }
        public double? WidthRequest { get; set; }
        public bool? DisableLayout { get; set; }
        public bool? IsInNativeLayout { get; set; }
        public bool? IsNativeStateConsistent { get; set; }
        public bool? IsPlatformEnabled { get; set; }
        public string? AutomationId { get; set; }
        public string? ClassId { get; set; }
        public string? StyleId { get; set; }
        public override Type ActualType() { return Type.GetType("Xamarin.Forms.Layout, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class View : VisualElement
    {
        public View() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public LayoutOptions? HorizontalOptions { get; set; }
        public Thickness? Margin { get; set; }
        public LayoutOptions? VerticalOptions { get; set; }
    }


    //Layouts #######################################################################################################################################

    public class ContentView : Layout
    {
        public ContentView() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public ContentView Bind(ContentViewBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum ContentViewBindings
        {
            Content,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(ContentViewBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ContentViewBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public ContentView Listen(ContentViewEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum ContentViewEvents
        {
            LayoutChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(ContentViewEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ContentViewEvents Type { get; set; }

        }

        public View Content { get; set; }
        public override Type ActualType() { return Type.GetType("Xamarin.Forms.ContentView, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class Frame : Layout
    {
        public Frame() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public bool? HasShadow { get; set; }
        public string? OutlineColor { get; set; }
        public string? BorderColor { get; set; }
        public Single? CornerRadius { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public Frame Bind(FrameBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum FrameBindings
        {
            OutlineColor,
            BorderColor,
            HasShadow,
            CornerRadius,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(FrameBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public FrameBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public Frame Listen(FrameEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum FrameEvents
        {
            LayoutChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(FrameEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public FrameEvents Type { get; set; }

        }

        public View Content { get; set; }
        public override Type ActualType() { return Type.GetType("Xamarin.Forms.Frame, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class ScrollView : Layout
    {
        public ScrollView() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public double? ScrollX { get; set; }
        public double? ScrollY { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public ScrollView Bind(ScrollViewBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum ScrollViewBindings
        {
            Orientation,
            ScrollX,
            ScrollY,
            ContentSize,
            HorizontalScrollBarVisibility,
            VerticalScrollBarVisibility,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(ScrollViewBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ScrollViewBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public ScrollView Listen(ScrollViewEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum ScrollViewEvents
        {
            ScrollToRequested,
            Scrolled,
            LayoutChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(ScrollViewEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ScrollViewEvents Type { get; set; }

        }

        public View Content { get; set; }
        public override Type ActualType() { return Type.GetType("Xamarin.Forms.ScrollView, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class TemplatedView : Layout
    {
        public TemplatedView() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public TemplatedView Bind(TemplatedViewBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum TemplatedViewBindings
        {
            ControlTemplate,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(TemplatedViewBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public TemplatedViewBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public TemplatedView Listen(TemplatedViewEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum TemplatedViewEvents
        {
            LayoutChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(TemplatedViewEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public TemplatedViewEvents Type { get; set; }

        }

        public View Content { get; set; }
        public override Type ActualType() { return Type.GetType("Xamarin.Forms.TemplatedView, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class ContentPresenter : Layout
    {
        public ContentPresenter() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public ContentPresenter Bind(ContentPresenterBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum ContentPresenterBindings
        {
            Content,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(ContentPresenterBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ContentPresenterBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public ContentPresenter Listen(ContentPresenterEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum ContentPresenterEvents
        {
            LayoutChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(ContentPresenterEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ContentPresenterEvents Type { get; set; }

        }

        public View Content { get; set; }
        public override Type ActualType() { return Type.GetType("Xamarin.Forms.ContentPresenter, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class StackLayout : Layout
    {
        public StackLayout() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public StackOrientation? Orientation { get; set; }
        public double? Spacing { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public StackLayout Bind(StackLayoutBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum StackLayoutBindings
        {
            Orientation,
            Spacing,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(StackLayoutBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public StackLayoutBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public StackLayout Listen(StackLayoutEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum StackLayoutEvents
        {
            LayoutChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(StackLayoutEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public StackLayoutEvents Type { get; set; }

        }

        public List<View> Children { get; set; } = new List<View>();
        public override Type ActualType() { return Type.GetType("Xamarin.Forms.StackLayout, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class Grid : Layout
    {
        public Grid() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public double? ColumnSpacing { get; set; }
        public double? RowSpacing { get; set; }
        public string RowDefinitions { get; set; }
        public string ColumnDefinitions { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public Grid Bind(GridBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum GridBindings
        {
            Row,
            RowSpan,
            Column,
            ColumnSpan,
            RowSpacing,
            ColumnSpacing,
            ColumnDefinitions,
            RowDefinitions,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(GridBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public GridBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public Grid Listen(GridEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum GridEvents
        {
            LayoutChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(GridEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public GridEvents Type { get; set; }

        }

        public List<View> Children { get; set; } = new List<View>();
        public override Type ActualType() { return Type.GetType("Xamarin.Forms.Grid, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class AbsoluteLayout : Layout
    {
        public AbsoluteLayout() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public AbsoluteLayout Bind(AbsoluteLayoutBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum AbsoluteLayoutBindings
        {
            LayoutFlags,
            LayoutBounds,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(AbsoluteLayoutBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public AbsoluteLayoutBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public AbsoluteLayout Listen(AbsoluteLayoutEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum AbsoluteLayoutEvents
        {
            LayoutChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(AbsoluteLayoutEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public AbsoluteLayoutEvents Type { get; set; }

        }

        public List<View> Children { get; set; } = new List<View>();
        public override Type ActualType() { return Type.GetType("Xamarin.Forms.AbsoluteLayout, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class RelativeLayout : Layout
    {
        public RelativeLayout() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public RelativeLayout Bind(RelativeLayoutBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum RelativeLayoutBindings
        {
            XConstraint,
            YConstraint,
            WidthConstraint,
            HeightConstraint,
            BoundsConstraint,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(RelativeLayoutBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public RelativeLayoutBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public RelativeLayout Listen(RelativeLayoutEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum RelativeLayoutEvents
        {
            LayoutChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(RelativeLayoutEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public RelativeLayoutEvents Type { get; set; }

        }

        public List<View> Children { get; set; } = new List<View>();
        public override Type ActualType() { return Type.GetType("Xamarin.Forms.RelativeLayout, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class FlexLayout : Layout
    {
        public FlexLayout() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public FlexLayout Bind(FlexLayoutBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum FlexLayoutBindings
        {
            Direction,
            JustifyContent,
            AlignContent,
            AlignItems,
            Position,
            Wrap,
            Order,
            Grow,
            Shrink,
            AlignSelf,
            Basis,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(FlexLayoutBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public FlexLayoutBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public FlexLayout Listen(FlexLayoutEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum FlexLayoutEvents
        {
            LayoutChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(FlexLayoutEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public FlexLayoutEvents Type { get; set; }

        }

        public List<View> Children { get; set; } = new List<View>();
        public override Type ActualType() { return Type.GetType("Xamarin.Forms.FlexLayout, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    //Controls #######################################################################################################################################

    public class BoxView : View
    {
        public BoxView() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public string? Color { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public BoxView Bind(BoxViewBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum BoxViewBindings
        {
            Color,
            CornerRadius,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(BoxViewBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public BoxViewBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public BoxView Listen(BoxViewEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum BoxViewEvents
        {
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(BoxViewEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public BoxViewEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.BoxView, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class Expander : View
    {
        public Expander() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public View? ContentTemplate { get; set; }
        public bool? IsExpanded { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public Expander Bind(ExpanderBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum ExpanderBindings
        {
            Header,
            Content,
            ContentTemplate,
            IsExpanded,
            ExpandAnimationLength,
            CollapseAnimationLength,
            ExpandAnimationEasing,
            CollapseAnimationEasing,
            State,
            CommandParameter,
            Command,
            ForceUpdateSizeCommand,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(ExpanderBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ExpanderBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public Expander Listen(ExpanderEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum ExpanderEvents
        {
            Tapped,
            LayoutChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(ExpanderEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ExpanderEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.Expander, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class Label : View
    {
        public Label() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public TextTransform? TextTransform { get; set; }
        public TextAlignment? HorizontalTextAlignment { get; set; }
        public LineBreakMode? LineBreakMode { get; set; }
        public string? Text { get; set; }
        public string? TextColor { get; set; }
        public double? CharacterSpacing { get; set; }
        public TextAlignment? VerticalTextAlignment { get; set; }
        public TextAlignment? XAlign { get; set; }
        public TextAlignment? YAlign { get; set; }
        public FontAttributes? FontAttributes { get; set; }
        public string? FontFamily { get; set; }
        public double? FontSize { get; set; }
        public double? LineHeight { get; set; }
        public int? MaxLines { get; set; }
        public Thickness? Padding { get; set; }
        public TextType? TextType { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public Label Bind(LabelBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum LabelBindings
        {
            HorizontalTextAlignment,
            XAlign,
            VerticalTextAlignment,
            YAlign,
            TextColor,
            CharacterSpacing,
            Font,
            Text,
            FontFamily,
            FontSize,
            FontAttributes,
            TextTransform,
            TextDecorations,
            FormattedText,
            LineBreakMode,
            LineHeight,
            MaxLines,
            Padding,
            TextType,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(LabelBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public LabelBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public Label Listen(LabelEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum LabelEvents
        {
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(LabelEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public LabelEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.Label, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class Image : View
    {
        public Image() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public Aspect? Aspect { get; set; }
        public bool? IsOpaque { get; set; }
        public bool? IsAnimationPlaying { get; set; }
        public string? Source { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public Image Bind(ImageBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum ImageBindings
        {
            Source,
            Aspect,
            IsOpaque,
            IsLoading,
            IsAnimationPlaying,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(ImageBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ImageBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public Image Listen(ImageEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum ImageEvents
        {
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(ImageEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ImageEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.Image, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class MediaElement : View
    {
        public MediaElement() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public Aspect? Aspect { get; set; }
        public bool? AutoPlay { get; set; }
        public bool? IsLooping { get; set; }
        public bool? KeepScreenOn { get; set; }
        public bool? ShowsPlaybackControls { get; set; }
        public double? Volume { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public MediaElement Bind(MediaElementBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum MediaElementBindings
        {
            Aspect,
            AutoPlay,
            BufferingProgress,
            CurrentState,
            Duration,
            IsLooping,
            KeepScreenOn,
            Position,
            ShowsPlaybackControls,
            Source,
            VideoHeight,
            VideoWidth,
            Volume,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(MediaElementBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public MediaElementBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public MediaElement Listen(MediaElementEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum MediaElementEvents
        {
            SeekRequested,
            StateRequested,
            PositionRequested,
            VolumeRequested,
            MediaEnded,
            MediaFailed,
            MediaOpened,
            SeekCompleted,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(MediaElementEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public MediaElementEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.MediaElement, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class WebView : View
    {
        public WebView() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public WebView Bind(WebViewBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum WebViewBindings
        {
            Source,
            CanGoBack,
            CanGoForward,
            Cookies,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(WebViewBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public WebViewBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public WebView Listen(WebViewEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum WebViewEvents
        {
            Navigated,
            Navigating,
            EvalRequested,
            EvaluateJavaScriptRequested,
            GoBackRequested,
            GoForwardRequested,
            ReloadRequested,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(WebViewEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public WebViewEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.WebView, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class Button : View
    {
        public Button() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public Thickness? Padding { get; set; }
        public string? BorderColor { get; set; }
        public int? BorderRadius { get; set; }
        public int? CornerRadius { get; set; }
        public double? BorderWidth { get; set; }
        public string? ImageSource { get; set; }
        public string? Text { get; set; }
        public string? TextColor { get; set; }
        public double? CharacterSpacing { get; set; }
        public FontAttributes? FontAttributes { get; set; }
        public string? FontFamily { get; set; }
        public double? FontSize { get; set; }
        public TextTransform? TextTransform { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public Button Bind(ButtonBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum ButtonBindings
        {
            Command,
            CommandParameter,
            ContentLayout,
            Text,
            TextColor,
            CharacterSpacing,
            Font,
            FontFamily,
            FontSize,
            TextTransform,
            FontAttributes,
            BorderWidth,
            BorderColor,
            BorderRadius,
            CornerRadius,
            ImageSource,
            Image,
            Padding,
            IsPressed,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(ButtonBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ButtonBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public Button Listen(ButtonEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum ButtonEvents
        {
            Clicked,
            Pressed,
            Released,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(ButtonEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ButtonEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.Button, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class ImageButton : View
    {
        public ImageButton() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public string? BorderColor { get; set; }
        public int? CornerRadius { get; set; }
        public double? BorderWidth { get; set; }
        public Aspect? Aspect { get; set; }
        public bool? IsOpaque { get; set; }
        public string? Source { get; set; }
        public Thickness? Padding { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public ImageButton Bind(ImageButtonBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum ImageButtonBindings
        {
            Command,
            CommandParameter,
            CornerRadius,
            BorderWidth,
            BorderColor,
            Source,
            Aspect,
            IsOpaque,
            IsLoading,
            IsPressed,
            Padding,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(ImageButtonBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ImageButtonBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public ImageButton Listen(ImageButtonEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum ImageButtonEvents
        {
            Clicked,
            Pressed,
            Released,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(ImageButtonEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ImageButtonEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.ImageButton, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class RadioButton : View
    {
        public RadioButton() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public bool? IsChecked { get; set; }
        public string? GroupName { get; set; }
        public Thickness? Padding { get; set; }
        public string? BorderColor { get; set; }
        public int? BorderRadius { get; set; }
        public int? CornerRadius { get; set; }
        public double? BorderWidth { get; set; }
        public string? ImageSource { get; set; }
        public string? Text { get; set; }
        public string? TextColor { get; set; }
        public double? CharacterSpacing { get; set; }
        public FontAttributes? FontAttributes { get; set; }
        public string? FontFamily { get; set; }
        public double? FontSize { get; set; }
        public TextTransform? TextTransform { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public RadioButton Bind(RadioButtonBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum RadioButtonBindings
        {
            IsChecked,
            GroupName,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(RadioButtonBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public RadioButtonBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public RadioButton Listen(RadioButtonEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum RadioButtonEvents
        {
            CheckedChanged,
            Clicked,
            Pressed,
            Released,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(RadioButtonEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public RadioButtonEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.RadioButton, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class RefreshView : View
    {
        public RefreshView() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public bool? IsRefreshing { get; set; }
        public string? RefreshColor { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public RefreshView Bind(RefreshViewBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum RefreshViewBindings
        {
            IsRefreshing,
            Command,
            CommandParameter,
            RefreshColor,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(RefreshViewBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public RefreshViewBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public RefreshView Listen(RefreshViewEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum RefreshViewEvents
        {
            Refreshing,
            LayoutChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(RefreshViewEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public RefreshViewEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.RefreshView, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class SearchBar : View
    {
        public SearchBar() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public string? CancelButtonColor { get; set; }
        public TextAlignment? HorizontalTextAlignment { get; set; }
        public TextAlignment? VerticalTextAlignment { get; set; }
        public FontAttributes? FontAttributes { get; set; }
        public string? FontFamily { get; set; }
        public double? FontSize { get; set; }
        public int? MaxLength { get; set; }
        public string? Text { get; set; }
        public bool? IsSpellCheckEnabled { get; set; }
        public bool? IsReadOnly { get; set; }
        public string? Placeholder { get; set; }
        public string? PlaceholderColor { get; set; }
        public string? TextColor { get; set; }
        public double? CharacterSpacing { get; set; }
        public TextTransform? TextTransform { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public SearchBar Bind(SearchBarBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum SearchBarBindings
        {
            SearchCommand,
            SearchCommandParameter,
            Text,
            CancelButtonColor,
            Placeholder,
            PlaceholderColor,
            FontFamily,
            FontSize,
            FontAttributes,
            HorizontalTextAlignment,
            VerticalTextAlignment,
            TextColor,
            CharacterSpacing,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(SearchBarBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public SearchBarBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public SearchBar Listen(SearchBarEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum SearchBarEvents
        {
            SearchButtonPressed,
            TextChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(SearchBarEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public SearchBarEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.SearchBar, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class SwipeView : View
    {
        public SwipeView() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public SwipeView Bind(SwipeViewBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum SwipeViewBindings
        {
            LeftItems,
            RightItems,
            TopItems,
            BottomItems,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(SwipeViewBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public SwipeViewBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public SwipeView Listen(SwipeViewEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum SwipeViewEvents
        {
            SwipeStarted,
            SwipeChanging,
            SwipeEnded,
            OpenRequested,
            CloseRequested,
            LayoutChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(SwipeViewEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public SwipeViewEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.SwipeView, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class CheckBox : View
    {
        public CheckBox() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public string? Color { get; set; }
        public bool? IsChecked { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public CheckBox Bind(CheckBoxBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum CheckBoxBindings
        {
            IsChecked,
            Color,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(CheckBoxBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public CheckBoxBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public CheckBox Listen(CheckBoxEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum CheckBoxEvents
        {
            CheckedChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(CheckBoxEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public CheckBoxEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.CheckBox, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class Slider : View
    {
        public Slider() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public string? MinimumTrackColor { get; set; }
        public string? MaximumTrackColor { get; set; }
        public string? ThumbColor { get; set; }
        public string? ThumbImageSource { get; set; }
        public double? Maximum { get; set; }
        public double? Minimum { get; set; }
        public double? Value { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public Slider Bind(SliderBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum SliderBindings
        {
            Minimum,
            Maximum,
            Value,
            MinimumTrackColor,
            MaximumTrackColor,
            ThumbColor,
            ThumbImageSource,
            ThumbImage,
            DragStartedCommand,
            DragCompletedCommand,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(SliderBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public SliderBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public Slider Listen(SliderEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum SliderEvents
        {
            ValueChanged,
            DragStarted,
            DragCompleted,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(SliderEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public SliderEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.Slider, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class Stepper : View
    {
        public Stepper() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public double? Increment { get; set; }
        public double? Maximum { get; set; }
        public double? Minimum { get; set; }
        public double? Value { get; set; }
        public int? StepperPosition { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public Stepper Bind(StepperBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum StepperBindings
        {
            Maximum,
            Minimum,
            Value,
            Increment,
            StepperPosition,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(StepperBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public StepperBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public Stepper Listen(StepperEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum StepperEvents
        {
            ValueChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(StepperEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public StepperEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.Stepper, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class Switch : View
    {
        public Switch() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public string? OnColor { get; set; }
        public string? ThumbColor { get; set; }
        public bool? IsToggled { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public Switch Bind(SwitchBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum SwitchBindings
        {
            IsToggled,
            OnColor,
            ThumbColor,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(SwitchBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public SwitchBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public Switch Listen(SwitchEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum SwitchEvents
        {
            Toggled,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(SwitchEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public SwitchEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.Switch, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class DatePicker : View
    {
        public DatePicker() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public DateTime? Date { get; set; }
        public string? Format { get; set; }
        public TextTransform? TextTransform { get; set; }
        public DateTime? MaximumDate { get; set; }
        public DateTime? MinimumDate { get; set; }
        public string? TextColor { get; set; }
        public double? CharacterSpacing { get; set; }
        public FontAttributes? FontAttributes { get; set; }
        public string? FontFamily { get; set; }
        public double? FontSize { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public DatePicker Bind(DatePickerBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum DatePickerBindings
        {
            Format,
            Date,
            MinimumDate,
            MaximumDate,
            TextColor,
            CharacterSpacing,
            FontFamily,
            FontSize,
            FontAttributes,
            TextTransform,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(DatePickerBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public DatePickerBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public DatePicker Listen(DatePickerEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum DatePickerEvents
        {
            DateSelected,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(DatePickerEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public DatePickerEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.DatePicker, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class TimePicker : View
    {
        public TimePicker() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public string? Format { get; set; }
        public string? TextColor { get; set; }
        public double? CharacterSpacing { get; set; }
        public FontAttributes? FontAttributes { get; set; }
        public string? FontFamily { get; set; }
        public double? FontSize { get; set; }
        public TextTransform? TextTransform { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public TimePicker Bind(TimePickerBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum TimePickerBindings
        {
            Format,
            TextColor,
            CharacterSpacing,
            Time,
            FontFamily,
            FontSize,
            FontAttributes,
            TextTransform,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(TimePickerBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public TimePickerBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public TimePicker Listen(TimePickerEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum TimePickerEvents
        {
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(TimePickerEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public TimePickerEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.TimePicker, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class Entry : View
    {
        public Entry() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public TextAlignment? HorizontalTextAlignment { get; set; }
        public TextAlignment? VerticalTextAlignment { get; set; }
        public bool? IsPassword { get; set; }
        public FontAttributes? FontAttributes { get; set; }
        public string? FontFamily { get; set; }
        public double? FontSize { get; set; }
        public bool? IsTextPredictionEnabled { get; set; }
        public int? CursorPosition { get; set; }
        public int? SelectionLength { get; set; }
        public int? MaxLength { get; set; }
        public string? Text { get; set; }
        public bool? IsSpellCheckEnabled { get; set; }
        public bool? IsReadOnly { get; set; }
        public string? Placeholder { get; set; }
        public string? PlaceholderColor { get; set; }
        public string? TextColor { get; set; }
        public double? CharacterSpacing { get; set; }
        public TextTransform? TextTransform { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public Entry Bind(EntryBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum EntryBindings
        {
            ReturnType,
            ReturnCommand,
            ReturnCommandParameter,
            Placeholder,
            PlaceholderColor,
            IsPassword,
            Text,
            TextColor,
            CharacterSpacing,
            HorizontalTextAlignment,
            VerticalTextAlignment,
            FontFamily,
            FontSize,
            FontAttributes,
            IsTextPredictionEnabled,
            CursorPosition,
            SelectionLength,
            ClearButtonVisibility,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(EntryBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public EntryBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public Entry Listen(EntryEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum EntryEvents
        {
            Completed,
            TextChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(EntryEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public EntryEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.Entry, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class Editor : View
    {
        public Editor() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public FontAttributes? FontAttributes { get; set; }
        public bool? IsTextPredictionEnabled { get; set; }
        public string? FontFamily { get; set; }
        public double? FontSize { get; set; }
        public int? MaxLength { get; set; }
        public string? Text { get; set; }
        public bool? IsSpellCheckEnabled { get; set; }
        public bool? IsReadOnly { get; set; }
        public string? Placeholder { get; set; }
        public string? PlaceholderColor { get; set; }
        public string? TextColor { get; set; }
        public double? CharacterSpacing { get; set; }
        public TextTransform? TextTransform { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public Editor Bind(EditorBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum EditorBindings
        {
            Text,
            FontFamily,
            FontSize,
            FontAttributes,
            TextColor,
            CharacterSpacing,
            Placeholder,
            PlaceholderColor,
            IsTextPredictionEnabled,
            AutoSize,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(EditorBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public EditorBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public Editor Listen(EditorEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum EditorEvents
        {
            Completed,
            TextChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(EditorEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public EditorEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.Editor, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class ActivityIndicator : View
    {
        public ActivityIndicator() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public string? Color { get; set; }
        public bool? IsRunning { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public ActivityIndicator Bind(ActivityIndicatorBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum ActivityIndicatorBindings
        {
            IsRunning,
            Color,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(ActivityIndicatorBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ActivityIndicatorBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public ActivityIndicator Listen(ActivityIndicatorEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum ActivityIndicatorEvents
        {
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(ActivityIndicatorEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ActivityIndicatorEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.ActivityIndicator, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class ProgressBar : View
    {
        public ProgressBar() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public string? ProgressColor { get; set; }
        public double? Progress { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public ProgressBar Bind(ProgressBarBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum ProgressBarBindings
        {
            ProgressColor,
            Progress,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(ProgressBarBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ProgressBarBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public ProgressBar Listen(ProgressBarEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum ProgressBarEvents
        {
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(ProgressBarEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ProgressBarEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.ProgressBar, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class CarouselView : View
    {
        public CarouselView() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public Thickness? PeekAreaInsets { get; set; }
        public bool? IsBounceEnabled { get; set; }
        public bool? IsSwipeEnabled { get; set; }
        public bool? IsScrollAnimated { get; set; }
        public int? Position { get; set; }
        public bool? IsScrolling { get; set; }
        public View? EmptyViewTemplate { get; set; }
        public IEnumerable? ItemsSource { get; set; }
        public int? RemainingItemsThreshold { get; set; }
        public View? ItemTemplate { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public CarouselView Bind(CarouselViewBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum CarouselViewBindings
        {
            PeekAreaInsets,
            VisibleViews,
            IsDragging,
            IsBounceEnabled,
            IsSwipeEnabled,
            IsScrollAnimated,
            CurrentItem,
            CurrentItemChangedCommand,
            CurrentItemChangedCommandParameter,
            Position,
            PositionChangedCommand,
            PositionChangedCommandParameter,
            ItemsLayout,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(CarouselViewBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public CarouselViewBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public CarouselView Listen(CarouselViewEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum CarouselViewEvents
        {
            CurrentItemChanged,
            PositionChanged,
            ScrollToRequested,
            Scrolled,
            RemainingItemsThresholdReached,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(CarouselViewEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public CarouselViewEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.CarouselView, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class CollectionView : View
    {
        public CollectionView() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public bool? IsGrouped { get; set; }
        public View? GroupHeaderTemplate { get; set; }
        public View? GroupFooterTemplate { get; set; }
        public View? HeaderTemplate { get; set; }
        public View? FooterTemplate { get; set; }
        public View? EmptyViewTemplate { get; set; }
        public IEnumerable? ItemsSource { get; set; }
        public int? RemainingItemsThreshold { get; set; }
        public View? ItemTemplate { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public CollectionView Bind(CollectionViewBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum CollectionViewBindings
        {
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(CollectionViewBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public CollectionViewBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public CollectionView Listen(CollectionViewEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum CollectionViewEvents
        {
            SelectionChanged,
            ScrollToRequested,
            Scrolled,
            RemainingItemsThresholdReached,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(CollectionViewEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public CollectionViewEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.CollectionView, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class IndicatorView : View
    {
        public IndicatorView() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public int? Position { get; set; }
        public int? Count { get; set; }
        public int? MaximumVisible { get; set; }
        public View? IndicatorTemplate { get; set; }
        public bool? HideSingle { get; set; }
        public string? IndicatorColor { get; set; }
        public string? SelectedIndicatorColor { get; set; }
        public double? IndicatorSize { get; set; }
        public IEnumerable? ItemsSource { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public IndicatorView Bind(IndicatorViewBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum IndicatorViewBindings
        {
            IndicatorsShape,
            Position,
            Count,
            MaximumVisible,
            IndicatorTemplate,
            HideSingle,
            IndicatorColor,
            SelectedIndicatorColor,
            IndicatorSize,
            ItemsSource,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(IndicatorViewBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public IndicatorViewBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public IndicatorView Listen(IndicatorViewEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum IndicatorViewEvents
        {
            LayoutChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(IndicatorViewEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public IndicatorViewEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.IndicatorView, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class ListView : View
    {
        public ListView() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public View? FooterTemplate { get; set; }
        public View? GroupHeaderTemplate { get; set; }
        public bool? HasUnevenRows { get; set; }
        public View? HeaderTemplate { get; set; }
        public bool? IsGroupingEnabled { get; set; }
        public bool? IsPullToRefreshEnabled { get; set; }
        public bool? IsRefreshing { get; set; }
        public int? RowHeight { get; set; }
        public string? SeparatorColor { get; set; }
        public string? RefreshControlColor { get; set; }
        public bool? RefreshAllowed { get; set; }
        public IEnumerable? ItemsSource { get; set; }
        public View? ItemTemplate { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public ListView Bind(ListViewBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum ListViewBindings
        {
            IsPullToRefreshEnabled,
            IsRefreshing,
            RefreshCommand,
            Header,
            HeaderTemplate,
            Footer,
            FooterTemplate,
            SelectedItem,
            SelectionMode,
            HasUnevenRows,
            RowHeight,
            GroupHeaderTemplate,
            IsGroupingEnabled,
            SeparatorVisibility,
            SeparatorColor,
            RefreshControlColor,
            HorizontalScrollBarVisibility,
            VerticalScrollBarVisibility,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(ListViewBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ListViewBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public ListView Listen(ListViewEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum ListViewEvents
        {
            ItemAppearing,
            ItemDisappearing,
            ItemSelected,
            ItemTapped,
            Scrolled,
            Refreshing,
            ScrollToRequested,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(ListViewEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public ListViewEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.ListView, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class Picker : View
    {
        public Picker() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public FontAttributes? FontAttributes { get; set; }
        public string? FontFamily { get; set; }
        public double? FontSize { get; set; }
        public TextTransform? TextTransform { get; set; }
        public int? SelectedIndex { get; set; }
        public string? TextColor { get; set; }
        public double? CharacterSpacing { get; set; }
        public string? Title { get; set; }
        public string? TitleColor { get; set; }
        public TextAlignment? HorizontalTextAlignment { get; set; }
        public TextAlignment? VerticalTextAlignment { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public Picker Bind(PickerBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum PickerBindings
        {
            TextColor,
            CharacterSpacing,
            Title,
            TitleColor,
            SelectedIndex,
            ItemsSource,
            SelectedItem,
            FontFamily,
            FontSize,
            FontAttributes,
            HorizontalTextAlignment,
            VerticalTextAlignment,
            TextTransform,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(PickerBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public PickerBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public Picker Listen(PickerEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum PickerEvents
        {
            SelectedIndexChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(PickerEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public PickerEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.Picker, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }


    public class TableView : View
    {
        public TableView() { ClassType = this.GetType().AssemblyQualifiedName; }
        public string ClassType { get; set; }
        public bool? HasUnevenRows { get; set; }
        public int? RowHeight { get; set; }
        public List<Binding> Binders { get; set; } = new List<Binding>();
        public TableView Bind(TableViewBindings type, string property) { Binders.Add(new Binding(type, property)); return this; }
        public enum TableViewBindings
        {
            RowHeight,
            HasUnevenRows,
            VerticalOptions,
            HorizontalOptions,
            Margin,
            Navigation,
            Style,
            InputTransparent,
            IsEnabled,
            X,
            Y,
            AnchorX,
            AnchorY,
            TranslationX,
            TranslationY,
            Width,
            Height,
            Rotation,
            RotationX,
            RotationY,
            Scale,
            ScaleX,
            ScaleY,
            Clip,
            Visual,
            IsVisible,
            Opacity,
            BackgroundColor,
            Background,
            Behaviors,
            Triggers,
            WidthRequest,
            HeightRequest,
            MinimumWidthRequest,
            MinimumHeightRequest,
            IsFocused,
            FlowDirection,
            TabIndex,
            IsTabStop
        }
        public class Binding : UIBinding
        {
            public Binding() { }
            public Binding(TableViewBindings type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public TableViewBindings Type { get; set; }

        }

        public List<EventListener> Events { get; set; } = new List<EventListener>();
        public TableView Listen(TableViewEvents type, string property) { Events.Add(new EventListener(type, property)); return this; }
        public enum TableViewEvents
        {
            ModelChanged,
            ChildrenReordered,
            Focused,
            MeasureInvalidated,
            SizeChanged,
            Unfocused,
            BatchCommitted,
            FocusChangeRequested,
            ChildAdded,
            ChildRemoved,
            DescendantAdded,
            DescendantRemoved,
            PlatformSet,
            PropertyChanged,
            PropertyChanging,
            BindingContextChanged
        }
        public class EventListener : UIEvent
        {
            public EventListener() { }
            public EventListener(TableViewEvents type, string propertyName)
            {
                PropertyName = propertyName;
                Type = type;
            }
            public TableViewEvents Type { get; set; }

        }

        public override Type ActualType() { return Type.GetType("Xamarin.Forms.TableView, Xamarin.Forms.Core, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null"); }
        public override object GetView() { return MobileAbstractionLogic.GetControlFromViewModel(this); }
    }
}*/
