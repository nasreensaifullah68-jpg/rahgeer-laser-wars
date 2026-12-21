# Android Device Test Checklist

Target handset: TECNO Spark 20C (exact Android release and ARCore support must be verified on-device).

- [ ] Install development APK successfully.
- [ ] App launches without crash.
- [ ] 3D scene maintains stable frame rate.
- [ ] Touch movement and look controls respond correctly.
- [ ] Fire button spawns laser projectiles.
- [ ] Targets take damage and award score.
- [ ] Easy / Normal / Hard settings change target speed and incoming damage.
- [ ] Low / Medium graphics settings tested.
- [ ] Camera permission is requested only when AR mode is opened.
- [ ] AR session starts only on supported devices.
- [ ] Unsupported AR device receives clear fallback to 3D mode.
- [ ] Multiplayer tested on two separate phones over internet.
- [ ] Reconnect, leave-room and app-background behaviour tested.

Do not mark unchecked items as passed.