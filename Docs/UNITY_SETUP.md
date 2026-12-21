# Unity / Android Project Setup

## Project baseline
- Unity Editor: **2022.3.62f1 LTS** (pinned in ProjectSettings/ProjectVersion.txt).
- Project folder: `UnityProject`.
- Render pipeline: built-in 3D for the initial prototype.
- Android package ID: `com.rahgeer.laserwars`.
- Orientation: landscape; minimum Android API currently set to 23.
- Install Android Build Support, Android SDK/NDK Tools and OpenJDK through Unity Hub.

## Open the project
1. In Unity Hub choose **Add** and select the repository's `UnityProject` folder.
2. Open with Unity 2022.3.62f1.
3. Let Unity resolve packages and import assets.
4. Open `Assets/Scenes/Bootstrap.unity`; it is the first scene in Build Settings.

## Current scene status
The Bootstrap scene contains a Main Camera, Audio Listener, Directional Light and GameSession object. It is a starting scene, not a finished playable level. Gameplay prefabs, UI wiring, arena geometry and input setup remain to be added.

## Gameplay wiring still required
- Create a player prefab with CharacterController, PlayerMotor, PlayerHealth, Camera child and LaserWeapon.
- Create target and projectile prefabs with the appropriate colliders and TargetHealth / LaserProjectile scripts.
- Add a Canvas and mobile joystick/look/fire controls; connect them to TouchInputBridge.
- Place bot prefabs with UnrankedBot and assign the player Transform.
- Bot-only practice must never award rank, XP, leaderboard points, RC, materials, crates or achievement progress.

## AR and networking
AR Foundation, ARCore XR Plugin, XR Plug-in Management, camera permission flow, LAN transport and live camera sharing are not installed or implemented yet. Add and test these as separate milestones; do not claim ARCore support on a phone until checked against Google's supported-device list and tested on the actual device. Camera sharing must be opt-in on both devices, show a clear active indicator, and stop immediately when either player exits.

## Android build
Use File → Build Settings → Android, select ARM64, and build after all compile errors are resolved. A successful repository commit is not an APK build. The repository does not yet contain a configured licensed Unity CI runner or Android build workflow.


## GitHub Actions APK automation
The repository now has `.github/workflows/android-apk.yml`. It runs on pushes to `main` and can also be started manually from the Actions tab. Before it can build, add these repository Actions secrets under **Settings → Secrets and variables → Actions → New repository secret**:
- `UNITY_LICENSE`: the complete Unity license file contents.
- `UNITY_EMAIL`: Unity account email.
- `UNITY_PASSWORD`: Unity account password (only if required by the chosen GameCI licensing flow).

Do not paste license contents or account passwords into chat or commit them into the repository. If the Unity license secret is absent, the workflow intentionally stops before building. When successful, the APK is uploaded as the artifact named `Rahgeer-Laser-Wars-Android-APK`.
