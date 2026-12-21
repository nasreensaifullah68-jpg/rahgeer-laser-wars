# RAHGEER LASER WARS

An original Android-first laser-tag game prototype. It does not copy another game's proprietary code, assets, branding or exact UI.

## Current status
This repository contains starter Unity C# scripts and implementation specifications. It is **not yet a complete Unity project or installable APK**. No successful Android build is claimed.

## Modes
- 3D arena with touch movement, laser firing, health and difficulty.
- AR camera mode concept with virtual hands/weapon and virtual targets.
- Optional consent-based camera preview between friends on the same local Wi-Fi/hotspot.
- Optional AR person-silhouette overlay concept; it is not guaranteed full 3D body tracking and requires compatible on-device segmentation/pose tracking.
- Local Wi-Fi host/join multiplayer only. No public internet matchmaking.

## Economy
- **Rahgeer Credits (RC)** are the game's own premium-style currency.
- Starter RC and match rewards are free in this prototype.
- Crates use RC and award materials/cosmetic tokens. Exact drop odds must be displayed.
- Real-money purchases are disabled and not implemented. Future paid top-ups need Google Play Billing and server-side verification. Paid randomized crates are not planned.

## Setup
See Docs/UNITY_SETUP.md, Docs/ROADMAP.md and Docs/ECONOMY_AND_AR_BODY.md. A Unity LTS installation with Android Build Support is required to create an APK.

## Device
Initial target: TECNO Spark 20C-class Android. ARCore support and performance must be verified on the actual phone. The 3D mode must remain available as fallback.
