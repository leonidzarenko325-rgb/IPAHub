# IPA Hub

IPA Hub is a Windows desktop starter application for inspecting IPA archives and invoking a locally installed `ideviceinstaller` executable to install a package on a paired iOS/iPadOS device.

## Included in this build

- Dark WPF interface for Windows 10/11 x64
- Select an `.ipa` file
- Open and inspect the ZIP archive
- Read basic metadata from XML `Payload/.../Info.plist`
- Detect binary `Info.plist` and report that metadata decoding is not available in this starter build
- Advanced options for ZIP pre-check and installation log
- Installation through `ideviceinstaller -i <file>`
- Process output and error capture
- Local installation logs under `%LocalAppData%\IPAHub\Logs`

## Requirements

- Visual Studio 2026 with the .NET 10 Desktop Development workload
- Windows 10/11 x64
- A compatible `ideviceinstaller` executable available on PATH or selected in Advanced Settings
- Apple device drivers / Apple Devices support installed
- iPhone/iPad connected, unlocked and trusted/paired with this PC
- An IPA that is validly signed for the target device and compatible with its iOS/iPadOS version

IPA Hub does **not** bypass Apple's code-signing, provisioning, pairing, or platform security requirements. It does not jailbreak a device or inject tweaks in this starter build.

## Build

1. Open `IPAHub.sln` in Visual Studio.
2. Restore NuGet packages for the test project.
3. Set `IPAHub.App` as the startup project.
4. Select `x64`.
5. Build and run.

Or from a Developer PowerShell:

```powershell
dotnet restore IPAHub.sln
dotnet build IPAHub.sln -c Release
dotnet run --project src/IPAHub.App/IPAHub.App.csproj
```

## Installation workflow

1. Connect the iPhone/iPad, unlock it and accept the Trust prompt if shown.
2. Ensure the app has a valid signature and provisioning for the target device.
3. Select the IPA in IPA Hub.
4. Click **Inspect** to review archive and available metadata.
5. Configure Advanced Settings.
6. Click **Install IPA** and confirm.

The installer executable is an external dependency. IPA Hub passes the IPA path as a separate process argument (not through a shell). A successful process exit is the installer's report; verify the app appears on the device.

## Current limitations

- Device discovery UI is not implemented yet.
- Binary plist decoding is not implemented yet.
- Signing/provisioning inspection is not implemented yet.
- Tweak injection, jailbreak operations, and bypasses are intentionally not implemented.
- Exact support depends on the installed `ideviceinstaller` build, Apple drivers, device pairing, iOS version, and IPA signing.

## Project layout

- `IPAHub.App` — WPF user interface
- `IPAHub.Core` — models and service contracts
- `IPAHub.Infrastructure` — IPA inspection and installer process integration
- `IPAHub.Tests` — unit test project

## License

MIT
