using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Грузинский_сыры.Helpers;
using Грузинский_сыры.Models;

namespace Грузинский_сыры.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public ObservableCollection<DishImage> Pool { get; } = new();
        public ObservableCollection<Tier> Tiers { get; } = new();

        public int TotalImages => Pool.Count + Tiers.Sum(t => t.Items.Count);

        public MainViewModel()
        {
            Tiers.Add(new Tier { Label = "S", Color = new SolidColorBrush(Color.FromRgb(255, 200, 200)) });
            Tiers.Add(new Tier { Label = "A", Color = new SolidColorBrush(Color.FromRgb(255, 220, 180)) });
            Tiers.Add(new Tier { Label = "B", Color = new SolidColorBrush(Color.FromRgb(255, 245, 180)) });
            Tiers.Add(new Tier { Label = "C", Color = new SolidColorBrush(Color.FromRgb(200, 240, 200)) });
            Tiers.Add(new Tier { Label = "D", Color = new SolidColorBrush(Color.FromRgb(200, 220, 255)) });

            UpdateTierLayout();
        }

        public void UpdateTierLayout()
        {
            for (int i = 0; i < Tiers.Count; i++)
            {
                bool isFirst = (i == 0);
                bool isLast = (i == Tiers.Count - 1);

                Tiers[i].CornerRadius = new CornerRadius(
                    isFirst ? 9 : 0,
                    isFirst ? 9 : 0,
                    isLast ? 9 : 0,
                    isLast ? 9 : 0);

                Tiers[i].BorderThickness = isLast
                    ? new Thickness(0)
                    : new Thickness(0, 0, 0, 1);
            }
        }

        public int LoadFiles(IEnumerable<string> paths)
        {
            int added = 0;
            foreach (var p in paths)
            {
                if (!File.Exists(p)) continue;

                var img = new DishImage
                {
                    FilePath = p,
                    FileName = Path.GetFileName(p),
                    Image = LoadBitmap(p)
                };
                Pool.Add(img);
                added++;
            }
            OnPropertyChanged(nameof(TotalImages));
            return added;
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

        public void RemoveImage(DishImage img)
        {
            RemoveFromAll(img);
            OnPropertyChanged(nameof(TotalImages));
        }

        public void ClearTiers()
        {
            var inTiers = Tiers.SelectMany(t => t.Items).ToList();
            foreach (var img in inTiers)
            {
                RemoveFromAll(img);
                Pool.Add(img);
            }
        }

        public void ClearAll()
        {
            Pool.Clear();
            foreach (var t in Tiers) t.Items.Clear();
            OnPropertyChanged(nameof(TotalImages));
        }

        private void RemoveFromAll(DishImage img)
        {
            Pool.Remove(img);
            foreach (var t in Tiers) t.Items.Remove(img);
        }

        private static BitmapImage? LoadBitmap(string path)
        {
            try
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.UriSource = new Uri(path, UriKind.Absolute);
                bmp.EndInit();
                bmp.Freeze();
                return bmp;
            }
            catch
            {
                return null;
            }
        }
    }
}