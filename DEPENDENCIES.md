# Dependencies and setup

External binaries are obtained locally and are excluded from Git and source archives.
All build reference DLLs belong directly in the repository's `.external/` root.
They are not copied into the build output or bundled with SurvivalBody releases.

## Tested baseline and downloads

These are the versions used for the current build and live tests, rather than a
promise that every newer or older version is compatible.

| Component | Tested version | Download / source | Needed for |
| --- | --- | --- | --- |
| The Long Dark, Windows x64 | 2.61, build 191146 | Your installed game, e.g. [Steam](https://store.steampowered.com/app/305620/The_Long_Dark/) | Playing; generating game bindings for compilation |
| MelonLoader, Windows x64 | 0.7.2 | [Release](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.2), asset `MelonLoader.0.7.2.x64.zip`; alternatively use the [installer](https://github.com/LavaGang/MelonLoader.Installer/releases) and select 0.7.2 | Loading the mod; four build assemblies |
| ModSettings | 2.2.6 | [Release](https://github.com/DigitalzombieTLD/ModSettings/releases/tag/v2.2.6), asset `ModSettings.dll` | Settings menu; compilation |
| ModData | 1.6.5 | [Release](https://github.com/monsieurmeh/ModData/releases/tag/v1.6.5), asset `ModData.dll` | Per-save simulation state; compilation |
| .NET Desktop Runtime, Windows x64 | 6.0.36 | [.NET 6 downloads](https://dotnet.microsoft.com/en-us/download/dotnet/6.0), Desktop Runtime x64 installer | Running the tested loader setup |
| .NET SDK | 10.0.109 used locally | [.NET SDK downloads](https://dotnet.microsoft.com/en-us/download/dotnet/10.0), Windows x64 SDK | Building only |

The project targets `net6.0` even when built with a newer SDK. Install the SDK,
not just the runtime, to obtain `dotnet build`. Restore may download .NET 6
reference packs into the normal NuGet cache; those machine-managed packs are not
stored in this repository. .NET 6 is an upstream end-of-support runtime retained
here for compatibility with the tested loader setup.

## Playing the mod

1. Locate the directory containing `tld.exe`. This is the game directory, not
   the Hinterland save directory under AppData.
2. Install the x64 .NET runtime and MelonLoader 0.7.2 for that executable. For
   manual installation, extract the complete x64 loader ZIP into the game directory.
3. Launch the game once and let MelonLoader finish its initial setup and IL2CPP
   binding generation, then close the game.
4. Put `ModSettings.dll` 2.2.6 and `ModData.dll` 1.6.5 in `<game>/Mods/`.
5. Download the SurvivalBody binary release and place `SurvivalBody.dll` in
   `<game>/Mods/`. Keep its accompanying license notices with the installation.
6. Launch the game and confirm all three mods appear in
   `<game>/MelonLoader/Latest.log`. Open **Options > Mod Settings > SurvivalBody**.

No SDK or `.external/` directory is required to play a binary release. SurvivalBody
exports its JSON defaults into `<game>/Mods/SurvivalBody/` on first launch.

## Building from a fresh checkout

First complete the game/loader/dependency installation above and install the .NET
SDK. With the game closed, create `.external/` at the repository root and copy:

| Installed source | Repository destination | Files |
| --- | --- | ---: |
| `<game>/MelonLoader/Il2CppAssemblies/*.dll` | `.external/<same filename>` | 142 in the tested game bindings |
| `<game>/MelonLoader/net6/MelonLoader.dll` | `.external/MelonLoader.dll` | 1 |
| `<game>/MelonLoader/net6/0Harmony.dll` | `.external/0Harmony.dll` | 1 |
| `<game>/MelonLoader/net6/Il2CppInterop.Common.dll` | `.external/Il2CppInterop.Common.dll` | 1 |
| `<game>/MelonLoader/net6/Il2CppInterop.Runtime.dll` | `.external/Il2CppInterop.Runtime.dll` | 1 |
| `<game>/Mods/ModSettings.dll` | `.external/ModSettings.dll` | 1 |
| `<game>/Mods/ModData.dll` | `.external/ModData.dll` | 1 |

Use the **generated** `Il2CppAssemblies` DLLs, not raw native game binaries or
an unrelated game's Unity assemblies. Harmony and Il2CppInterop come from the
same installed loader; separate NuGet versions are not needed. The game bindings
are generated from your own installation rather than downloaded from this repository.

From the repository root, edit the game path and run:

```powershell
$gameDir = 'D:\Games\Steam\steamapps\common\TheLongDark'
$externalDir = Join-Path (Get-Location) '.external'
New-Item -ItemType Directory -Path $externalDir -Force | Out-Null
Get-ChildItem -LiteralPath (Join-Path $gameDir 'MelonLoader/Il2CppAssemblies') -Filter '*.dll' |
    Copy-Item -Destination $externalDir
foreach ($name in @('MelonLoader.dll', '0Harmony.dll', 'Il2CppInterop.Common.dll', 'Il2CppInterop.Runtime.dll')) {
    Copy-Item -LiteralPath (Join-Path $gameDir "MelonLoader/net6/$name") -Destination $externalDir
}
foreach ($name in @('ModSettings.dll', 'ModData.dll')) {
    Copy-Item -LiteralPath (Join-Path $gameDir "Mods/$name") -Destination $externalDir
}
dotnet build ./SurvivalBody.sln -c Release
```

The output is `src/SurvivalBody/bin/Release/net6.0/SurvivalBody.dll`. To deploy your
build, close the game and copy that DLL into `<game>/Mods/`. Building does not
automatically deploy or launch the game. Compilation uses the local copies only;
no absolute game path or `Local.Game.props` is required.

After changing game or loader versions, regenerate bindings and replace the old
local reference set as a unit. The filename inventory below records the tested
2.61 setup; updates may change it and require integration remapping.

## Local downloads versus build references

Installers and ZIPs may be cached under `.external/`, but are not compilation
inputs. The existing local cache contains the following optional downloads:

| Cached file | Source / purpose |
| --- | --- |
| `MelonLoader/MelonLoader.0.7.2.x64.zip` | MelonLoader release linked above; full installation package |
| `MelonLoader/MelonLoader.Installer.exe` | MelonLoader installer; alternative to manual extraction |
| `Runtime/windowsdesktop-runtime-6.0.36-win-x64.exe` | Microsoft .NET 6 Desktop Runtime installer |
| `Mods/ModSettings.dll` | Cached download; compilation uses the copy directly in `.external/` |
| `Mods/ModData.dll` | Cached download; compilation uses the copy directly in `.external/` |

Downloading or caching an installer does not install its runtime. Run installers
normally on the development or gaming machine. Installed game/runtime files remain
in their installation directories; `.external/` contains only local build copies
and optional download caches.

## Binary releases and source archives

Keep compiled output out of source control. Publish a GitHub Release ZIP containing
`SurvivalBody.dll`, `LICENSE`, `THIRD_PARTY_NOTICES.md`, and the gameplay screenshot
`survivalbody-gameplay-hud.png`; players obtain the
external dependencies separately using the links above. The default JSON tables
are embedded in the mod and exported automatically.

Use a Git source archive for source distribution. Do not ZIP the entire working
directory: that would include ignored local dependencies, build output and IDE files.
No external game, loader, dependency or runtime binaries belong in source releases.

## Complete build-reference inventory

Every filename below is relative to `.external/`. A fresh source checkout is
expected to lack these binaries. The six framework/mod DLLs are:

| File | Tested assembly version | Obtain from |
| --- | --- | --- |
| `MelonLoader.dll` | 0.7.2.0 | Installed MelonLoader `net6/` |
| `0Harmony.dll` | 2.10.2.0 | Installed MelonLoader `net6/` |
| `Il2CppInterop.Common.dll` | 1.5.1.0 | Installed MelonLoader `net6/` |
| `Il2CppInterop.Runtime.dll` | 1.5.1.0 | Installed MelonLoader `net6/` |
| `ModSettings.dll` | 2.2.6.0 | ModSettings release |
| `ModData.dll` | 1.6.5.0 | ModData release |

The remaining 142 DLLs all come from `<game>/MelonLoader/Il2CppAssemblies/`:

```text
Assembly-CSharp-firstpass.dll
Assembly-CSharp.dll
Il2CppAk.Wwise.Api.WAAPI.dll
Il2CppAK.Wwise.Unity.API.dll
Il2CppAK.Wwise.Unity.API.WwiseTypes.dll
Il2CppAK.Wwise.Unity.Logging.dll
Il2CppAK.Wwise.Unity.MonoBehaviour.dll
Il2CppAK.Wwise.Unity.Timeline.dll
Il2CppAmazingAssets.TerrainToMesh.dll
Il2CppAmplifyBloom.Runtime.dll
Il2CppCameraPath3.Runtime.dll
Il2Cppcom.rlabrecque.steamworks.net.dll
Il2CppDelaunayER.dll
Il2CppEasyRoads3Dv3.dll
Il2CppFluffyUnderware.DevTools.dll
Il2CppGalaxyCSharp.dll
Il2CppHint.MeshToSDFBaker.Runtime.dll
Il2CppHOTween.dll
Il2CppInfinityCode.MeshToTerrain.Runtime.dll
Il2CppLibTessDotNet.dll
Il2CppMegaWire.Runtime.dll
Il2CppMeshBaker.Runtime.dll
Il2CppMono.Security.dll
Il2Cppmscorlib.dll
Il2CppNewtonsoft.Json.dll
Il2CppProCore.QuickBrush.Runtime.dll
Il2CppRewindTools.Shared.Runtime.dll
Il2CppRewired_Core.dll
Il2CppRewired_Windows_Functions.dll
Il2CppRewired_Windows.dll
Il2CppSimpleLightProbePlacer.Runtime.dll
Il2CppSimpleWaypointSystem.Runtime.dll
Il2CppSuperSplines.Core.dll
Il2CppSystem.Configuration.dll
Il2CppSystem.Core.dll
Il2CppSystem.Data.dll
Il2CppSystem.dll
Il2CppSystem.Drawing.dll
Il2CppSystem.Numerics.dll
Il2CppSystem.Runtime.Serialization.dll
Il2CppSystem.Xml.dll
Il2CppSystem.Xml.Linq.dll
Il2CppTaskThreads.dll
Il2CppTerrainFormer.Runtime.dll
Il2CppTerrainMountainRoadMaker.Runtime.dll
Il2CppTLD.Addressables.dll
Il2CppTLD.Encryption.dll
Il2CppTLD.Game.Events.Runtime.dll
Il2CppTLD.GameplayTag.dll
Il2CppTLD.IntBackedUnit.dll
Il2CppTLD.IO.dll
Il2CppTLD.Logging.dll
Il2CppTLD.OptionalContent.dll
Il2CppTLD.PDID.dll
Il2CppTLD.Platform.dll
Il2CppTLD.Profiling.dll
Il2CppTLD.RuntimeTest.dll
Il2CppTLD.SaveState.dll
Il2CppTLD.Serialization.dll
Il2CppTLD.Stats.dll
Il2CppTLD.TimeLib.dll
Il2CppTLD.Trial.dll
Il2CppTLD.UserGeneratedContent.dll
Il2CppToolBuddy.ArraysPooling.dll
Il2CppToolBuddy.Curvy.dll
Il2CppToolBuddy.Curvy.Examples.dll
Il2CppToolBuddy.Dependencies.VectorGraphics.dll
Il2CppTotalBaker.Runtime.dll
Il2CppUniStorm.Runtime.dll
Il2Cppuniumlib.dll
Il2CppVolumetricObjects.Runtime.dll
Unity.Addressables.dll
Unity.AI.Navigation.dll
Unity.Analytics.DataPrivacy.dll
Unity.Burst.dll
Unity.Burst.Unsafe.dll
Unity.Collections.dll
Unity.Mathematics.dll
Unity.MemoryProfiler.dll
Unity.Microsoft.GDK.dll
Unity.RenderPipelines.Core.Runtime.dll
Unity.ResourceManager.dll
Unity.ScriptableBuildPipeline.dll
Unity.Services.Analytics.dll
Unity.Services.Core.Configuration.dll
Unity.Services.Core.Device.dll
Unity.Services.Core.dll
Unity.Services.Core.Environments.Internal.dll
Unity.Services.Core.Internal.dll
Unity.Services.Core.Registration.dll
Unity.Services.Core.Scheduler.dll
Unity.Services.Core.Telemetry.dll
Unity.Services.Core.Threading.dll
Unity.TextMeshPro.dll
Unity.Timeline.dll
UnityEngine.AccessibilityModule.dll
UnityEngine.AIModule.dll
UnityEngine.AndroidJNIModule.dll
UnityEngine.AnimationModule.dll
UnityEngine.AssetBundleModule.dll
UnityEngine.AudioModule.dll
UnityEngine.ClothModule.dll
UnityEngine.CoreModule.dll
UnityEngine.DirectorModule.dll
UnityEngine.dll
UnityEngine.GridModule.dll
UnityEngine.HierarchyCoreModule.dll
UnityEngine.ImageConversionModule.dll
UnityEngine.IMGUIModule.dll
UnityEngine.InputForUIModule.dll
UnityEngine.InputLegacyModule.dll
UnityEngine.InputModule.dll
UnityEngine.JSONSerializeModule.dll
UnityEngine.ParticleSystemModule.dll
UnityEngine.Physics2DModule.dll
UnityEngine.PhysicsModule.dll
UnityEngine.PropertiesModule.dll
UnityEngine.ScreenCaptureModule.dll
UnityEngine.SharedInternalsModule.dll
UnityEngine.SpriteShapeModule.dll
UnityEngine.StreamingModule.dll
UnityEngine.SubsystemsModule.dll
UnityEngine.TerrainModule.dll
UnityEngine.TerrainPhysicsModule.dll
UnityEngine.TextCoreFontEngineModule.dll
UnityEngine.TextCoreTextEngineModule.dll
UnityEngine.TextRenderingModule.dll
UnityEngine.TilemapModule.dll
UnityEngine.UI.dll
UnityEngine.UIElementsModule.dll
UnityEngine.UIModule.dll
UnityEngine.UnityAnalyticsCommonModule.dll
UnityEngine.UnityAnalyticsModule.dll
UnityEngine.UnityWebRequestAssetBundleModule.dll
UnityEngine.UnityWebRequestModule.dll
UnityEngine.UnityWebRequestTextureModule.dll
UnityEngine.UnityWebRequestWWWModule.dll
UnityEngine.VFXModule.dll
UnityEngine.VideoModule.dll
UnityEngine.VRModule.dll
UnityEngine.WindModule.dll
UnityEngine.XRModule.dll
```
