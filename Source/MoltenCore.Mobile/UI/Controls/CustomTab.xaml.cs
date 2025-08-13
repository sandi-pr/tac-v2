using Sharpnado.Tabs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MoltenCore.Mobile.UI.Controls
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CustomTab : TabTextItem
    {
        public static readonly BindableProperty UnderlineAllTabProperty = BindableProperty.Create(
    nameof(UnderlineAllTab),
    typeof(bool),
    typeof(TabTextItem),
    true);

        public static readonly BindableProperty UnderlineHeightProperty = BindableProperty.Create(
            nameof(UnderlineHeight),
            typeof(double),
            typeof(TabTextItem),
            3d);


        public CustomTab()
        {
            InitializeComponent();

            LabelSize = 14;
            InnerLabel.PropertyChanged += InnerLabelPropertyChanged;
            IconLabel.PropertyChanged += InnerLabelPropertyChanged;
            Cont.PropertyChanged += InnerLabelPropertyChanged;
        }

        public string icon { get; set; }
        public string Icon
        {
            get { return icon; }
            set { icon = value; OnPropertyChanged(nameof(Icon)); }
        }

        public bool UnderlineAllTab
        {
            get => (bool)GetValue(UnderlineAllTabProperty);
            set => SetValue(UnderlineAllTabProperty, value);
        }

        public double UnderlineHeight
        {
            get => (double)GetValue(UnderlineHeightProperty);
            set => SetValue(UnderlineHeightProperty, value);
        }

        protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            base.OnPropertyChanged(propertyName);

            switch (propertyName)
            {
                case nameof(Margin):
                    UpdateMargin();
                    break;

                case nameof(Padding):
                    UpdatePadding();
                    break;

                case nameof(UnderlineAllTab):
                    UpdateUnderlineAllTab();
                    break;

                case nameof(UnselectedLabelColor):
                case nameof(SelectedTabColor):
                case nameof(IsSelected):
                    UpdateColors();
                    break;
            }
        }

        protected override void OnBadgeChanged(BadgeView oldBadge)
        {
            if (oldBadge != null)
            {
                Cont.Children.Remove(Badge);
                return;
            }
            Badge.HorizontalOptions = LayoutOptions.End;
            Badge.Padding = new Thickness(0, 0, 0, 0);
            Badge.Margin = new Thickness(0, 0, 0, 0);
            Cont.Children.Add(Badge);
        }

        private void InnerLabelPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Width) && Cont.Width > 1)
            {
                Underline.WidthRequest = !UnderlineAllTab ? Cont.Width : Width;
            }
        }

        private void UpdateUnderlineAllTab()
        {
            Underline.Margin = UnderlineAllTab
                ? new Thickness(-Margin.Left - Padding.Left, 0, -Margin.Right - Padding.Right, 0)
                : new Thickness(0);
        }

        private void UpdatePadding()
        {
            Underline.Margin = UnderlineAllTab
                ? new Thickness(Underline.Margin.Left - Padding.Left, 0, Underline.Margin.Right - Padding.Right, 0)
                : new Thickness(0);
        }

        private void UpdateMargin()
        {
            Underline.Margin = UnderlineAllTab
                ? new Thickness(Underline.Margin.Left - Margin.Left, 0, Underline.Margin.Right - Margin.Right, 0)
                : new Thickness(0);
        }

        private void UpdateColors()
        {
            InnerLabel.TextColor = IsSelected ? SelectedTabColor : UnselectedLabelColor;
            IconLabel.TextColor = IsSelected ? SelectedTabColor : UnselectedLabelColor;
            Underline.Color = SelectedTabColor;
        }
    }
}