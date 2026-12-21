# MonoDevelop-NG (_Next Generation_)

Welcome to the evolution of MonoDevelop v9.0!

_Sponsored by Suess Labs and Xeno Innovations, Inc._

## Forenote

This is an effort to get MonoDevelop open sourced again. It no longer uses Git Submodules to minimize lost/deleted repositories and is fully self-contained. Upgraded to use GtkSharp v3.x from the old deprecated packages.

> **PLEASE NOTE!**
>
> Forked from the latest **DotDevelop** (2023) and the last MonoDevelop commit on [2020-01-29](https://github.com/mono/monodevelop/commit/96b42aa0741af179a8e501f426b6ff5451c27264). This verion was refactored to compile / run again on Windows and Linux.
>

## Contributing

[Building from Source](Building.md)

## Discussion, Bugs, Patches

* [Submit Bugs and Patch Suggestions](https://github.com/SuessLabs/monodevelop-ng/issues/new)
* [Old DotDevelop Roadmap](https://github.com/dotdevelop/community/issues/9)

> Other Linux distributions/versions require different ways to acquire dependencies. Open a [new issue](https://github.com/SuessLabs/monodevelop-ng/issues) and point out which Linux distribution/version you use, so others might help.

# Outdated Readme from MonoDevelop:

## Directory organization

There are two main directories:

* `main`: The core MonoDevelop assemblies and add-ins (all in a single tarball/package).
* `extras`: Additional add-ins (each add-in has its own tarball/package).

## Compiling

Git checkouts include the [vendored dependencies](main/external/VENDORED.md).

If you are running a parallel mono installation, make sure to run all the following steps
while having sourced your mono installation script. (source path/to/my-environment-script)
See: [Parallel Mono Environments](https://www.mono-project.com/docs/compiling-mono/parallel-mono-environments/)

To compile execute:
`./configure ; make`

There are two variables you can set when running `configure`:

* The install prefix: `--prefix=/path/to/prefix`
  * To install with the rest of the assemblies, use:
  `--prefix="pkg-config --variable=prefix mono"`

* The build profile: `--profile=profile-name`
  * `stable`: builds the MonoDevelop core and some stable extra add-ins.
  * `core`: builds the MonoDevelop core only.
  * `all`: builds everything
  * `mac`: builds for Mac OS X

**PS:** You can also create your own profile by adding a file to the profiles directory containing a list of the directories to build.

Disclaimer: Please be aware that the 'extras/JavaBinding' and 'extras/ValaBinding' packages do not currently work. When prompted or by manually selecting them during the './configure --select' step, make sure they stay deselected. (deselected by default)

## Running

You can run MonoDevelop from the build directory by executing:
`make run`

## Debugging

You can debug MonoDevelop using Visual Studio (on Windows or macOS) with the
`main/MonoDevelop.sln` solution. Use the `DebugWin32` configuration on Windows and the
`DebugMac` configuration on macOS.

## Installing *(Optional)*

You can install MonoDevelop by running:
`make install`

Bear in mind that if you are installing under a custom prefix, you may need to modify your `/etc/ld.so.conf` or `LD_LIBRARY_PATH` to ensure that any required native libraries are found correctly.

_(It's possible that you need to install for your locale to be correctly set.)_

## Packaging for OS X

To package MonoDevelop for OS X in a convenient MonoDevelop.app
file, just do this after MonoDevelop has finished building (with
`make`): `cd main/build/MacOSX ; make app`.
You can run MonoDevelop: `open MonoDevelop.app` or build dmg package: `./make-dmg-bundle.sh`

## Dependencies

* [Windows](https://github.com/mono/md-website/blob/gh-pages/developers/building-monodevelop.md#prerequisites-and-source)
* [Unix](http://www.monodevelop.com/developers/building-monodevelop/#linux)

## Special Environment Variables

### BUILD_REVISION

> If this environment variable exists we assume we are compiling inside wrench.
> We use this to enable raygun only for 'release' builds and not for normal
> developer builds compiled on a dev machine with 'make && make run'.

## GTK3 on Windows

Build `main/MonoDevelop.sln` with `DebugWin32 | Any CPU` and start `MonoDevelop.Startup`.
The IDE targets .NET Framework 4.7.2 and runs as a 64-bit process on x64 Windows.
NuGet restores GtkSharp 3.24.24.95. Its build targets download the native GTK
3.24.24 runtime to `%LOCALAPPDATA%\Gtk\3.24.24`. For an offline installation,
place the extracted x64 GTK runtime (including its support directories) under
`main\build\bin\gtk3`. A GTK# 2 installation alone cannot provide GTK3.

The GTK2-only Stetic designer and its libraries remain in the source tree but
are excluded from this build. The GTK3 widget and editor changes adapt
[lytico's MonoDevelop GTK3 port](https://github.com/lytico/monodevelop/tree/9b7dbff98a73f5861ee9f4bdc106db5b72c8d4da).

## References

* **[MonoDevelop website](https://www.monodevelop.com/)**
* **[Gnome Human Interface Guidelines (HIG)](https://developer.gnome.org/hig/)**
* **[freedesktop.org standards](https://wiki.freedesktop.org/Specifications/)**
