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

            var imagesToReturn = tier.Items.ToList();
            foreach (var img in imagesToReturn)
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
                Tiers[i].CornerRadius = new CornerRadius(isFirst ? 9 : 0, isFirst ? 9 : 0, isLast ? 9 : 0, isLast ? 9 : 0);
                Tiers[i].BorderThickness = isLast ? new Thickness(0) : new Thickness(0, 0, 0, 1);
            }
        }

        // Сброс до стандартных тиров S/A/B/C/D. Картинки из тиров возвращаются в пул.
        public void ResetToDefault()
        {
            var inTiers = Tiers.SelectMany(t => t.Items).ToList();
            foreach (var img in inTiers)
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
                var tierDto = new TierDto
                {
                    Label = tier.Label,
                    ColorHex = tier.Color.ToString(),
                    IsFavorite = tier.IsFavorite,
                    ImagePaths = tier.Items.Select(i => i.FilePath).ToList()
                };
                dto.Tiers.Add(tierDto);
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
                foreach (var tierDto in dto.Tiers)
                {
                    var tier = new Tier
                    {
                        Label = tierDto.Label,
                        Color = ParseColor(tierDto.ColorHex, Brushes.LightGray),
                        IsFavorite = tierDto.IsFavorite
                    };

                    foreach (var path in tierDto.ImagePaths)
                    {
                        if (File.Exists(path)) tier.Items.Add(CreateDishImage(path));
                    }
                    Tiers.Add(tier);
                }
            }

            foreach (var path in dto.PoolPaths)
            {
                if (File.Exists(path)) Pool.Add(CreateDishImage(path));
            }

            UpdateTierLayout();
            OnPropertyChanged(nameof(TotalImages));
        }

        // Безопасный парсинг цвета: невалидная строка в JSON не уронит приложение
        private static Brush ParseColor(string? hex, Brush fallback)
        {
            if (string.IsNullOrWhiteSpace(hex)) return fallback;
            try
            {
                var brush = new BrushConverter().ConvertFromString(hex) as Brush;
                return brush ?? fallback;
            }
            catch
            {
                return fallback;
            }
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

        private DishImage CreateDishImage(string path)
        {
            return new DishImage
            {
                FilePath = path,
                FileName = Path.GetFileName(path),
                Image = LoadBitmap(path)
            };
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
            catch { return null; }
        }
    }
}