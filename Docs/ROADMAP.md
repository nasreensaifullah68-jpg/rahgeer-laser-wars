# Development Roadmap

## Milestone 1 — 3D core prototype
- First-person movement and camera look
- Laser weapon projectile and hit detection
- Target dummy health and score
- Easy / Normal / Hard difficulty
- Mobile touch controls and pause menu
- Low/Medium/High quality presets

## Milestone 2 — Android readiness
- URP mobile renderer and baked lighting
- Safe area UI, orientation and permission handling
- Device profiling on TECNO Spark 20C
- APK build, install and smoke test

## Milestone 3 — AR mode
- AR Foundation + ARCore
- Camera permission and AR session lifecycle
- Plane detection / raycast placement
- Virtual targets anchored in the detected environment
- Non-AR fallback for unsupported devices

## Milestone 4 — online friend matches
- Room code and invite flow
- Matchmaking and reconnect handling
- Server-authoritative score, health and hit validation
- Networked avatars and synchronized match state
- Requires internet and a configured networking backend

## Milestone 5 — content and polish
- More arenas, weapons, skins, missions and progression
- Accessibility, audio, tutorials and analytics opt-in
- Security, privacy and performance testing

## Difficulty design
- Easy: slower target movement, generous health and aim assistance
- Normal: balanced target movement and damage
- Hard: faster targets, higher damage and reduced assistance

## Release gate
Do not call a milestone complete until it is built and tested on a physical Android device.