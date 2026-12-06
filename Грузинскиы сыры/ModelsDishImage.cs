using System.Windows.Media.Imaging;
using Грузинский_сыры.Helpers;

namespace Грузинский_сыры.Models
{
    public class DishImage : ViewModelBase
    {
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;

        public BitmapImage? Image { get; set; }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(); }
        }
    }
}