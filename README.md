
# IPA Hub

**A unified iOS and iPadOS application management platform for Windows.**

IPA Hub is a Windows desktop application designed to inspect, organize and install IPA packages on compatible iOS and iPadOS devices.

> **Current version: 0.1.0 Unstable Beta**

## Features

### Available
- Dark WPF interface
- IPA file selection
- ZIP archive integrity validation
- Basic XML Info.plist inspection
- Bundle ID and application version extraction
- Minimum iOS version detection
- Advanced installation settings
- ideviceinstaller integration
- Installation output and error logging
- Local operation logs

### Planned
- IPA Library — centralized IPA package management
- Advanced IPA Inspector — detailed application metadata
- Device Manager — connected device information
- Improved IPA Installer — installation progress and diagnostics
- Tweak Library — tweak package management
- Injected Tweaks — installed tweak tracking
- Jailbreak Center — device and iOS compatibility information

## Requirements

- Windows 10 / 11 x64
- .NET 10 Desktop Runtime
- Compatible `ideviceinstaller.exe`
- Required Apple device drivers and support components
- Connected and trusted iOS/iPadOS device
- Properly signed and compatible IPA package

The installer executable can be configured manually or discovered in the application directory, `Tools` folder or Windows PATH.


```

## Installation Workflow

1. Connect and unlock your iPhone or iPad.
2. Accept the Trust prompt if required.
3. Select an IPA package.
4. Inspect the package metadata.
5. Configure installation settings.
6. Start the installation.
7. Review the installation logs and verify the result on your device.

## Project Structure

```text
IPAHub/
├── src/
│   ├── IPAHub.App/
│   ├── IPAHub.Core/
│   └── IPAHub.Infrastructure/
├── tests/
│   └── IPAHub.Tests/
├── IPAHub.sln
└── README.md
```

| Project | Description |
|---|---|
| IPAHub.App | WPF desktop application |
| IPAHub.Core | Models and service interfaces |
| IPAHub.Infrastructure | IPA inspection and installer integration |
| IPAHub.Tests | Unit tests |

## Current Limitations

- IPA Library is not implemented yet.
- Device discovery interface is not available.
- Binary plist decoding is unavailable.
- Signing and provisioning inspection is not implemented.
- Tweak injection is unavailable.
- Jailbreak operations are not implemented.
- Installation depends on external tools, device compatibility and IPA signing.

IPA Hub does not bypass Apple's code-signing, provisioning, pairing or platform security requirements.

## Roadmap

IPA Hub is under active development. Future releases aim to introduce a complete IPA management workflow, improved device support and additional package inspection capabilities.

## License

This project is licensed under the MIT License.

---

**IPA Hub Team**
