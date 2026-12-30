
using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Threading.Tasks;
using Windows.Media.Control;
using Brushes = System.Windows.Media.Brushes;
using Screen = System.Windows.Forms.Screen;
using System.Windows.Interop;
using System.Runtime.InteropServices;

namespace mediabar
{
    public partial class MainWindow : Window
    {
        private GlobalSystemMediaTransportControlsSessionManager?
            mediaManager;

        private readonly DispatcherTimer timer = new();

        private bool isUpdating;
        private bool isClosed;
        private readonly DispatcherTimer windowTimer = new()
        {
            Interval = TimeSpan.FromMilliseconds(250)
        };

        private bool hasMediaSession = false;

        private string? lastMediaKey;

        private readonly Screen targetScreen;

        public MainWindow(Screen screen)
        {
            targetScreen = screen;
            InitializeComponent();

            SourceInitialized += (_, _) =>
            {
                var hwnd = new WindowInteropHelper(this).Handle;
                if (HwndSource.FromHwnd(hwnd) is HwndSource source)
                    source.AddHook(WindowMessage);
            };

            DpiChanged += (_, _) => Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!isClosed && IsVisible) PositionMediaBar();
            }));

            Loaded += (_, _) =>
            {
                PositionMediaBar();
                windowTimer.Tick += (_, _) => UpdatePanelVisibility();
                windowTimer.Start();
                UpdatePanelVisibility();
            };

            Loaded += async (_, _) =>
            {
                try
                {
                    mediaManager =
                        await GlobalSystemMediaTransportControlsSessionManager
                        .RequestAsync();

                    if (isClosed) return;

                    timer.Interval = TimeSpan.FromSeconds(1);

                    timer.Tick += async (_, _) =>
                        await UpdateMedia();

                    timer.Start();

                    await UpdateMedia();
                }
                catch (Exception ex)
                {
                    PlaybackStatus.Text = ex.Message;
                }
            };

            Closed += (_, _) =>
            {
                isClosed = true;
                timer.Stop();
                windowTimer.Stop();
            };
        }

        // Media information

        private async Task UpdateMedia()
        {
            if (isUpdating || isClosed)
                return;

            isUpdating = true;

            try
            {
                var session = mediaManager?.GetCurrentSession();

                hasMediaSession = session != null;

                UpdatePanelVisibility();

                if (session == null)
                {
                    SongTitle.Text = "No media playing";
                    ArtistName.Text = "Waiting for media...";
                    PlaybackStatus.Text = "Idle";
                    PlaybackStatus.Foreground = Brushes.Gray;

                    CoverBrush.ImageSource = null;
                    CoverPlaceholder.Visibility = Visibility.Visible;

                    PreviousButton.IsEnabled = false;
                    PlayPauseButton.IsEnabled = false;
                    NextButton.IsEnabled = false;

                    PlayPauseButton.Content = "\uE768";
                    lastMediaKey = null;
                    SongProgress.Value = 0;

                    return;
                }

                var media =
                    await session.TryGetMediaPropertiesAsync();

                if (isClosed) return;

                var playback = session.GetPlaybackInfo();

                UpdateProgress(session);

                SongTitle.Text = media.Title;
                ArtistName.Text = media.Artist;

                bool isPlaying =
                    playback.PlaybackStatus ==
                    GlobalSystemMediaTransportControlsSessionPlaybackStatus
                    .Playing;

                PlaybackStatus.Text =
                    playback.PlaybackStatus.ToString();

                PlaybackStatus.Foreground =
                    isPlaying
                    ? Brushes.LimeGreen
                    : Brushes.Gray;

                // Play / Pause icon

                PlayPauseButton.Content =
                    isPlaying ? "\uE769" : "\uE768";

                // Available controls

                var controls = playback.Controls;

                PreviousButton.IsEnabled =
                    controls.IsPreviousEnabled;

                NextButton.IsEnabled =
                    controls.IsNextEnabled;

                PlayPauseButton.IsEnabled =
                    controls.IsPlayPauseToggleEnabled;

                // Album cover

                string mediaKey =
                    $"{session.SourceAppUserModelId}|{media.Title}|{media.Artist}|{media.AlbumTitle}";

                if (mediaKey != lastMediaKey)
                {
                    CoverBrush.ImageSource = null;

                    CoverPlaceholder.Visibility =
                        Visibility.Visible;

                    if (media.Thumbnail != null)
                    {
                        using var thumbnailStream =
                            await media.Thumbnail.OpenReadAsync();

                        if (isClosed) return;

                        using var stream =
                            thumbnailStream.AsStreamForRead();

                        var bitmap = new BitmapImage();

                        bitmap.BeginInit();
                        bitmap.CacheOption =
                            BitmapCacheOption.OnLoad;

                        bitmap.DecodePixelWidth = 192;
                        bitmap.StreamSource = stream;
                        bitmap.EndInit();
                        bitmap.Freeze();

                        CoverBrush.ImageSource = bitmap;

                        CoverPlaceholder.Visibility =
                            Visibility.Collapsed;
                    }

                    lastMediaKey = mediaKey;
                }
            }
            catch (Exception ex)
            {
                PlaybackStatus.Text = ex.Message;
            }
            finally
            {
                isUpdating = false;
            }
        }




        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOSIZE = 0x0001;
        private const int WM_MOUSEACTIVATE = 0x0021;
        private static readonly IntPtr HWND_TOPMOST = new(-1);
        private static readonly IntPtr HWND_NOTOPMOST = new(-2);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left, Top, Right, Bottom;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hwnd, out RECT rect);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hwnd);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hwnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassName(IntPtr hwnd,
            System.Text.StringBuilder name, int maxCount);

        [DllImport("dwmapi.dll")]
        private static extern int DwmGetWindowAttribute(IntPtr hwnd,
            int attribute, out RECT rect, int size);

        private IntPtr WindowMessage(IntPtr hwnd, int msg, IntPtr wParam,
            IntPtr lParam, ref bool handled)
        {
            if (msg == WM_MOUSEACTIVATE)
            {
                handled = true;
                return new IntPtr(3); // MA_NOACTIVATE; preserve mouse click
            }
            return IntPtr.Zero;
        }

        private bool IsFullscreenOnTargetMonitor()
        {
            var hwnd = GetForegroundWindow();
            if (hwnd == IntPtr.Zero || IsIconic(hwnd) || !IsWindowVisible(hwnd)
                || hwnd == new WindowInteropHelper(this).Handle)
                return false;

            var name = new System.Text.StringBuilder(256);
            GetClassName(hwnd, name, name.Capacity);
            if (name.ToString() is "Progman" or "WorkerW" or
                "Shell_TrayWnd" or "Shell_SecondaryTrayWnd") return false;

            if (DwmGetWindowAttribute(hwnd, 9, out RECT rect,
                Marshal.SizeOf<RECT>()) != 0 && !GetWindowRect(hwnd, out rect))
                return false;

            var bounds = targetScreen.Bounds;
            const int tolerance = 2;
            return rect.Left <= bounds.Left + tolerance &&
                   rect.Top <= bounds.Top + tolerance &&
                   rect.Right >= bounds.Right - tolerance &&
                   rect.Bottom >= bounds.Bottom - tolerance;
        }

        private void RefreshZOrder()
        {
            if (!IsVisible || !AppSettings.Current.AlwaysOnTop) return;
            var hwnd = new WindowInteropHelper(this).Handle;
            if (hwnd != IntPtr.Zero)
                SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, 0, 0,
                    SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(
            IntPtr hWnd,
            IntPtr hWndInsertAfter,
            int X,
            int Y,
            int cx,
            int cy,
            uint uFlags);

        private void PositionMediaBar()
        {
            var bounds = targetScreen.Bounds;
            var workArea = targetScreen.WorkingArea;

            var dpi = VisualTreeHelper.GetDpi(this);

            int panelWidth = (int)Math.Round(
                Width * dpi.DpiScaleX);

            int panelHeight = (int)Math.Round(
                Height * dpi.DpiScaleY);

            int taskbarHeight = bounds.Bottom - workArea.Bottom;


            int x;

            if (AppSettings.Current.Position == "Right")
            {
                x = bounds.Right - panelWidth -
                    (int)Math.Round(220 * dpi.DpiScaleX);
            }
            else
            {
                x = bounds.Left +
                    (int)Math.Round(12 * dpi.DpiScaleX);
            }


            int y = workArea.Bottom +
                (taskbarHeight - panelHeight) / 2;

            if (taskbarHeight <= 0)
            {
                y = bounds.Bottom - panelHeight - 5;
            }

            var handle = new WindowInteropHelper(this).Handle;

            SetWindowPos(
                handle,
                AppSettings.Current.AlwaysOnTop ? HWND_TOPMOST : HWND_NOTOPMOST,
                x,
                y,
                panelWidth,
                panelHeight,
                SWP_NOACTIVATE);
        }




        private void UpdateProgress(
            GlobalSystemMediaTransportControlsSession session)
        {
            var timeline = session.GetTimelineProperties();
            var playback = session.GetPlaybackInfo();

            double duration =
                (timeline.EndTime - timeline.StartTime).TotalSeconds;

            double position =
                (timeline.Position - timeline.StartTime).TotalSeconds;

            if (playback.PlaybackStatus ==
                GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing)
            {
                double elapsed =
                    (DateTimeOffset.UtcNow -
                     timeline.LastUpdatedTime).TotalSeconds;

                double rate = playback.PlaybackRate ?? 1.0;

                position += Math.Max(0, elapsed) * rate;
            }

            if (duration <= 0)
            {
                SongProgress.Value = 0;
                return;
            }

            SongProgress.Value =
                Math.Clamp(position / duration * 100, 0, 100);
        }




        public void ApplySettings()
        {
            var settings = AppSettings.Current;

            MediaBarBorder.Opacity =
                settings.Opacity / 100.0;

            MediaBarBorder.CornerRadius =
                new CornerRadius(settings.CornerRadius);

            SongProgress.Visibility =
                settings.ShowProgressBar
                ? Visibility.Visible
                : Visibility.Collapsed;

            UpdatePanelVisibility();

            if (IsVisible)
            {
                PositionMediaBar();
            }

            Topmost = settings.AlwaysOnTop;
        }

        private void UpdatePanelVisibility()
        {
            if (isClosed) return;
            var settings = AppSettings.Current;

            bool hasSecondaryMonitor =
                Screen.AllScreens.Length > 1;

            bool monitorAllowed = settings.Display switch
            {
                "Primary monitor" =>
                    targetScreen.Primary,

                "Secondary monitor" =>
                    !targetScreen.Primary || !hasSecondaryMonitor,

                _ => true
            };

            bool mediaAllowed =
                !settings.AutoHide || hasMediaSession;

            bool shouldShow =
                monitorAllowed && mediaAllowed && !IsFullscreenOnTargetMonitor();

            if (shouldShow && !IsVisible)
            {
                Show();

                PositionMediaBar();

                Topmost = settings.AlwaysOnTop;
            }
            else if (!shouldShow && IsVisible)
            {
                Hide();
            }

            if (shouldShow) RefreshZOrder();
        }




        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            TrayManager.OpenSettings();
        }


        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Application.Current.Shutdown();
        }


        // Play / Pause button



        private async void PlayPause_Click(
            object sender, RoutedEventArgs e)
        {
            await ExecuteMediaCommand(async session =>
                await session.TryTogglePlayPauseAsync());
        }

        // Previous button

        private async void Previous_Click(
            object sender, RoutedEventArgs e)
        {
            await ExecuteMediaCommand(async session =>
                await session.TrySkipPreviousAsync());
        }

        // Next button

        private async void Next_Click(
            object sender, RoutedEventArgs e)
        {
            await ExecuteMediaCommand(async session =>
                await session.TrySkipNextAsync());
        }

        // Execute media commands

        private async Task ExecuteMediaCommand(
            Func<GlobalSystemMediaTransportControlsSession,
            Task<bool>> command)
        {
            try
            {
                var session = mediaManager?.GetCurrentSession();

                if (session == null)
                    return;

                bool success = await command(session);

                if (!success)
                {
                    PlaybackStatus.Text = "Command unavailable";
                    return;
                }

                await UpdateMedia();
            }
            catch (Exception ex)
            {
                PlaybackStatus.Text = ex.Message;
            }
        }
    }
}
