
using System;
using System.Windows;
using Forms = System.Windows.Forms;
using Drawing = System.Drawing;

namespace mediabar
{
    public static class TrayManager
    {
        private static Forms.NotifyIcon? trayIcon;


        private static Drawing.Icon LoadTrayIcon()
        {
            var uri = new Uri(
                "pack://application:,,,/Assets/MediaBar.ico");

            var resource = System.Windows.Application
                .GetResourceStream(uri);

            if (resource == null)
            {
                return (Drawing.Icon)
                    Drawing.SystemIcons.Application.Clone();
            }

            using var stream = resource.Stream;
            using var icon = new Drawing.Icon(stream);

            return (Drawing.Icon)icon.Clone();
        }


        public static void Initialize()
        {
            if (trayIcon != null)
                return;

            var menu = new Forms.ContextMenuStrip();

            menu.Items.Add(
                "Settings",
                null,
                (_, _) => OpenSettings());

            menu.Items.Add(
                new Forms.ToolStripSeparator());

            menu.Items.Add(
                "Exit MediaBar",
                null,
                (_, _) =>
                {
                    System.Windows.Application.Current
                        .Dispatcher.Invoke(() =>
                        {
                            System.Windows.Application
                                .Current.Shutdown();
                        });
                });

            trayIcon = new Forms.NotifyIcon
            {
                Text = "MediaBar",
                Icon = LoadTrayIcon(),
                ContextMenuStrip = menu,
                Visible = true
            };

            trayIcon.DoubleClick +=
                (_, _) => OpenSettings();
        }

        public static void OpenSettings()
        {
            System.Windows.Application.Current
                .Dispatcher.Invoke(() =>
                {
                    foreach (Window window in
                        System.Windows.Application.Current.Windows)
                    {
                        if (window is SettingsWindow)
                        {
                            if (window.WindowState ==
                                WindowState.Minimized)
                            {
                                window.WindowState =
                                    WindowState.Normal;
                            }

                            window.Activate();
                            return;
                        }
                    }

                    var settingsWindow =
                        new SettingsWindow();

                    settingsWindow.Show();
                    settingsWindow.Activate();
                });
        }

        public static void Dispose()
        {
            if (trayIcon == null)
                return;

            trayIcon.Visible = false;

            trayIcon.ContextMenuStrip?.Dispose();

            trayIcon.Icon?.Dispose();

            trayIcon.Dispose();

            trayIcon = null;
        }
    }
}
