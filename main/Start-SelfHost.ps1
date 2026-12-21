# Run the IDE outside build so Windows leaves the solution outputs writable.
# After opening MonoDevelop.sln, select DebugWin32 (Any CPU) and press F8.
$ErrorActionPreference = 'Stop'
$build = Join-Path $PSScriptRoot 'build'
$stage = Join-Path $PSScriptRoot '.vs\MonoDevelop\SelfHost'
$exe = Join-Path $stage 'bin\MonoDevelop.exe'

if (!(Test-Path -LiteralPath (Join-Path $build 'bin\MonoDevelop.exe'))) {
  throw 'Build MonoDevelop.sln with DebugWin32 | Any CPU before starting the IDE.'
}
if (Get-Process -Name MonoDevelop -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $exe }) {
  throw 'Close the self-hosted MonoDevelop window before refreshing its files.'
}

New-Item -ItemType Directory -Force -Path $stage | Out-Null
foreach ($folder in 'bin', 'AddIns', 'data') {
  $source = Join-Path $build $folder
  if (Test-Path -LiteralPath $source) {
    Copy-Item -LiteralPath $source -Destination $stage -Recurse -Force
  }
}

Start-Process -FilePath $exe -WorkingDirectory (Split-Path $exe) -ArgumentList "--new-window `"$PSScriptRoot\MonoDevelop.sln`""
