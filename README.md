# UnitTesting

A cross-platform mobile app for Android and iOS, built with C# and Xamarin.Forms.

> **Status:** early stage. The app is currently the default Xamarin.Forms template with a single welcome page. There are no unit tests yet.

## Tech stack

| | Version |
|---|---|
| Xamarin.Forms | 5.0.0.2196 |
| Xamarin.Essentials | 1.7.0 |
| Shared library | .NET Standard 2.0 |
| Android | Minimum API 21 (5.0), target API 31 (12) |
| iOS | Minimum 8.0 |

## Project structure

```
UnitTesting.sln
UnitTesting/
├── UnitTesting/           Shared code and XAML pages
├── UnitTesting.Android/   Android app
└── UnitTesting.iOS/       iOS app
```

The shared UI starts in `App.xaml.cs`, which opens `MainPage.xaml`.

## Getting started

### Requirements

- Visual Studio with the Xamarin mobile development tools
- Android SDK Platform 31, for the Android app
- A Mac with Xcode, for the iOS app

### Run the app

1. Clone the repository:

   ```sh
   git clone https://github.com/matmss/UnitTesting.git
   ```

2. Open `UnitTesting.sln` in Visual Studio and restore the NuGet packages.
3. Set `UnitTesting.Android` or `UnitTesting.iOS` as the startup project.
4. Choose an emulator, simulator or device, then run.

## Xamarin support

Microsoft ended support for Xamarin on May 1, 2024. Its successor is [.NET MAUI](https://learn.microsoft.com/dotnet/maui/), and Microsoft provides a [migration guide](https://learn.microsoft.com/dotnet/maui/migration/).

## License

This project is licensed under the [MIT License](LICENSE).
