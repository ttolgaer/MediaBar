
using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Win32;
using Windows.ApplicationModel;

namespace mediabar
{
    public static class StartupManager
    {
        private const string RegistryPath =
            @"Software\Microsoft\Windows\CurrentVersion\Run";

        private const string AppName = "MediaBar";
        private const string StartupTaskId = "MediaBarStartup";

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetCurrentPackageFullName(
            ref uint packageFullNameLength,
            IntPtr packageFullName);

        public static bool IsPackaged()
        {
            uint length = 0;

            int result = GetCurrentPackageFullName(
                ref length,
                IntPtr.Zero);

            return result == 122;
        }

        public static async Task<bool> IsEnabledAsync()
        {
            if (IsPackaged())
            {
                var startupTask =
                    await StartupTask.GetAsync(StartupTaskId);

                return startupTask.State == StartupTaskState.Enabled
                    || startupTask.State == StartupTaskState.EnabledByPolicy;
            }

            using var key =
                Registry.CurrentUser.OpenSubKey(RegistryPath);

            return key?.GetValue(AppName) != null;
        }

        public static async Task SetEnabledAsync(bool enabled)
        {
            if (IsPackaged())
            {
                var startupTask =
                    await StartupTask.GetAsync(StartupTaskId);

                if (enabled)
                {
                    if (startupTask.State ==
                        StartupTaskState.DisabledByUser)
                    {
                        throw new InvalidOperationException(
                            "Startup is disabled in Windows Settings. " +
                            "Please enable MediaBar in Startup Apps.");
                    }

                    if (startupTask.State ==
                        StartupTaskState.DisabledByPolicy)
                    {
                        throw new InvalidOperationException(
                            "Startup is disabled by system policy.");
                    }

                    if (startupTask.State ==
                        StartupTaskState.Disabled)
                    {
                        var state =
                            await startupTask.RequestEnableAsync();

                        if (state != StartupTaskState.Enabled &&
                            state != StartupTaskState.EnabledByPolicy)
                        {
                            throw new InvalidOperationException(
                                "Windows did not enable automatic startup.");
                        }
                    }
                }
                else
                {
                    if (startupTask.State ==
                        StartupTaskState.EnabledByPolicy)
                    {
                        throw new InvalidOperationException(
                            "Startup is enabled by system policy.");
                    }

                    startupTask.Disable();
                }

                return;
            }

            using var key =
                Registry.CurrentUser.CreateSubKey(RegistryPath);

            if (key == null)
            {
                throw new InvalidOperationException(
                    "Unable to access Windows startup settings.");
            }

            if (enabled)
            {
                string exePath = Environment.ProcessPath
                    ?? throw new InvalidOperationException(
                        "Application path could not be found.");

                key.SetValue(AppName, $"\"{exePath}\"");
            }
            else
            {
                key.DeleteValue(AppName, false);
            }
        }
    }
}
