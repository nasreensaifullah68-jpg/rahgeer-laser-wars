# Remaining Implementation Work

The scripts and docs in this repository are starter source, not a complete playable game.

## Required before first playable APK
- [ ] Create Unity URP project and commit its project settings / manifest
- [ ] Create Bootstrap, Lobby and 3D Arena scenes
- [ ] Create player, enemy, weapon and projectile prefabs
- [ ] Wire touch joystick, camera look, fire, reload and pause UI
- [ ] Add UI for health, score, difficulty and upgrade inventory
- [ ] Add age-gate screen and guest nickname UI
- [ ] Create fictional avatar models, rigs and animations
- [ ] Add map geometry, colliders, spawn points and lighting
- [ ] Add persistence for inventory, progression and settings
- [ ] Test on TECNO Spark 20C and fix issues

## AR mode
- [ ] Add compatible AR Foundation and ARCore package versions
- [ ] Create AR scene and XR Origin / AR Session
- [ ] Implement runtime ARCore support and permission checks
- [ ] Add plane detection, virtual hand/weapon, target spawning and virtual avatar rendering
- [ ] Verify no camera frame is recorded or transmitted by default

## Local multiplayer
- [ ] Select and pin compatible NGO / Unity Transport package versions
- [ ] Implement host/join flow and local IP discovery
- [ ] Implement manual IP fallback for hotspot client isolation
- [ ] Synchronize movement, virtual firing, health, respawn and score
- [ ] Host-authoritative hit validation and disconnect handling
- [ ] Test two physical Android phones on hotspot and router

## Release
- [ ] Run Unity compile and Android build
- [ ] Install APK on physical devices
- [ ] Test privacy, permissions, age gate and performance
- [ ] Only then publish a verified APK link and build status