# UnitTesting

A cross-platform mobile app for Android and iOS, built with C# and .NET MAUI.

> **Status:** early stage. The app is currently a single welcome page, migrated from the default Xamarin.Forms template. There are no unit tests yet.

## Tech stack

| | Version |
|---|---|
| .NET SDK | 10.0.1xx (LTS), pinned in `global.json` |
| .NET workload set | 10.0.108, pinned in `global.json` |
| Android | Minimum API 21 (5.0), target API 36 (16) |
| iOS | Minimum 15.0 |

## Project structure

```
UnitTesting.sln
global.json                Pinned SDK and workload versions
UnitTesting/UnitTesting/   App project: shared code and XAML pages
├── Platforms/Android/     Android entry point and manifest
├── Platforms/iOS/         iOS entry point and Info.plist
└── Resources/             App icon and splash screen
```

`MauiProgram.cs` configures the app, and `App.xaml.cs` opens `MainPage.xaml`.

## Getting started

### Requirements

- .NET 10 SDK, 10.0.116 or a later 10.0.1xx patch
- JDK 21 and Android SDK Platform 36, for the Android app
- A Mac with Xcode 26.3, for the iOS app

Each iOS workload needs a specific Xcode version. If you upgrade Xcode, update `workloadVersion` in `global.json` to a matching workload set.

### Build and run

```sh
git clone https://github.com/matmss/UnitTesting.git
cd UnitTesting
dotnet workload install maui-android maui-ios

# Android, on a running emulator or connected device
dotnet build UnitTesting/UnitTesting -t:Run -f net10.0-android

# iOS simulator
dotnet build UnitTesting/UnitTesting -t:Run -f net10.0-ios
```

## License

This project is licensed under the [MIT License](LICENSE).
