# MediaBar

A lightweight and minimal media controller for Windows 11.

MediaBar brings your media information and playback controls
directly to your desktop, alongside the Windows taskbar.

![Platform](https://img.shields.io/badge/Platform-Windows%2011-blue)
![Framework](https://img.shields.io/badge/.NET-10-512BD4)
![License](https://img.shields.io/badge/License-MIT-green)

## Features

- Minimal and modern interface
- Play, pause, previous and next track controls
- Real-time song and artist information
- Album artwork
- Playback progress bar
- Multi-monitor support
- High DPI support
- Left and right positioning
- Customizable opacity and corner radius
- Auto-hide functionality
- Automatic hiding during fullscreen applications
- Always-on-top option
- Start with Windows
- System tray integration

## System Requirements

- Windows 11
- x64 architecture

## Built With

- C#
- .NET 10
- WPF
- Windows Media Control APIs

## Build from Source

Make sure you have a compatible .NET SDK installed.

```powershell
git clone https://github.com/ttolgaer/MediaBar.git
cd MediaBar
dotnet build ./mediabar/mediabar.csproj -c Release
```

The Microsoft Store packaging project and signing
certificates are not included in this repository.

## Privacy

MediaBar retrieves media information through native Windows
APIs. Application preferences are stored locally.

## Contributing

Bug reports, feature suggestions and contributions
are welcome.

## Support

If you enjoy using MediaBar, consider starring this
repository and supporting its development.

## License

MediaBar is released under the MIT License.
See the [LICENSE](LICENSE) file for details.

## Developer

Developed by [ttolgaer](https://github.com/ttolgaer).

Made with care for Windows users.
