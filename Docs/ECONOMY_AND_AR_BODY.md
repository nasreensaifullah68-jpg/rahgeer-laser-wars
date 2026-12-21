# RAHGEER Credits, Crates and AR Body Overlay

## Currency
- The in-game currency is **Rahgeer Credits (RC)**.
- The prototype starts with free RC. Players earn more through matches, daily missions, achievements and events.
- RC is separate from crafting materials: Alloy, Energy Cells, Circuits, Crystals and Outfit Tokens.
- Real-money checkout is disabled and not implemented in this prototype.
- A future paid top-up requires Google Play Billing, server-side purchase verification, refund handling, regional pricing and legal/privacy review.
- Do not sell randomized crates for real money. Future paid RC should buy clearly priced items directly; randomized crates remain earnable-only.

## Crates and materials
- Prototype crate cost: 100 RC.
- Drop odds: Alloy 45%, Energy Cell 30%, Circuit 17%, Crystal 6%, Outfit Token 2%.
- Show cost, odds and reward list before opening.
- Materials upgrade weapons and shields; outfit tokens unlock clothing. Disclose duplicate conversion rules in the UI.
- No real-money gameplay advantage in the first release.

## Avatar modes
1. Virtual mode: a fictional 3D character with movement and animations.
2. AR body-overlay concept: live rear-camera image plus optional on-device person segmentation. A virtual outfit/armor layer can align to the detected silhouette only while tracking confidence is adequate.
3. Friend camera preview: consent-based live camera tile over local Wi-Fi. It is not a 3D reconstruction.

## Limits and privacy
- A phone camera does not automatically create accurate full-body 3D tracking. Person segmentation estimates a 2D silhouette; fitting a 3D character requires pose estimation and device performance.
- ARCore support varies by handset; verify the exact TECNO Spark 20C on-device. Always keep 3D fallback.
- Request camera permission only when entering the relevant mode. Camera sharing is off by default, with a persistent indicator and stop button.
- Do not record, upload or save camera frames by default.
- Hits and health apply only to virtual game objects, never the real person in the camera image.
