
using System;
using System.Windows;
using System.Threading.Tasks;

namespace mediabar
{
    public partial class SettingsWindow : Window
    {
        private bool isBusy;

        public SettingsWindow()
        {
            InitializeComponent();

            OpacitySlider.ValueChanged +=
                (_, _) => UpdatePreview();

            RadiusSlider.ValueChanged +=
                (_, _) => UpdatePreview();

            ProgressCheck.Checked +=
                (_, _) => UpdatePreview();

            ProgressCheck.Unchecked +=
                (_, _) => UpdatePreview();

            Loaded += async (_, _) =>
                await LoadSettingsAsync();

            Closing += (_, e) =>
            {
                if (isBusy)
                    e.Cancel = true;
            };
        }

        private async Task LoadSettingsAsync()
        {
            isBusy = true;
            IsEnabled = false;

            try
            {
                var settings = AppSettings.Current;

                PositionCombo.SelectedIndex =
                    settings.Position == "Right" ? 1 : 0;

                DisplayCombo.SelectedIndex =
                    settings.Display switch
                    {
                        "Primary monitor" => 1,
                        "Secondary monitor" => 2,
                        _ => 0
                    };

                OpacitySlider.Value = settings.Opacity;

                RadiusSlider.Value = settings.CornerRadius;

                AutoHideCheck.IsChecked =
                    settings.AutoHide;

                TopmostCheck.IsChecked =
                    settings.AlwaysOnTop;

                ProgressCheck.IsChecked =
                    settings.ShowProgressBar;

                StartupCheck.IsChecked =
                    await StartupManager.IsEnabledAsync();

                StartupCheck.IsEnabled = true;

                UpdatePreview();
            }
            catch (Exception ex)
            {
                StartupCheck.IsEnabled = false;

                System.Windows.MessageBox.Show(
                    "Settings could not be fully loaded.\n\n"
                    + ex.Message,
                    "MediaBar",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            finally
            {
                isBusy = false;
                IsEnabled = true;
            }
        }

        private void UpdatePreview()
        {
            PreviewBorder.Opacity =
                OpacitySlider.Value / 100.0;

            PreviewBorder.CornerRadius =
                new CornerRadius(RadiusSlider.Value);

            PreviewProgress.Visibility =
                ProgressCheck.IsChecked == true
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void Cancel_Click(
            object sender, RoutedEventArgs e)
        {
            if (!isBusy)
                Close();
        }

        private async void Save_Click(
            object sender, RoutedEventArgs e)
        {
            if (isBusy)
                return;

            var previousSettings = AppSettings.Current;

            var settings = new AppSettings
            {
                Position =
                    PositionCombo.SelectedIndex == 1
                    ? "Right"
                    : "Left",

                Display = DisplayCombo.SelectedIndex switch
                {
                    1 => "Primary monitor",
                    2 => "Secondary monitor",
                    _ => "All monitors"
                },

                Opacity = OpacitySlider.Value,

                CornerRadius = RadiusSlider.Value,

                AlwaysOnTop =
                    TopmostCheck.IsChecked == true,

                ShowProgressBar =
                    ProgressCheck.IsChecked == true,

                StartWithWindows =
                    StartupCheck.IsEnabled
                    ? StartupCheck.IsChecked == true
                    : previousSettings.StartWithWindows,

                AutoHide =
                    AutoHideCheck.IsChecked == true
            };

            bool startupAvailable = StartupCheck.IsEnabled;
            bool previousStartup = false;
            bool startupChangeAttempted = false;
            bool saved = false;

            isBusy = true;
            IsEnabled = false;

            try
            {
                if (startupAvailable)
                {
                    previousStartup =
                        await StartupManager.IsEnabledAsync();

                    if (settings.StartWithWindows != previousStartup)
                    {
                        startupChangeAttempted = true;

                        await StartupManager.SetEnabledAsync(
                            settings.StartWithWindows);
                    }

                    settings.StartWithWindows =
                        await StartupManager.IsEnabledAsync();
                }

                AppSettings.Current = settings;

                AppSettings.Save();

                saved = true;
            }
            catch (Exception ex)
            {
                AppSettings.Current = previousSettings;

                string rollbackMessage = "";

                if (startupChangeAttempted)
                {
                    try
                    {
                        bool currentStartup =
                            await StartupManager.IsEnabledAsync();

                        if (currentStartup != previousStartup)
                        {
                            await StartupManager.SetEnabledAsync(
                                previousStartup);
                        }
                    }
                    catch
                    {
                        rollbackMessage =
                            "\n\nWindows startup settings " +
                            "could not be restored.";
                    }
                }

                System.Windows.MessageBox.Show(
                    "Settings could not be saved.\n\n"
                    + ex.Message
                    + rollbackMessage,
                    "MediaBar",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                isBusy = false;
                IsEnabled = true;
            }

            if (!saved)
                return;

            foreach (Window window in
                System.Windows.Application.Current.Windows)
            {
                if (window is MainWindow mediaBar)
                {
                    mediaBar.ApplySettings();
                }
            }

            Close();
        }
    }
}
