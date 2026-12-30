# UnitTesting

A minimal .NET MAUI starter app for Android and iOS. One C# and XAML codebase builds both apps.

## Purpose

This project is a small, working base to build a mobile app on. It has the platform setup, app icon, splash screen and pinned tool versions in place, and very little code to replace.

It currently shows a single static welcome page. It has no navigation, data or business logic.

The repository also has a small API test project, which is an example of testing a web API with NUnit and RestSharp. It calls the public [Swagger Petstore](https://petstore.swagger.io) API, not the app. **The app itself has no tests yet.**

The app began as the Xamarin.Forms template and was moved to .NET MAUI after [Xamarin support ended](https://dotnet.microsoft.com/platform/support/policy/xamarin) in May 2024.

## Project structure

```
.
├── UnitTesting.sln
├── global.json                   Pinned .NET SDK and workload versions
├── UnitTesting/UnitTesting.ApiTests/
│   └── PetstoreTests.cs          Creates a pet in the Petstore API and reads it back
└── UnitTesting/UnitTesting/      The app, a single MAUI project
    ├── UnitTesting.csproj        Target platforms, app IDs, version, icon and splash
    ├── MauiProgram.cs            Creates and configures the app
    ├── App.xaml(.cs)             App-wide resources, opens the first window
    ├── MainPage.xaml(.cs)        The welcome page
    ├── Platforms/
    │   ├── Android/              Activity, application class, manifest and colors
    │   └── iOS/                  Entry point, app delegate and Info.plist
    └── Resources/
        ├── AppIcon/              Source image for the app icons
        └── Splash/               Source image for the splash screen
```

### How the app starts

1. The platform code starts first: `MainApplication` on Android, `Program` and `AppDelegate` on iOS.
2. It calls `MauiProgram.CreateMauiApp()`, which sets up the app.
3. `App` opens a window containing `MainPage`.

Everything outside `Platforms/` is shared by both apps.

## Platforms and versions

| | Version |
|---|---|
| .NET SDK | 10.0.1xx, from 10.0.116 |
| .NET workload set | 10.0.108 |
| Android | Minimum 5.0 (API 21), target 16 (API 36) |
| iOS | Minimum 15.0 |

## Getting started

### Requirements

- .NET SDK 10.0.116 or a later 10.0.1xx patch
- **Android:** JDK 21 and Android SDK Platform 36
- **iOS:** a Mac with Xcode 26.3

Each iOS workload needs a specific Xcode version. If you use a different one, change `workloadVersion` in `global.json` to a matching workload set.

### Set up

Run every command from the repository root, so that .NET uses `global.json`:

```sh
git clone https://github.com/matmss/UnitTesting.git
cd UnitTesting
dotnet workload install maui-android maui-ios
```

### Run on Android

Start an emulator or connect a device, then:

```sh
dotnet build UnitTesting/UnitTesting -t:Run -f net10.0-android
```

### Run on the iOS simulator

1. If `xcode-select -p` doesn't point to Xcode, set its location for this terminal:

   ```sh
   export DEVELOPER_DIR=/Applications/Xcode.app/Contents/Developer
   ```

2. List the simulators and copy the ID of the one you want:

   ```sh
   xcrun simctl list devices available
   ```

3. Start it, and wait for the Home Screen to finish loading. Installing the app while the simulator is still starting can fail.

   ```sh
   SIMULATOR_ID=paste-the-id-here
   xcrun simctl boot $SIMULATOR_ID
   open -a Simulator
   ```

4. Build the app, then run it. On iOS, `-t:Run` doesn't build the app first.

   ```sh
   dotnet build UnitTesting/UnitTesting -f net10.0-ios
   dotnet build UnitTesting/UnitTesting -t:Run -f net10.0-ios -p:_DeviceName=:v2:udid=$SIMULATOR_ID
   ```

   The last command keeps running until you close the app.

## Running the API tests

These run directly on your computer, so you don't need an emulator or simulator. They do need an internet connection:

```sh
dotnet test UnitTesting/UnitTesting.ApiTests
```

The test creates a pet with a random ID, reads it back, checks its name and status, and then deletes it. The Petstore API is a shared demo service, so the test fails if the service is down.

## Making it your own

- **App ID:** replace the placeholder `com.companyname` IDs in `UnitTesting.csproj` before publishing. Android and iOS are set separately.
- **Name and version:** change `ApplicationTitle`, `ApplicationDisplayVersion` and `ApplicationVersion` in the same file.
- **Icon and splash screen:** replace the images in `Resources/`. They still use the Xamarin logo.
- **First page:** edit `MainPage.xaml`.

## License

[MIT](LICENSE)
