# Quality of Cvstodia

`Quality of Cvstodia` is a Blasphemous 1 Mod built with ModdingAPI. It can read/write in-game assets without decompiling/repacking. The Mod keeps the existing `Blasphemous.QualityOfCvstodia.QualityOfCvstodia` entry type, derives from `BlasMod`, and uses the existing `OnInitialize` hook. The repository is organized around the root `Blasphemous.QualityOfCvstodia.slnx` solution, which builds the nested Mod project, a `net48` xUnit Automated Test Project, and a separate `net35` Verification Mod.

## Requirements

### Development prerequisites

- Windows
- .NET SDK 10
- Git and an authenticated GitHub remote with permission to push release tags

Verify the SDK in PowerShell:

```powershell
dotnet --version
```

The first version number must be `10`.

### In-game testing prerequisites

- Blasphemous 1
- BepInEx installed for Blasphemous 1
- Blasphemous ModdingAPI 3.0.1

These requirements apply only to manual in-game testing. The Automated Test Project does not require Blasphemous, Unity, or BepInEx.

## Build and test

Run these commands from the repository root in order:

```powershell
dotnet restore Blasphemous.QualityOfCvstodia.slnx
dotnet build Blasphemous.QualityOfCvstodia.slnx --no-restore
dotnet test Blasphemous.QualityOfCvstodia.slnx --no-build
```

The main Mod project is `Blasphemous.QualityOfCvstodia/Blasphemous.QualityOfCvstodia.csproj`. It targets `net35`, produces `QualityOfCvstodia.dll`, and uses `Blasphemous.ModdingAPI` `3.0.1` with `Blasphemous.GameLibs` `4.0.67`.

The Automated Test Project is `Blasphemous.QualityOfCvstodia.Tests/Blasphemous.QualityOfCvstodia.Tests.csproj`, a `net48` xUnit project that references the real `net35` Mod assembly. It verifies the assembly and generated Mod metadata, the public entry type, and the BepInEx dependency version without starting the game.

The formatting helper changes tracked source files, so review and commit any resulting changes deliberately:

```powershell
.\dotnet_format.bat
```

It detects the root `.sln` or `.slnx` solution before applying whitespace and style fixes. Pass a solution or project path as its first argument when more than one exists.

CI formatting verification is read-only validation and fails when it would change files. Run these commands after restore:

```powershell
dotnet format whitespace Blasphemous.QualityOfCvstodia.slnx --no-restore --verify-no-changes
dotnet format style Blasphemous.QualityOfCvstodia.slnx --no-restore --severity warn --verify-no-changes
```

## Dedicated Prie Dieu interaction

The opt-in dedicated Prie Dieu binding is disabled by default, including for older configurations without the toggle. The Mod reads both settings once during startup from the existing ModdingAPI files and does not add a settings screen, runtime capture, watcher, or hot reload. Restart the game after editing either file. Normal shutdown can overwrite configuration edits made while the game is running.

Enable the feature in `Modding/config/Quality of Cvstodia.cfg`:

```json
{
  "EnableDedicatedPrieDieuBinding": true
}
```

The dedicated key is registered through the existing custom-keybinding facility in `Modding/keybindings/Quality of Cvstodia.txt`. Its default entry is:

```text
PrieDieuInteract: W
```

Rebind it with a Unity `KeyCode` name such as `E`, `LeftShift`, or `Mouse0`. ModdingAPI creates and normalizes this file at startup; malformed recognized entries log an error and use the default, while unknown mappings are ignored.

When the feature is off, general Interact activates both first-use and already-lit Prie Dieu shrines and all prompts remain vanilla. When it is on, only the dedicated keyboard or mouse key activates an eligible Prie Dieu; general Interact from keyboard or controller is rejected for shrines, while other interactables keep using general Interact and ignore the dedicated key. The shrine prompt shows the active dedicated binding even when a controller is active, using the native keyboard layout glyph when one exists and a readable key name otherwise. The binding is additive: overlapping the general Interact key, movement, or another action neither suppresses that action nor adds conflict rejection or warnings. Vanilla shrine eligibility guards and activation, saving, reuse, menu, and fast-travel behavior are preserved.

The Automated Test Project verifies the effective-binding policy and keybinding reader without starting the game. Integration and prompt rendering still require manual in-game acceptance with Blasphemous 1, BepInEx, and Blasphemous ModdingAPI 3.0.1.

## Development deployment

Development deployment is opt-in and is disabled by default. To copy the Mod into an existing game Modding folder, provide both deployment properties and quote the folder path:

```powershell
dotnet build Blasphemous.QualityOfCvstodia.slnx -p:DeployToGame=true -p:DevFolder="C:\path\to\Blasphemous\Modding"
```

The target Modding folder must already exist. Files are copied only when deployment is enabled, a path is provided, and the target folder exists; otherwise the build can succeed without copying anything. A default build does not touch the game directory.

After the build, visually confirm that `plugins/QualityOfCvstodia.dll` and the expected resources are present under the target folder. A successful command does not by itself prove that deployment copied the current artifacts.

## Resources and Mod Package

Place resources for the Mod under `resources/` at the repository root; every file under `resources/` is packaged with its path relative to that directory, including `.gitkeep` when `resources/` is otherwise empty. This migration does not add a `resources/` directory or `.gitkeep`.

A build of the main solution creates the Mod Package at `publish/QualityOfCvstodia.zip` and also exports the same contents to `publish/QualityOfCvstodia/`. The package contains `plugins/QualityOfCvstodia.dll` as the Mod entry assembly and the resource files with their relative directory layout preserved. Automated Test Project outputs, Verification Mod outputs, and dependency DLLs are not included.

CI releases the same `publish/QualityOfCvstodia.zip` package that the documented local build produces.

## Verification Mod

`Blasphemous.QualityOfCvstodia.TestMod/Blasphemous.QualityOfCvstodia.TestMod.csproj` is a separate `net35` project with Mod ID `Blasphemous.QualityOfCvstodia.TestMod`, title `Quality of Cvstodia Test`, author `NewbieElton`, and version `0.1.0`. Building the main solution also creates its archive at `Blasphemous.QualityOfCvstodia.TestMod/publish/Blasphemous.QualityOfCvstodia.TestMod.zip`. That archive contains both `plugins/Blasphemous.QualityOfCvstodia.TestMod.dll` and `plugins/QualityOfCvstodia.dll`.

To check in game, close Blasphemous, extract the Verification Mod archive into the game Modding folder, start the game, and look for `[Blasphemous.QualityOfCvstodia.TestMod] STARTUP_READY` in the BepInEx output. This startup check is manual in-game verification; the Automated Test Project does not prove that the game loads, links, or runs either plugin.

## CI and releases

Pull-request validation is defined by the local [Validate Pull Request workflow](.github/workflows/validate-pr.yml). Push validation for `main` is defined by the [Build workflow](.github/workflows/build.yml), tag handling is defined by the [Release workflow](.github/workflows/release.yml), and published-release notifications are defined by the [Discord workflow](.github/workflows/discord.yml).

The pull-request workflow runs on Windows with .NET 10 for every pull-request target branch on opened, `synchronize`, and `reopened`, including draft pull requests. It has no branch, path, or ignore filters and uses read-only repository permissions. Its `build-and-test` job restores the solution, builds in Release with `-p:DeployToGame=false`, runs the Automated Test Project, and relies on the existing Mod Package target during that build. Its `formatting` job independently enforces CRLF for tracked C# files, restores the solution, and performs the whitespace and style verification above without changing files. The jobs are independent and do not consume artifacts or results from another workflow run.

The Build workflow validates pushes to `main` and retains its checks: it restores the solution, builds in Release with game deployment disabled, runs tests, performs the read-only formatting verification above, and enforces CRLF line endings for tracked C# files.

An eligible SemVer tag, with or without a leading `v`, must point to a commit reachable from remote `main`. From a local `main` branch containing the target commit, publish that branch first, create the tag, and push the tag:

```powershell
git push origin main
git tag 1.2.3
git push origin 1.2.3
```

An eligible tag creates a draft release. If that tag already has a draft, the workflow replaces the asset in an existing draft. An already published release is refused. The draft contains only the main Mod Package. The optional NuGet and Discord integrations emit a warning and skip when their configuration is missing. No release tags, NuGet secrets, or Discord webhook configuration are part of this migration.
