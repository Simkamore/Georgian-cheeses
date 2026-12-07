using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace Грузинский_сыры
{
    public partial class FlashWindow : Window
    {
        private const int WM_NCHITTEST = 0x0084;
        private const int HTTRANSPARENT = -1;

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
                Debug.WriteLine($"[FlashWindow] loaded file: {imagePath}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[FlashWindow] FAILED to load: {imagePath} → {ex.Message}");
                Close();
                return;
            }
            Loaded += OnLoaded;
        }

        public FlashWindow(BitmapImage image)
        {
            InitializeComponent();
            if (image == null)
            {
                Debug.WriteLine("[FlashWindow] image is null");
                Close();
                return;
            }
            FlashImage.Source = image;
            Debug.WriteLine($"[FlashWindow] using BitmapImage {image.PixelWidth}x{image.PixelHeight}");
            Loaded += OnLoaded;
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            var hwnd = new WindowInteropHelper(this).Handle;
            if (hwnd == IntPtr.Zero) return;
            HwndSource.FromHwnd(hwnd)?.AddHook(WndProc);
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_NCHITTEST)
            {
                handled = true;
                return new IntPtr(HTTRANSPARENT);
            }
            return IntPtr.Zero;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine($"[FlashWindow] Loaded: {ActualWidth}x{ActualHeight} at ({Left},{Top}), src: {FlashImage.Source != null}");

            var anim = new DoubleAnimationUsingKeyFrames();

            anim.KeyFrames.Add(new LinearDoubleKeyFrame(
                0.65, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(0.1))));

            anim.KeyFrames.Add(new EasingDoubleKeyFrame(
                0,
                KeyTime.FromTimeSpan(TimeSpan.FromSeconds(1.8)),
                new QuadraticEase { EasingMode = EasingMode.EaseOut }));

            anim.Completed += (_, _) => Close();
            FlashImage.BeginAnimation(OpacityProperty, anim);
        }
    }
}