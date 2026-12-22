# Unity / Android Project Setup

## Project baseline
- Unity Editor: **2022.3.62f1 LTS**.
- Unity project folder: `UnityProject`.
- Android package ID: `com.rahgeer.laserwars`.
- Orientation: landscape.
- Install Android Build Support, Android SDK/NDK Tools and OpenJDK through Unity Hub.

## Open and validate
1. In Unity Hub choose **Add** and select the repository's `UnityProject` folder.
2. Open with Unity **2022.3.62f1**.
3. Allow Unity to resolve packages and import assets.
4. Open `Assets/Scenes/Bootstrap.unity` (the first enabled build scene).
5. Check the Console and resolve all compile errors before release.

## Current prototype scope
The Bootstrap scene starts the runtime practice prototype. It creates a basic arena, player controls, four roaming practice bots, difficulty selection (Easy / Normal / Hard), health and local score UI. This is an early prototype and has not yet been validated in the Unity Editor or on a physical Android device. Visual assets, audio, polished menus, and full gameplay balancing remain unfinished.

The offline practice mode is unranked. It must not award rank, XP, leaderboard points, RC, materials, crates or achievement progress.

## Not implemented yet
- AR Foundation / ARCore integration and device compatibility validation.
- Online or local-network multiplayer.
- Opt-in live camera sharing between two devices.
- Production-grade matchmaking, account system, anti-cheat, final art/audio and store release setup.

Do not describe these features as completed until they are implemented and tested on real devices.

## Android build in Unity
1. Open **File → Build Settings** and select **Android**.
2. Ensure the Android Build Support module, SDK, NDK and OpenJDK are installed.
3. Select ARM64 architecture in Player Settings.
4. Ensure `Bootstrap.unity` is enabled in the Scenes In Build list.
5. Build to `Builds/Android/RAHGEER-LASER-WARS.apk`.

A Git commit is not an APK build. The APK must be produced by Unity and verified by a successful build result.

## GitHub Actions APK automation
Workflow: `.github/workflows/android-apk.yml`.
It runs on pushes to `main` and supports manual runs from **Actions → Android APK → Run workflow**.

### Required repository secrets
In GitHub open **Settings → Secrets and variables → Actions → New repository secret** and add:
- `UNITY_LICENSE`: the complete contents of a valid Unity license file.
- `UNITY_EMAIL`: the Unity account email, if required by the selected GameCI licensing flow.
- `UNITY_PASSWORD`: only if required by that licensing flow.

The workflow cannot legally or technically create a Unity license on the user's behalf. If `UNITY_LICENSE` is missing or invalid, the build will stop before producing an APK. Never commit license contents or passwords to the repository or share them in chat.

When a run succeeds, download the artifact named **Rahgeer-Laser-Wars-Android-APK** from that run's page in GitHub Actions. The artifact is temporary (14-day retention), so download it promptly.
