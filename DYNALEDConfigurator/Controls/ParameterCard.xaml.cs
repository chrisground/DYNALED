using System.Windows;
using System.Windows.Controls;

namespace DYNALEDConfigurator.Controls
{
    public partial class ParameterCard : UserControl
    {
        public ParameterCard()
        {
            InitializeComponent();

            Slider.ValueChanged += Slider_ValueChanged;

            UpdateUI();
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            Value = (int)Slider.Value;
        }

        private void UpdateUI()
        {
            if (TitleText == null)
                return;

            TitleText.Text = Title;

            Slider.Minimum = Minimum;

            Slider.Maximum = Maximum;

            Slider.Value = Value;

            ValueText.Text = Value.ToString();
        }

        //==================================================
        // TITLE
        //==================================================

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(
                nameof(Title),
                typeof(string),
                typeof(ParameterCard),
                new PropertyMetadata("Parameter", OnPropertyChanged));

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        //==================================================
        // VALUE
        //==================================================

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                nameof(Value),
                typeof(int),
                typeof(ParameterCard),
                new PropertyMetadata(0, OnPropertyChanged));

        public int Value
        {
            get => (int)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        //==================================================
        // MINIMUM
        //==================================================

        public static readonly DependencyProperty MinimumProperty =
            DependencyProperty.Register(
                nameof(Minimum),
                typeof(int),
                typeof(ParameterCard),
                new PropertyMetadata(0, OnPropertyChanged));

        public int Minimum
        {
            get => (int)GetValue(MinimumProperty);
            set => SetValue(MinimumProperty, value);
        }

        //==================================================
        // MAXIMUM
        //==================================================

        public static readonly DependencyProperty MaximumProperty =
            DependencyProperty.Register(
                nameof(Maximum),
                typeof(int),
                typeof(ParameterCard),
                new PropertyMetadata(255, OnPropertyChanged));

        public int Maximum
        {
            get => (int)GetValue(MaximumProperty);
            set => SetValue(MaximumProperty, value);
        }

        //==================================================

        private static void OnPropertyChanged(
            DependencyObject d,
            DependencyPropertyChangedEventArgs e)
        {
            if (d is ParameterCard card)
            {
                card.UpdateUI();
            }
        }
    }
}