using System;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace Грузинский_сыры
{
    public partial class FlashWindow : Window
    {
        public FlashWindow(string imagePath)
        {
            InitializeComponent();

            try
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.UriSource = new Uri(imagePath, UriKind.Absolute);
                bmp.EndInit();
                bmp.Freeze();
                FlashImage.Source = bmp;
            }
            catch
            {
                Close();
                return;
            }

            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            var anim = new DoubleAnimation
            {
                From = 0.65,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(1500),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };
            anim.Completed += (_, _) => Close();
            FlashImage.BeginAnimation(OpacityProperty, anim);
        }
    }
}