using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfControlsAndStyles
{
    public partial class MainWindow : Window
    {
        private int _engineState = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        
        private void ChkEngine_Click(object sender, RoutedEventArgs e)
        {
            
            _engineState = (_engineState + 1) % 3;

            switch (_engineState)
            {
                case 0:
                    ChkEngine.Content = "Engine Off";
                    ChkEngine.IsChecked = false;

                    ChkAudio.IsEnabled = false;
                    ChkWipers.IsEnabled = false;
                    ChkAC.IsEnabled = false;

                    ChkAudio.IsChecked = false;
                    ChkWipers.IsChecked = false;
                    ChkAC.IsChecked = false;
                    break;

                case 1: 
                    ChkEngine.Content = "Engine On";
                    ChkEngine.IsChecked = true;

                    ChkAudio.IsEnabled = true;
                    ChkWipers.IsEnabled = true;
                    ChkAC.IsEnabled = true;

                    ChkAudio.IsChecked = true;
                    ChkWipers.IsChecked = true;
                    ChkAC.IsChecked = true;
                    break;

                case 2: 
                    ChkEngine.Content = "Ignition";
                    ChkEngine.IsChecked = null; 

                    ChkAudio.IsEnabled = true;
                    ChkWipers.IsEnabled = true;
                    ChkAC.IsEnabled = false;

                    ChkAudio.IsChecked = true;
                    ChkWipers.IsChecked = true;
                    ChkAC.IsChecked = false;
                    break;
            }
        }

        private void ColorRadio_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rdo && rdo.Content is string colorName)
            {
                try
                {
                    var brush = (SolidColorBrush)new BrushConverter()
                        .ConvertFromString(colorName);

                    ColorPreview.Background = brush;
                    ColorPreviewText.Text = colorName;
                    ColorPreviewText.Foreground = Brushes.White;
                }
                catch
                {
                    ColorPreview.Background = Brushes.Transparent;
                    ColorPreviewText.Text = "Preview";
                    ColorPreviewText.Foreground = Brushes.Black;
                }
            }
        }
    }
}
