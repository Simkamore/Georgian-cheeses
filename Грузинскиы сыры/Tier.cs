using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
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

        // ===== Звук =====

        public void SetSoundPaths(IEnumerable<string> paths)
        {
            var list = paths?.Where(p => !string.IsNullOrWhiteSpace(p)).ToList() ?? new List<string>();
            var existing = Effects.OfType<SoundEffect>().FirstOrDefault();

            if (list.Count == 0)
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
                existing.SoundPaths.Clear();
                foreach (var p in list) existing.SoundPaths.Add(p);
            }

            OnPropertyChanged(nameof(SoundPathsDisplay));
        }

        public IReadOnlyList<string> GetSoundPaths()
            => Effects.OfType<SoundEffect>().FirstOrDefault()?.SoundPaths.ToList()
               ?? (IReadOnlyList<string>)new List<string>();

        public string SoundPathsDisplay
        {
            get
            {
                var list = GetSoundPaths();
                if (list.Count == 0) return "";
                if (list.Count == 1) return Path.GetFileName(list[0]);
                return $"{list.Count} файлов";
            }
        }

        // ===== Вспышка =====

        public void SetFlashImagePaths(IEnumerable<string> paths)
        {
            var list = paths?.Where(p => !string.IsNullOrWhiteSpace(p)).ToList() ?? new List<string>();
            var existing = Effects.OfType<FlashEffect>().FirstOrDefault();

            if (list.Count == 0)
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
                existing.ImagePaths.Clear();
                foreach (var p in list) existing.ImagePaths.Add(p);
            }

            OnPropertyChanged(nameof(FlashImagePathsDisplay));
        }

        public IReadOnlyList<string> GetFlashImagePaths()
            => Effects.OfType<FlashEffect>().FirstOrDefault()?.ImagePaths.ToList()
               ?? (IReadOnlyList<string>)new List<string>();

        public string FlashImagePathsDisplay
        {
            get
            {
                var list = GetFlashImagePaths();
                if (list.Count == 0) return "";
                if (list.Count == 1) return Path.GetFileName(list[0]);
                return $"{list.Count} файлов";
            }
        }

        public bool UseDroppedImageAsFlash
        {
            get => Effects.OfType<DroppedImageFlashEffect>().Any();
            set
            {
                var existing = Effects.OfType<DroppedImageFlashEffect>().FirstOrDefault();
                if (value && existing == null) Effects.Add(new DroppedImageFlashEffect());
                if (!value && existing != null) Effects.Remove(existing);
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