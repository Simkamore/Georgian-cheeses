using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using Грузинский_сыры.Helpers;
using Грузинский_сыры.Models;
using Грузинский_сыры.ViewModels;

namespace Грузинский_сыры
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        private Point _dragStartPoint;
        private bool _dragStarted;

        private readonly List<MediaPlayer> _activePlayers = new();
        private DishImage? _hoveredImage;

        private static readonly Brush TrashNormalBg = Brushes.White;
        private static readonly Brush TrashNormalFg = new SolidColorBrush(Color.FromRgb(229, 115, 115));
        private static readonly Brush TrashHoverBg = new SolidColorBrush(Color.FromRgb(229, 115, 115));
        private static readonly Brush TrashHoverFg = Brushes.White;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            _viewModel.ImageMoved += ViewModel_ImageMoved;
            _viewModel.EffectTriggered += ViewModel_EffectTriggered;
            DataContext = _viewModel;
        }

        // ===== Эффекты =====

        private void ViewModel_ImageMoved(object? sender, ImageMovedEventArgs e)
        {
            Debug.WriteLine($"Перемещено: {e.Image.FileName} -> {e.Destination}");
        }

        private void ViewModel_EffectTriggered(object? sender, TierEffectEventArgs e)
        {
            switch (e.Effect)
            {
                case SoundEffect se:
                    if (se.SoundPaths.Count > 0)
                        PlaySound(se.SoundPaths[Random.Shared.Next(se.SoundPaths.Count)]);
                    break;

                case FlashEffect fe:
                    if (fe.ImagePaths.Count > 0)
                        ShowFlash(fe.ImagePaths[Random.Shared.Next(fe.ImagePaths.Count)]);
                    break;

                case DroppedImageFlashEffect:
                    if (e.Image.Image != null)
                        ShowFlash(e.Image.Image);
                    break;
            }
        }

        private void PlaySound(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            try
            {
                var player = new MediaPlayer();
                player.MediaOpened += (_, _) => { try { player.Play(); } catch { } };
                player.MediaEnded += (_, _) => { _activePlayers.Remove(player); player.Close(); };
                player.MediaFailed += (_, _) => { _activePlayers.Remove(player); player.Close(); };
                player.Open(new Uri(path));
                _activePlayers.Add(player);
            }
            catch { }
        }

        private void ShowFlash(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            try
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.UriSource = new Uri(path, UriKind.Absolute);
                bmp.EndInit();
                bmp.Freeze();
                ShowFlash(bmp);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ShowFlash] FAILED: {ex.Message}");
            }
        }

        private void ShowFlash(BitmapImage image)
        {
            if (image == null) return;

            var img = new Image
            {
                Source = image,
                Stretch = Stretch.Uniform,
                Opacity = 0.65,
                IsHitTestVisible = false
            };

            FlashLayer.Children.Add(img);

            var anim = new DoubleAnimationUsingKeyFrames();
            anim.KeyFrames.Add(new LinearDoubleKeyFrame(
                0.65, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(0.2))));
            anim.KeyFrames.Add(new EasingDoubleKeyFrame(
                0,
                KeyTime.FromTimeSpan(TimeSpan.FromSeconds(0.5)),
                new QuadraticEase { EasingMode = EasingMode.EaseOut }));
            anim.Completed += (_, _) => FlashLayer.Children.Remove(img);

            img.BeginAnimation(OpacityProperty, anim);
        }

        // ===== Тулбар =====

        private void OpenFiles_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите изображения",
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Все файлы|*.*",
                Multiselect = true
            };
            if (dialog.ShowDialog() != true) return;

            try { _viewModel.LoadFiles(dialog.FileNames); }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось загрузить изображения: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            new SettingsWindow(_viewModel) { Owner = this }.ShowDialog();
        }

        private void EditTiers_Click(object sender, RoutedEventArgs e)
        {
            new TierEditorWindow(_viewModel) { Owner = this }.ShowDialog();
        }

        private void ReturnAllToPool_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ClearTiers();
        }

        // ===== Ctrl-предпросмотр =====

        private void Image_MouseEnter(object sender, MouseEventArgs e)
        {
            _hoveredImage = (sender as FrameworkElement)?.DataContext as DishImage;
            bool ctrlHeld = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
            if (ctrlHeld && _hoveredImage?.Image != null)
            {
                PreviewImage.Source = _hoveredImage.Image;
                PreviewPopup.IsOpen = true;
            }
        }

        private void Image_MouseLeave(object sender, MouseEventArgs e)
        {
            _hoveredImage = null;
            PreviewPopup.IsOpen = false;
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.LeftCtrl && e.Key != Key.RightCtrl) return;
            if (_hoveredImage?.Image == null) return;
            PreviewImage.Source = _hoveredImage.Image;
            PreviewPopup.IsOpen = true;
        }

        private void Window_PreviewKeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LeftCtrl || e.Key == Key.RightCtrl)
                PreviewPopup.IsOpen = false;
        }

        // ===== Drag =====

        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _dragStartPoint = e.GetPosition(null);
            _dragStarted = false;
        }

        private void Image_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed) return;

            Point current = e.GetPosition(null);
            Vector diff = _dragStartPoint - current;
            if (Math.Abs(diff.X) <= SystemParameters.MinimumHorizontalDragDistance &&
                Math.Abs(diff.Y) <= SystemParameters.MinimumVerticalDragDistance) return;

            _dragStarted = true;
            if (sender is FrameworkElement fe && fe.DataContext is DishImage img)
            {
                DragDrop.DoDragDrop(fe,
                    new DataObject(typeof(DishImage), img),
                    DragDropEffects.Move);
            }
        }

        private void Image_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_dragStarted) { _dragStarted = false; return; }
            if (sender is FrameworkElement fe && fe.DataContext is DishImage img)
                img.IsSelected = !img.IsSelected;
        }

        // ===== Drop =====

        private void Tier_Drop(object sender, DragEventArgs e)
        {
            if (sender is not FrameworkElement fe) return;
            if (fe.DataContext is not Tier tier) return;
            if (e.Data.GetData(typeof(DishImage)) is not DishImage img) return;
            _viewModel.MoveImageToTier(img, tier);
        }

        private void Pool_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effects = DragDropEffects.Copy;
            else if (e.Data.GetDataPresent(typeof(DishImage))) e.Effects = DragDropEffects.Move;
            else e.Effects = DragDropEffects.None;
            e.Handled = true;
        }

        private void Pool_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                var files = (string[])e.Data.GetData(DataFormats.FileDrop);
                var exts = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };
                var paths = files.Where(f => exts.Contains(Path.GetExtension(f).ToLowerInvariant())).ToArray();
                if (paths.Length > 0) _viewModel.LoadFiles(paths);
                return;
            }
            if (e.Data.GetData(typeof(DishImage)) is not DishImage img) return;
            _viewModel.MoveImageToPool(img);
        }

        // ===== Корзина =====

        private void Trash_DragEnter(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(DishImage))) return;
            TrashBorder.Background = TrashHoverBg;
            TrashIconText.Foreground = TrashHoverFg;
        }

        private void Trash_DragLeave(object sender, DragEventArgs e) => ResetTrashAppearance();

        private void Trash_Drop(object sender, DragEventArgs e)
        {
            ResetTrashAppearance();
            if (e.Data.GetData(typeof(DishImage)) is not DishImage img) return;
            _viewModel.RemoveImage(img);
        }

        private void ResetTrashAppearance()
        {
            TrashBorder.Background = TrashNormalBg;
            TrashIconText.Foreground = TrashNormalFg;
        }

        // ===== Сохранение при закрытии =====

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);
            try { _viewModel.SaveData(); }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить данные: {ex.Message}",
                    "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}