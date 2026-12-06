using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows.Media;
using Грузинский_сыры.Helpers;
using Грузинский_сыры.Models;

namespace Грузинский_сыры.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public ObservableCollection<DishImage> Pool { get; } = new();
        public ObservableCollection<Tier> Tiers { get; } = new();

        private static readonly string[] ImageExtensions =
            { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

        public MainViewModel()
        {
            Tiers.Add(new Tier { Label = "S", Color = new SolidColorBrush(Color.FromRgb(255, 200, 200)) });
            Tiers.Add(new Tier { Label = "A", Color = new SolidColorBrush(Color.FromRgb(255, 220, 180)) });
            Tiers.Add(new Tier { Label = "B", Color = new SolidColorBrush(Color.FromRgb(255, 245, 180)) });
            Tiers.Add(new Tier { Label = "C", Color = new SolidColorBrush(Color.FromRgb(200, 240, 200)) });
            Tiers.Add(new Tier { Label = "D", Color = new SolidColorBrush(Color.FromRgb(200, 220, 255)) });
        }

        public int LoadFolder(string path)
        {
            var files = Directory.GetFiles(path)
                .Where(f => ImageExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .OrderBy(f => f)
                .ToList();

            Pool.Clear();
            foreach (var f in files)
                Pool.Add(new DishImage { FilePath = f, FileName = Path.GetFileName(f) });

            return files.Count;
        }

        public void MoveImageToTier(DishImage img, Tier tier)
        {
            if (tier.Items.Contains(img)) return;
            RemoveFromAll(img);
            tier.Items.Add(img);
        }

        public void MoveImageToPool(DishImage img)
        {
            if (Pool.Contains(img)) return;
            RemoveFromAll(img);
            Pool.Add(img);
        }

        private void RemoveFromAll(DishImage img)
        {
            Pool.Remove(img);
            foreach (var t in Tiers) t.Items.Remove(img);
        }
    }
}