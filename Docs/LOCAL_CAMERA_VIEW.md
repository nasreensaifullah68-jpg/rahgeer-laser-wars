# Optional Local Friend Camera View (AR)

## What the player asked for
When both friends play an AR match, one phone may show the other player's live camera view so the friend's real surroundings/person can appear on screen. This is **not** the same as automatically scanning the friend's real body into a 3D model.

## Safe implementation
- Default camera sharing is OFF.
- Both players must turn it ON and accept a clear consent prompt.
- Display a persistent camera-on indicator and a large Stop Sharing control.
- Send video only over the same local Wi-Fi/hotspot network; do not use cloud relays or public internet.
- Do not record, save or upload camera video.
- Keep the feed as a separate preview/AR panel. Do not attach hitboxes to real people in the camera image.
- Game shots, health loss and hit reactions affect only fictional game avatars and virtual targets.
- Do not add blood, wounds, injury overlays or realistic violence effects to the real video feed.
- If camera sharing is off, blocked or unsupported, show the friend's fictional 3D game avatar instead.

## Technical implementation still required
- Select a Unity-compatible WebRTC package or implement a local peer video transport.
- Establish peer connection signalling over the LAN host room (manual host IP fallback).
- Negotiate camera capture permission and resolution/frame rate limits.
- Configure video encoder to a mobile-friendly profile (start around 480p/15 fps; adapt after device tests).
- Handle Android camera permission, app pause/resume, camera contention with AR Foundation, disconnect and stop-sharing.
- Test on two physical phones; some hotspot implementations block peer-to-peer traffic.
- Do not claim this works until two-device testing succeeds.

## Important distinction
A camera stream shows the remote phone's live camera image. It does not automatically extract a person's body, create a volumetric 3D avatar, or accurately place them into the local room. True 3D reconstruction/body tracking would require a different and much more demanding capture pipeline.
