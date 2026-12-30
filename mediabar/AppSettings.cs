
using System;
using System.IO;
using System.Text.Json;

namespace mediabar
{
    public class AppSettings
    {
        private static readonly string SettingsFolder =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "MediaBar");

        private static readonly string SettingsFile =
            Path.Combine(SettingsFolder, "settings.json");

        public static AppSettings Current { get; set; } = new();

        // Appearance

        public string Position { get; set; } = "Left";

        public string Display { get; set; } = "All monitors";

        public double Opacity { get; set; } = 100;

        public double CornerRadius { get; set; } = 12;

        // Behavior

        public bool StartWithWindows { get; set; } = false;

        public bool AutoHide { get; set; } = false;

        public bool AlwaysOnTop { get; set; } = true;

        public bool ShowProgressBar { get; set; } = true;

        // Load settings

        public static void Load()
        {
            try
            {
                if (!File.Exists(SettingsFile))
                {
                    Current = new AppSettings();
                    return;
                }

                string json = File.ReadAllText(SettingsFile);

                Current =
                    JsonSerializer.Deserialize<AppSettings>(json)
                    ?? new AppSettings();

                Current.Opacity =
                    Math.Clamp(Current.Opacity, 30, 100);

                Current.CornerRadius =
                    Math.Clamp(Current.CornerRadius, 0, 20);
            }
            catch
            {
                Current = new AppSettings();
            }
        }

        // Save settings

        public static void Save()
        {
            Directory.CreateDirectory(SettingsFolder);

            string json = JsonSerializer.Serialize(
                Current,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            string tempFile = SettingsFile + ".tmp";

            File.WriteAllText(tempFile, json);

            File.Move(tempFile, SettingsFile, true);
        }
    }
}
