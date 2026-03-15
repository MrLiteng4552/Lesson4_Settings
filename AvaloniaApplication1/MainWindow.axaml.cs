using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;

namespace AvaloniaApplication1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ToggleTheme_Click(object? sender, RoutedEventArgs e)
        {
            if (Application.Current is null) return;

            var current = Application.Current.RequestedThemeVariant;
            Application.Current.RequestedThemeVariant =
                current == ThemeVariant.Dark ? ThemeVariant.Light : ThemeVariant.Dark;
        }
    }
}
