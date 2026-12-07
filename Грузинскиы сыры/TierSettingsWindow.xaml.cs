using System.Windows;
using Microsoft.Win32;
using Грузинский_сыры.Models;

namespace Грузинский_сыры
{
    public partial class TierSettingsWindow : Window
    {
        private readonly Tier _tier;

        public TierSettingsWindow(Tier tier)
        {
            InitializeComponent();
            _tier = tier;
            DataContext = tier;
        }

        private void PickSound_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Title = "Выберите звуки (можно несколько)",
                Filter = "Аудио|*.wav;*.mp3;*.wma|Все файлы|*.*",
                Multiselect = true
            };
            if (dlg.ShowDialog() == true)
                _tier.SetSoundPaths(dlg.FileNames);
        }

        private void ClearSound_Click(object sender, RoutedEventArgs e)
            => _tier.SetSoundPaths(System.Array.Empty<string>());

        private void PickFlash_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Title = "Выберите картинки для вспышки (можно несколько)",
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Все файлы|*.*",
                Multiselect = true
            };
            if (dlg.ShowDialog() == true)
                _tier.SetFlashImagePaths(dlg.FileNames);
        }

        private void ClearFlash_Click(object sender, RoutedEventArgs e)
            => _tier.SetFlashImagePaths(System.Array.Empty<string>());

        private void Close_Click(object sender, RoutedEventArgs e)
            => Close();
    }
}