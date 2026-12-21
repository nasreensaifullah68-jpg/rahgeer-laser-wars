# Hotspot / Wi-Fi LAN Multiplayer

## Intended player flow
1. Player A taps **Create Local Room** and becomes host.
2. Player A enables Android hotspot (or joins a Wi-Fi router) and shares its password privately.
3. Player B connects to that same hotspot/router.
4. Player B taps **Find Local Host**. If discovery is blocked, Player A reads the local IP shown in the room screen and Player B enters it manually.
5. Host starts match after players are ready.

## Network architecture
Use Unity Netcode for GameObjects with Unity Transport (UTP), configured for LAN IP/port. Host is authoritative for health, hit results, match score, loot rewards and player spawn. Clients send input/fire requests; host validates range, fire cooldown and line of sight.

## Important limits
- No internet matchmaking or cloud server is part of this design.
- Phones on different Wi-Fi networks/hotspots cannot connect directly.
- Some Android hotspot implementations isolate clients or block UDP discovery. Manual host IP entry or a normal Wi-Fi router may be needed.
- Android local-network permissions and firewall behaviour must be tested on target OS versions.
- Do not expose host port to the public internet.

## Unity packages
Install compatible versions of:
- Netcode for GameObjects
- Unity Transport
- Input System
- AR Foundation and ARCore XR Plugin (AR mode only)

Package versions must be selected to match the chosen Unity LTS release.