# Project Clover

A 3D cozy adventure and life simulation game targeting iPhone first.

The first village art milestone is implemented. Read the [art pipeline and status](docs/design/ART_PIPELINE.md), the [Cursor handoff](docs/CURSOR_HANDOFF.md), and inspect the six [concept-art references](docs/design/concept-art/).

## Development baseline

- Unity **6000.6.11f1** (exact version in `ProjectSettings/ProjectVersion.txt`).
- Universal 3D template, URP 17.3.0, Input System, Unity Test Framework 1.6.0.
- The template provides mobile and desktop rendering profiles; iPhone defaults to the mobile quality profile.
- The startup scene is `Assets/Scenes/CloverVillage.unity`, containing the first reusable storybook asset set and village composition. Gameplay systems are not implemented yet.
- iPhone-only device target and IL2CPP scripting backend.
- Provisional bundle identifier: `com.cwsnodgras21.projectclover`. Confirm ownership and signing before distribution.

Open the repository root in Unity Hub with the pinned editor. Keep `Assets` (including `.meta` files), `Packages`, and `ProjectSettings` in Git. Generated caches, logs, builds, and test results are ignored. Never commit signing credentials.

## Automated verification on Windows

Close this project in the Unity Editor before running the commands. Other projects can remain open.

```powershell
# Compilation followed by separate EditMode and PlayMode suites:
pwsh -File ./scripts/Verify-Unity.ps1

# Individual checks:
pwsh -File ./scripts/Verify-Unity.ps1 -Task Compile
pwsh -File ./scripts/Verify-Unity.ps1 -Task EditMode
pwsh -File ./scripts/Verify-Unity.ps1 -Task PlayMode
```

The script locates the pinned editor in the standard Unity Hub installation directory. For a different location, pass `-UnityPath 'D:\Unity\Editor\Unity.exe'` or set `UNITY_EDITOR_PATH`. The default timeout is 20 minutes per invocation and can be changed using `-TimeoutMinutes`.

Logs and NUnit XML reports are written to `Artifacts/`. A nonzero editor exit code, timeout, missing completion marker, missing XML, failed suite, or suite with no passing tests fails the command. PlayMode retains a graphics device so future rendering tests can run. EditMode tests validate project setup; PlayMode loads the startup scene and checks its active main camera. These are infrastructure smoke tests, not gameplay or device-performance coverage.

To regenerate the village assets, Blender rabbit, previews, and verification results in one pass, close the project in Unity and run `pwsh -File ./scripts/Build-Village.ps1`.

## Playable village loop

Open `Assets/Scenes/CloverVillage.unity` and press Play. Move with WASD, arrow keys, a gamepad left stick, or a drag on the left side of a touch screen. Talk to Saffron outside the Bluebell shop with E, the gamepad south button, or the mobile Talk button. Saffron asks for the five floating clovers and awards a visible Daisy Pin when the errand is complete. Quest acceptance, individual collected clovers, the reward, and player position save automatically to `clover-save-v1.json` under Unity's persistent data directory. Dialogue branching and inventory are still future work.

Press Escape, the gamepad Start button, or the top-right pause button to resume, adjust sound, or start a new game. New Game requires a second confirmation before deleting saved village progress.

Unity must have a usable license for the account running the process. First import needs package-registry access and writable project/cache directories. Do not run multiple Unity processes against the same checkout. The installed standalone .NET SDK is not a substitute for Unity compilation.

## Browser

Merging to `main` publishes the playable page at https://projectclover-nine.vercel.app, the same way as [factory-reset](https://github.com/cwsnodgras21-lang/factory-reset). The job is `.github/workflows/web-release.yml`. See [deploy/web/README.md](deploy/web/README.md). Install Web Build Support for 6000.6.11f1 before the first build.

## iPhone build path

Install iOS Build Support for the exact pinned editor. It is already present on the initial Windows development machine.

```powershell
# Export an Xcode project; does not compile or sign an IPA:
pwsh -File ./scripts/Verify-Unity.ps1 -Task ExportIOS
```

The default output is `Builds/iOS`; override with `CLOVER_IOS_OUTPUT`. This switches the checkout's active build target to iOS. Final device compilation, signing, and deployment require a Mac with compatible Xcode and an Apple signing configuration. App Store/TestFlight distribution also requires the corresponding Apple Developer account setup. Do not assume a successful export proves the game runs on an iPhone.

## One-time configuration

The initial project settings are checked in. Reapply the initial product, iPhone, serialization, and build-scene settings only when intentionally resetting the baseline:

```powershell
pwsh -File ./scripts/Verify-Unity.ps1 -Task Configure
```

## CI adoption

The verification script is ready for a Windows runner with this exact Unity editor, a usable Unity license, and package access. Run it from an isolated checkout and retain `Artifacts/` even on failure. No remote runner, license secrets, signing credentials, or automatic GitHub Actions execution is provisioned by this baseline. Establish those before enabling hosted CI. Use a macOS build stage for final iPhone builds and test on a physical iPhone early.
