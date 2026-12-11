# Feature map

## Playable training prototype
- 3D physics ragdoll with connected torso, head, arms, forearms, hands, thighs and shins.
- Independent left/right hand grip and release, plus two-hand grab/release.
- Swing pumping, tuck input and forward/backward rotation impulses.
- High bar, parallel-bar props, landing mat and a trampoline bounce prototype.
- Follow camera, landing detection, three landing grades and local coin rewards.
- Touch HUD controls and keyboard controls for desktop testing.

## Creation and progression
- Quick Map Workshop: place up to 300 obstacles by tapping the floor, select and drag them, rotate, resize, delete, save and reload the local map.
- Replay capture/playback prototype.
- Cosmetic colour shop, generated texture pattern and local wallet.
- Local achievement flags for landing milestones.

## Online prototype
- Relay-backed rooms and remote player pose display are present.
- The relay server must be deployed and its URL configured by the player; multiplayer is not enabled by default.

## Not release-ready yet
- No signed or installable APK has been produced.
- Unity physics, controls, UI scaling and performance have not yet been play-tested on Android.
- Map editor is a quick-build prototype, not a full drag/rotate/resize editor.
- Parallel bars are currently visual course props; the main grab system is connected to the high-bar anchor.
- Replay now records and plays back all ragdoll body transforms; a persistent replay library remains future work.
- Audio, campaign, tutorial, settings screens and full progression still need implementation.
