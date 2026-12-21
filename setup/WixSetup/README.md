# Building the MonoDevelop Windows installer

Run this from the repository root on Windows with the .NET SDK installed.

```powershell
dotnet build setup/WixSetup/WixSetup.wixproj -c Release
```

NuGet restores the WiX SDK and UI extension. The output is
`setup/WixSetup/bin/Release/MonoDevelop.msi`, an unsigned, per-machine x86 MSI.
The installer uses the file version of `main/build/bin/MonoDevelop.exe`.

## Preparing the application

The packaging command uses the existing Windows build. It includes the contents
of `main/build/bin`, `main/build/AddIns` and `main/build/data` recursively, except
for PDB files. Use a clean application build for distribution because any stale
files in these directories are included too. The installer's Release configuration
does not change the application configuration.

After editing `version.config`, rebuild the application first. For the development
configuration, run this from a Visual Studio Developer PowerShell at the repository root.

```powershell
MSBuild.exe main/MonoDevelop.sln /restore /m /p:RestorePackagesConfig=true /p:Configuration=DebugWin32 "/p:Platform=Any CPU"
```

The target computer needs .NET Framework 4.7.2 or later and GTK# 2.12 for Windows
(x86) registered by the Xamarin or Novell installer. Install these separately.
The MSI does not include Visual Studio build tools or .NET SDKs for user projects.
