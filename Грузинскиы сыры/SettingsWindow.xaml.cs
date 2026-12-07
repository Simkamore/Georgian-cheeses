using System.Windows;
using Грузинский_сыры.ViewModels;

namespace Грузинский_сыры
{
    public partial class SettingsWindow : Window
    {
        private readonly MainViewModel _viewModel;

        public SettingsWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
        }

        private void ClearTiers_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Переместить все изображения из тиров обратно в пул?",
                "Очистить тиры",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;
            _viewModel.ClearTiers();
        }

        private void ClearAll_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Удалить все изображения безвозвратно?",
                "Очистить всё",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;
            _viewModel.ClearAll();
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Сбросить тиры до стандартных (S, A, B, C, D)?\n\n" +
                "Изображения из тиров вернутся в пул. Изменённые названия и цвета тиров будут потеряны.",
                "Сброс до стандартных тиров",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;
            _viewModel.ResetToDefault();
            Close();
        }
    }
}