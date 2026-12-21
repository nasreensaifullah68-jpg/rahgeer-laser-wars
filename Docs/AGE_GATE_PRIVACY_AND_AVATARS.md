# Age Gate, Guest Profiles and Avatar Safety

## Age access gate
- On first launch show a clear age screen: "This game is intended for adults aged 18 and over."
- Buttons: "I am 18 or older" and "I am under 18".
- If under 18 is selected, do not enter gameplay; show a polite notice that this version is restricted to adults and provide an Exit button.
- Store only the local consent flag and age-gate result needed for the session. Do not collect date of birth, legal name or identity documents in this prototype.
- A self-declared age gate is not strong age verification. Before public release, obtain legal review for target countries and implement a compliant age-assurance method if required. Do not claim that a simple button proves age.

## Guest login (initial version)
- No Google sign-in or external account connection in the first prototype.
- Let a player choose a local nickname and avatar.
- Save settings and progression locally on the device.
- LAN room uses a temporary session nickname and random session ID; no personal account details are required.
- Google sign-in can be added later only after OAuth configuration, privacy policy and consent flow.

## Avatar in AR camera mode
- Render a fictional, game-generated full-body teammate/opponent avatar in the camera view when the other player is in the same LAN match.
- Do not claim to show the remote player's real body. Without an external camera/video feed or body-tracking hardware, the game only knows the remote player's game avatar and game position.
- The avatar may be posed holding a virtual phone/controller and virtual laser-tag blaster.
- All shots, damage, hit reactions and health changes apply only to the game avatar and game state. Never represent the real person's physical body as being harmed.
- Do not record or transmit camera frames by default. Do not use face/body imagery without explicit consent.
- For an optional face photo on the lobby avatar, keep it local by default and show a separate consent step before sharing it over LAN.

## Content and safety
- Use fictional laser-tag effects, energy bolts and non-graphic hit feedback.
- No blood, wounds, gore or realistic injury simulation.
- Add a visible "virtual game only" note in AR mode.
- Add report/mute/block controls before any public matchmaking is introduced.