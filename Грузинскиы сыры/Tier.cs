using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Грузинский_сыры.Helpers;

namespace Грузинский_сыры.Models
{
    public class Tier : ViewModelBase
    {
        private string _label = "";
        public string Label
        {
            get => _label;
            set { _label = value; OnPropertyChanged(); }
        }

        private Brush _color = Brushes.White;
        public Brush Color
        {
            get => _color;
            set { _color = value; OnPropertyChanged(); }
        }

        public ObservableCollection<DishImage> Items { get; } = new();

        public ObservableCollection<TierEffect> Effects { get; } = new();

        public string SoundPath
        {
            get => Effects.OfType<SoundEffect>().FirstOrDefault()?.SoundPath ?? "";
            set
            {
                var existing = Effects.OfType<SoundEffect>().FirstOrDefault();
                if (string.IsNullOrEmpty(value))
                {
                    if (existing != null) Effects.Remove(existing);
                }
                else
                {
                    if (existing == null)
                    {
                        existing = new SoundEffect();
                        Effects.Add(existing);
                    }
                    existing.SoundPath = value;
                }
                OnPropertyChanged();
            }
        }

        public string FlashImagePath
        {
            get => Effects.OfType<FlashEffect>().FirstOrDefault()?.ImagePath ?? "";
            set
            {
                var existing = Effects.OfType<FlashEffect>().FirstOrDefault();
                if (string.IsNullOrEmpty(value))
                {
                    if (existing != null) Effects.Remove(existing);
                }
                else
                {
                    if (existing == null)
                    {
                        existing = new FlashEffect();
                        Effects.Add(existing);
                    }
                    existing.ImagePath = value;
                }
                OnPropertyChanged();
            }
        }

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