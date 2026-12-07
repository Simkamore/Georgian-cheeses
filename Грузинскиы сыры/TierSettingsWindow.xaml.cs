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
                Title = "Выберите звук",
                Filter = "Аудио|*.wav;*.mp3;*.wma|Все файлы|*.*"
            };
            if (dlg.ShowDialog() == true)
                _tier.SoundPath = dlg.FileName;
        }

        private void ClearSound_Click(object sender, RoutedEventArgs e)
            => _tier.SoundPath = "";

        private void PickFlash_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Title = "Выберите картинку для вспышки",
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Все файлы|*.*"
            };
            if (dlg.ShowDialog() == true)
                _tier.FlashImagePath = dlg.FileName;
        }

        private void ClearFlash_Click(object sender, RoutedEventArgs e)
            => _tier.FlashImagePath = "";

        private void Close_Click(object sender, RoutedEventArgs e)
            => Close();
    }
}