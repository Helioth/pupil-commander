# Building

## What you need

- The .NET SDK, or Visual Studio 2022 with the *.NET desktop development* workload. Versions 1.3.0 and 1.3.1 were built with the SDK 7.0.410; the others were not tried.
- An internet connection for the first build, which downloads the packages from nuget.org.

You do not need the developer pack of .NET Framework 4.8: a package provides its reference files.

## With the command line

From the folder of the repository:

```
dotnet build -c Release PupilCommander.sln
```

The program is then in `src/PupilCommander/bin/Release/net48/`. Copy the whole folder to install it.

This also works on Linux: versions 1.3.0 and 1.3.1 were built there.

## With Visual Studio

Open `PupilCommander.sln` and build the *Release* configuration.

## Running it

Windows 10 (since May 2019) and Windows 11 already contain .NET Framework 4.8 or 4.8.1. On an older Windows, install it first.

On Linux, the program starts under Wine with Wine Mono. The text of some buttons is not drawn there.

## Packages and libraries

| Component | Version | Used for |
| --- | --- | --- |
| `Microsoft.NETFramework.ReferenceAssemblies` | 1.0.3 | Building only |
| `System.Data.SQLite.Core` | 1.0.119 | Database |
| `System.Resources.Extensions` | 8.0.0 | Pictures of the windows |
| `lib/Labrute.Inventory.dll` | 1.0.0.0 | Future of the brutes; not available as a package |

## Making a new version

1. Change `<Version>` in `src/PupilCommander/PupilCommander.vbproj`. It is the only place where the number is written.
2. Add the changes at the top of `src/PupilCommander/VersionHistory.txt`, which the program shows in **Tool > Version history**.
3. Build with `-p:DebugType=none`, so that the program does not contain the paths of your computer. Put the output folder in a ZIP file with the licence, the credits, the original manual and a short text that explains how to start the program.
4. Start the program from the extracted ZIP file.
5. Change the name of the ZIP file in `README.md`, then publish it as a release on GitHub.
