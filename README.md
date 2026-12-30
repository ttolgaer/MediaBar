<div align="center">

# MediaBar

**Your music. Right on your taskbar.**

A lightweight and minimal media controller for Windows 11.

![Windows 11](https://img.shields.io/badge/Windows-11-0078D4?style=flat-square&logo=windows)
![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet)
![License](https://img.shields.io/badge/License-MIT-green?style=flat-square)
![Architecture](https://img.shields.io/badge/Architecture-x64-gray?style=flat-square)

[![Download MediaBar](https://img.shields.io/badge/Download-MediaBar_v1.0.0-0078D4?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/ttolgaer/MediaBar/releases/download/v1.0.0/MediaBar-v1.0.0-win-x64.zip)

**Free · Open Source · Portable**

Windows 11 x64 · No installation required
![MediaBar Cover](screenshots/main.png)

</div>

## About

MediaBar is a minimal Windows 11 desktop application that
brings your media information and playback controls directly
to your taskbar area.

Designed to be simple, elegant and unobtrusive.

## Features

### Media Controls

- Play, pause, previous and next track
- Real-time song and artist information
- Album artwork
- Playback progress bar

### Customization

- Left or right taskbar positioning
- Primary, secondary or all monitors
- Adjustable opacity
- Customizable corner radius
- Live appearance preview

### Smart Behavior

- Automatically hide when no media is playing
- Fullscreen application detection
- Always-on-top option
- Start with Windows
- System tray integration
- High DPI support

## Screenshots

<div align="center">

<img src="screenshots/1.png" width="800" alt="MediaBar screenshot 1">

<br><br>

<img src="screenshots/2.png" alt="MediaBar screenshot 2">

<br><br>

<img src="screenshots/3.png" alt="MediaBar screenshot 3">

<br><br>

<img src="screenshots/4.png" width="800" alt="MediaBar screenshot 4">

</div>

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

Please use the GitHub Issues section to share your feedback.

## Support

If you enjoy using MediaBar, consider starring this
repository and supporting its development.

Your support helps keep MediaBar evolving.

## License

The MediaBar source code is released under the MIT License.

See the [LICENSE](LICENSE) file for details.

Third-party artwork, trademarks and other third-party
materials remain subject to their respective rights.

---

<div align="center">

Developed by [Tolga ER](https://github.com/ttolgaer)

Made with care for Windows users.

</div>
