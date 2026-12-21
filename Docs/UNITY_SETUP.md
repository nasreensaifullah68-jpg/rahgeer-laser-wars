# Unity / Android Setup

## Create project
- Unity LTS, template: 3D (URP).
- Add Android Build Support, SDK/NDK and OpenJDK via Unity Hub.
- Set package identifier to `com.rahgeer.laserwars`.
- Set minimum Android API according to the chosen Unity and AR Foundation versions; verify on target device.

## Add source
Copy `UnityProject/Assets/Scripts` into the Unity project's `Assets/Scripts` directory.

## Scene wiring
Create a scene named `Bootstrap`:
1. Add a Capsule or character controller and attach `PlayerMotor`.
2. Add a child Camera and assign it to `PlayerMotor`.
3. Add a Canvas with a Fire button; wire Pointer Down to `LaserWeapon.Fire` or call it from the input system.
4. Add a target object with a Collider and `TargetHealth`.
5. Add an empty GameObject with `GameSession`.
6. Add a projectile prefab with a trigger collider and `LaserProjectile`.

## AR setup
Install AR Foundation and ARCore XR Plugin through Package Manager. Configure XR Plug-in Management for Android and enable ARCore. Create a separate AR scene with AR Session, XR Origin / AR camera and AR plane manager. Add camera permission handling and test on a certified ARCore device. The sample scripts here do not yet implement full AR placement.

## Android build
Switch Build Settings to Android, choose ARM64, set orientation to landscape, enable IL2CPP if required by selected packages, then Build. Install and test on-device. A successful repository commit is not the same as a successful APK build.