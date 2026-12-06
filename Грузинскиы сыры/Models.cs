using System.Collections.ObjectModel;
using System.Windows.Media;
using Грузинский_сыры.Helpers;

namespace Грузинский_сыры.Models
{
    public class Tier : ViewModelBase
    {
        public string Label { get; set; } = "";
        public Brush Color { get; set; } = Brushes.White;
        public ObservableCollection<DishImage> Items { get; } = new();
    }
}