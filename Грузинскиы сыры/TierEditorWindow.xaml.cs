using System.Windows;
using Грузинский_сыры.Models;
using Грузинский_сыры.ViewModels;

namespace Грузинский_сыры
{
    public partial class TierEditorWindow : Window
    {
        public TierEditorWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private void EditTierSettings_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement fe && fe.Tag is Tier tier)
            {
                var wnd = new TierSettingsWindow(tier) { Owner = this };
                wnd.ShowDialog();
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
            => Close();
    }
}