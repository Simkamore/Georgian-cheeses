using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Грузинский_сыры.Helpers;
using Грузинский_сыры.Interfaces;
using Грузинский_сыры.Models;
using Грузинский_сыры.Services;

namespace Грузинский_сыры.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly ISaveList<TierListDto> _saver;
        private readonly string _savePath = "tierlist_save.json";

        public event EventHandler<ImageMovedEventArgs>? ImageMoved;
        public event EventHandler<TierEffectEventArgs>? EffectTriggered;

        public ObservableCollection<DishImage> Pool { get; } = new();
        public ObservableCollection<Tier> Tiers { get; } = new();

        public int TotalImages => Pool.Count + Tiers.Sum(t => t.Items.Count);

        public ObservableCollection<Brush> AvailableColors { get; } = new()
        {
            new SolidColorBrush(Color.FromRgb(255, 200, 200)),
            new SolidColorBrush(Color.FromRgb(255, 220, 180)),
            new SolidColorBrush(Color.FromRgb(255, 245, 180)),
            new SolidColorBrush(Color.FromRgb(200, 240, 200)),
            new SolidColorBrush(Color.FromRgb(200, 220, 255)),
            new SolidColorBrush(Color.FromRgb(200, 200, 200))
        };

        public ICommand AddTierCommand { get; }
        public ICommand DeleteTierCommand { get; }

        public MainViewModel()
        {
            _saver = new JsonSaver();
            AddTierCommand = new RelayCommand(_ => AddTier());
            DeleteTierCommand = new RelayCommand(DeleteTier);
            LoadData();
        }

        private void AddTier()
        {
            var newTier = new Tier { Label = "New", Color = new SolidColorBrush(Colors.LightGray) };
            Tiers.Add(newTier);
            UpdateTierLayout();
        }

        private void DeleteTier(object? param)
        {
            if (param is not Tier tier) return;

            foreach (var img in tier.Items.ToList())
            {
                tier.Items.Remove(img);
                Pool.Add(img);
            }

            Tiers.Remove(tier);
            UpdateTierLayout();
            OnPropertyChanged(nameof(TotalImages));
        }

        public void UpdateTierLayout()
        {
            for (int i = 0; i < Tiers.Count; i++)
            {
                bool isFirst = (i == 0);
                bool isLast = (i == Tiers.Count - 1);
                Tiers[i].CornerRadius = new CornerRadius(
                    isFirst ? 9 : 0, isFirst ? 9 : 0,
                    isLast ? 9 : 0, isLast ? 9 : 0);
                Tiers[i].BorderThickness = isLast
                    ? new System.Windows.Thickness(0)
                    : new System.Windows.Thickness(0, 0, 0, 1);
            }
        }

        public void ResetToDefault()
        {
            foreach (var img in Tiers.SelectMany(t => t.Items).ToList())
            {
                RemoveFromAll(img);
                Pool.Add(img);
            }

            Tiers.Clear();
            Tiers.Add(new Tier { Label = "S", Color = new SolidColorBrush(Color.FromRgb(255, 200, 200)) });
            Tiers.Add(new Tier { Label = "A", Color = new SolidColorBrush(Color.FromRgb(255, 220, 180)) });
            Tiers.Add(new Tier { Label = "B", Color = new SolidColorBrush(Color.FromRgb(255, 245, 180)) });
            Tiers.Add(new Tier { Label = "C", Color = new SolidColorBrush(Color.FromRgb(200, 240, 200)) });
            Tiers.Add(new Tier { Label = "D", Color = new SolidColorBrush(Color.FromRgb(200, 220, 255)) });

            UpdateTierLayout();
            OnPropertyChanged(nameof(TotalImages));
        }

        public void SaveData()
        {
            var dto = new TierListDto();
            foreach (var img in Pool) dto.PoolPaths.Add(img.FilePath);

            foreach (var tier in Tiers)
            {
                dto.Tiers.Add(new TierDto
                {
                    Label = tier.Label,
                    ColorHex = tier.Color.ToString(),
                    SoundPaths = tier.GetSoundPaths().ToList(),
                    FlashImagePaths = tier.GetFlashImagePaths().ToList(),
                    UseDroppedImageAsFlash = tier.UseDroppedImageAsFlash,
                    ImagePaths = tier.Items.Select(i => i.FilePath).ToList()
                });
            }

            _saver.Save(dto, _savePath);
        }

        private void LoadData()
        {
            var dto = _saver.Load(_savePath);

            if (dto.Tiers.Count == 0)
            {
                Tiers.Add(new Tier { Label = "S", Color = new SolidColorBrush(Color.FromRgb(255, 200, 200)) });
                Tiers.Add(new Tier { Label = "A", Color = new SolidColorBrush(Color.FromRgb(255, 220, 180)) });
                Tiers.Add(new Tier { Label = "B", Color = new SolidColorBrush(Color.FromRgb(255, 245, 180)) });
                Tiers.Add(new Tier { Label = "C", Color = new SolidColorBrush(Color.FromRgb(200, 240, 200)) });
                Tiers.Add(new Tier { Label = "D", Color = new SolidColorBrush(Color.FromRgb(200, 220, 255)) });
            }
            else
            {
                foreach (var t in dto.Tiers)
                {
                    var tier = new Tier
                    {
                        Label = t.Label,
                        Color = ParseColor(t.ColorHex, Brushes.LightGray)
                    };

                    var sounds = t.SoundPaths?.Where(p => !string.IsNullOrWhiteSpace(p)).ToList()
                                 ?? new List<string>();
                    if (sounds.Count == 0 && !string.IsNullOrWhiteSpace(t.SoundPath))
                        sounds.Add(t.SoundPath);
                    if (sounds.Count > 0) tier.SetSoundPaths(sounds);

                    var flashes = t.FlashImagePaths?.Where(p => !string.IsNullOrWhiteSpace(p)).ToList()
                                  ?? new List<string>();
                    if (flashes.Count == 0 && !string.IsNullOrWhiteSpace(t.FlashImagePath))
                        flashes.Add(t.FlashImagePath);
                    if (flashes.Count > 0) tier.SetFlashImagePaths(flashes);

                    if (t.UseDroppedImageAsFlash) tier.UseDroppedImageAsFlash = true;

                    foreach (var path in t.ImagePaths)
                        if (File.Exists(path)) tier.Items.Add(CreateDishImage(path));

                    Tiers.Add(tier);
                }
            }

            foreach (var path in dto.PoolPaths)
                if (File.Exists(path)) Pool.Add(CreateDishImage(path));

            UpdateTierLayout();
            OnPropertyChanged(nameof(TotalImages));
        }

        private static Brush ParseColor(string? hex, Brush fallback)
        {
            if (string.IsNullOrWhiteSpace(hex)) return fallback;
            try
            {
                return new BrushConverter().ConvertFromString(hex) as Brush ?? fallback;
            }
            catch { return fallback; }
        }

        public int LoadFiles(IEnumerable<string> paths)
        {
            int added = 0;
            foreach (var p in paths)
            {
                if (!File.Exists(p)) continue;
                Pool.Add(CreateDishImage(p));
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
            ImageMoved?.Invoke(this, new ImageMovedEventArgs(img, tier.Label));

            var sound = tier.Effects.OfType<SoundEffect>().FirstOrDefault();
            if (sound != null && sound.SoundPaths.Count > 0)
                EffectTriggered?.Invoke(this, new TierEffectEventArgs(sound, img));

            if (tier.UseDroppedImageAsFlash)
            {
                var dropped = tier.Effects.OfType<DroppedImageFlashEffect>().FirstOrDefault();
                if (dropped != null)
                    EffectTriggered?.Invoke(this, new TierEffectEventArgs(dropped, img));
            }
            else
            {
                var flash = tier.Effects.OfType<FlashEffect>().FirstOrDefault();
                if (flash != null && flash.ImagePaths.Count > 0)
                    EffectTriggered?.Invoke(this, new TierEffectEventArgs(flash, img));
            }
        }

        public void MoveImageToPool(DishImage img)
        {
            if (Pool.Contains(img)) return;
            RemoveFromAll(img);
            Pool.Add(img);
            ImageMoved?.Invoke(this, new ImageMovedEventArgs(img, "Pool"));
        }

        public void RemoveImage(DishImage img)
        {
            RemoveFromAll(img);
            OnPropertyChanged(nameof(TotalImages));
        }

        public void ClearTiers()
        {
            foreach (var img in Tiers.SelectMany(t => t.Items).ToList())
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

        private DishImage CreateDishImage(string path) => new DishImage
        {
            FilePath = path,
            FileName = Path.GetFileName(path),
            Image = LoadBitmap(path)
        };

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
            catch { return null; }
        }
    }
}