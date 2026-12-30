
using System;
using System.Linq;
using System.Windows;
using System.Threading;
using System.Windows.Threading;
using Microsoft.Win32;
using Screen = System.Windows.Forms.Screen;

namespace mediabar
{
    public partial class App : System.Windows.Application
    {
        private Mutex? appMutex;
        private bool ownsMutex;

        private DispatcherTimer? displayTimer;

        protected override void OnStartup(StartupEventArgs e)
        {
            appMutex = new Mutex(
                true,
                @"Local\MediaBar_SingleInstance",
                out bool createdNew);

            ownsMutex = createdNew;

            if (!createdNew)
            {
                Shutdown();
                return;
            }

            base.OnStartup(e);

            AppSettings.Load();

            TrayManager.Initialize();

            displayTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            displayTimer.Tick += (_, _) =>
            {
                displayTimer.Stop();

                RefreshMediaBars();
            };

            SystemEvents.DisplaySettingsChanged +=
                DisplaySettingsChanged;

            RefreshMediaBars();
        }

        private void DisplaySettingsChanged(
            object? sender, EventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                displayTimer?.Stop();

                displayTimer?.Start();
            }));
        }

        private void RefreshMediaBars()
        {
            var existingWindows = Windows
                .OfType<MainWindow>()
                .ToList();

            foreach (var window in existingWindows)
            {
                window.Close();
            }

            foreach (var screen in Screen.AllScreens)
            {
                var window = new MainWindow(screen);

                window.Show();

                window.ApplySettings();
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            SystemEvents.DisplaySettingsChanged -=
                DisplaySettingsChanged;

            displayTimer?.Stop();

            TrayManager.Dispose();

            if (ownsMutex)
            {
                appMutex?.ReleaseMutex();
            }

            appMutex?.Dispose();

            base.OnExit(e);
        }
    }
}
