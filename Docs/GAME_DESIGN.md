# RAHGEER LASER WARS — Game Design

## Core direction
An original Android laser-tag game with two modes:
1. **3D Arena** — third-person lobby/avatar customization and first-person or over-weapon combat in compact rural, farm, village-room and training-ground maps.
2. **AR Camera Battle** — live rear-camera passthrough, virtual laser weapon/gauntlet rendered at the bottom of the view, virtual enemies/targets and hit effects. The player's full 3D body is not shown in AR. The real camera image is not uploaded or recorded by default.

## Multiplayer requirement
The requested multiplayer is **local network only**:
- One phone creates a room and acts as host/server.
- Other phones join the host phone's Wi-Fi hotspot or the same Wi-Fi router.
- No public internet matchmaking and no cloud game server.
- Optional real-camera peer view: each player must deliberately enable camera sharing and approve the preview. Stream only over the local Wi-Fi network; show a clear camera-on indicator and one-tap stop control. No recording or saving by default. Camera video is separate from game hit detection.
- Both phones must be on the same local network. Hotspot client isolation can prevent discovery; if so, use the router or manually enter the host's local IP/port.
- A local-only match cannot connect friends in different countries or different networks. That would require internet or a VPN; do not silently enable internet matchmaking.

## Combat
- Real-time laser shots, hit validation, health, shields, respawn and score.
- Each player's weapon and health state synchronized on LAN.
- AI enemies for solo practice.
- Easy / Normal / Hard difficulty.
- Friendly-fire toggle and team mode.

## Maps
Initial small optimized maps: village courtyard, farm/field, indoor room and training yard. Use modular low-poly geometry, baked lighting, occlusion and texture atlases. Add map selection and random spawn points.

## Avatar and face
- Lobby avatar is a customizable 3D character.
- User can optionally take a selfie and use it as a face texture on their own local avatar.
- Provide crop/fit preview and delete/reset controls.
- Selfie remains local on device unless user explicitly exports it. In LAN matches, only a compressed avatar texture/thumbnail should be shared with other players after consent.

## Loot and upgrades
- Earn in-match materials and coins.
- Open supply crates using earned keys/materials (no paid loot requirement).
- Materials: alloy, energy cells, circuits, crystals.
- Upgrade weapon damage, fire rate, reload, magazine, shield and movement.
- Show upgrade cost and preview before spending.

## AR safety and compatibility
- Ask camera permission only when AR mode starts.
- Require ARCore-compatible device for world tracking; fallback to 3D mode otherwise.
- AR mode displays virtual targets only; do not instruct players to point lasers or weapons at real people.
- A friend's actual camera image may appear as a live visual preview only when both players consent. Never apply hit detection, damage, blood, wounds or physical-injury effects to the real camera image. All damage and hit reactions apply to fictional game avatars/targets only.
- A live video feed does not provide a 3D body model or reliable body tracking. A full-body game avatar must remain a separate fictional representation.

## Delivery truth
The repository is source and setup material. A finished APK requires Unity Editor, Android Build Support, package installation, scene/prefab wiring and physical-device testing. Do not claim completion before that happens.