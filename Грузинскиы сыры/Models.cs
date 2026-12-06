using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using Грузинский_сыры.Helpers;

namespace Грузинский_сыры.Models
{
    public class Tier : ViewModelBase
    {
        public string Label { get; set; } = "";
        public Brush Color { get; set; } = Brushes.White;
        public ObservableCollection<DishImage> Items { get; } = new();

        private CornerRadius _cornerRadius = new CornerRadius(0);
        public CornerRadius CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = value; OnPropertyChanged(); }
        }

        private Thickness _borderThickness = new Thickness(0, 0, 0, 1);
        public Thickness BorderThickness
        {
            get => _borderThickness;
            set { _borderThickness = value; OnPropertyChanged(); }
        }
    }
}