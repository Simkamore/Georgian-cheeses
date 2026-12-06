using Грузинский_сыры.Helpers;

namespace Грузинский_сыры.Models
{
    public class DishImage : ViewModelBase
    {
        public string FilePath { get; set; } = "";
        public string FileName { get; set; } = "";

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(); }
        }
    }
}