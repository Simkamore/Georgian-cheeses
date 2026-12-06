using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using Грузинский_сыры.Helpers;
using Грузинский_сыры.Models;
using Грузинский_сыры.ViewModels;
using System.IO;
using System.Linq;

namespace Грузинский_сыры
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        private Point _dragStartPoint;
        private bool _dragStarted;

        private static readonly Brush TrashNormalBg = Brushes.White;
        private static readonly Brush TrashNormalFg = new SolidColorBrush(Color.FromRgb(229, 115, 115));
        private static readonly Brush TrashHoverBg = new SolidColorBrush(Color.FromRgb(229, 115, 115));
        private static readonly Brush TrashHoverFg = Brushes.White;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();

            // Подписываемся на событие перемещения (Лаба 5)
            _viewModel.ImageMoved += ViewModel_ImageMoved;

            DataContext = _viewModel;
        }

        private void ViewModel_ImageMoved(object? sender, ImageMovedEventArgs e)
        {
            // Обновляем заголовок окна при перемещении картинки
            this.Title = $"Тир-лист грузинской кухни | {e.Image.FileName} перемещен в {e.Destination}";
        }

        private void OpenFiles_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите изображения",
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Все файлы|*.*",
                Multiselect = true
            };

            if (dialog.ShowDialog() != true) return;

            try
            {
                _viewModel.LoadFiles(dialog.FileNames);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось загрузить изображения: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            var settings = new SettingsWindow(_viewModel) { Owner = this };
            settings.ShowDialog();
        }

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

        private void EditTiers_Click(object sender, RoutedEventArgs e)
        {
            var editor = new TierEditorWindow(_viewModel) { Owner = this };
            editor.ShowDialog();
        }
        private void Image_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_dragStarted)
            {
                _dragStarted = false;
                return;
            }

            if (sender is FrameworkElement fe && fe.DataContext is DishImage img)
                img.IsSelected = !img.IsSelected;
        }

        private void Tier_Drop(object sender, DragEventArgs e)
        {
            if (sender is not FrameworkElement fe) return;
            if (fe.DataContext is not Tier tier) return;
            if (e.Data.GetData(typeof(DishImage)) is not DishImage img) return;

            _viewModel.MoveImageToTier(img, tier);
        }

        // Этот метод срабатывает, когда мы просто тащим файл над "Пул"
        private void Pool_DragOver(object sender, DragEventArgs e)
        {
            // Если тащат файлы из Windows
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effects = DragDropEffects.Copy;
            }
            // Если тащат картинку внутри программы
            else if (e.Data.GetDataPresent(typeof(DishImage)))
            {
                e.Effects = DragDropEffects.Move;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        // Этот метод срабатывает, когда мы отпускаем кнопку мыши
        private void Pool_Drop(object sender, DragEventArgs e)
        {
            // 1. Проверяем: может, это файлы из Проводника Windows?
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

                // Фильтруем только картинки
                var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };
                var imagePaths = files.Where(f => imageExtensions.Contains(Path.GetExtension(f).ToLower())).ToArray();

                if (imagePaths.Length > 0)
                {
                    _viewModel.LoadFiles(imagePaths);
                }
                return; // Выходим, так как файлы обработаны
            }

            // 2. Если это не файлы, значит, это старая логика (перетаскивание внутри программы)
            if (e.Data.GetData(typeof(DishImage)) is not DishImage img) return;
            _viewModel.MoveImageToPool(img);
        }

        private void Trash_DragEnter(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(DishImage))) return;
            TrashBorder.Background = TrashHoverBg;
            TrashIconText.Foreground = TrashHoverFg;
        }

        private void Trash_DragLeave(object sender, DragEventArgs e)
        {
            ResetTrashAppearance();
        }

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

        // Сохраняем данные при закрытии программы
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);
            _viewModel.SaveData();
        }
    }
}