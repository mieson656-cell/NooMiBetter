# Feature map

## Playable training prototype
- 3D physics ragdoll with 14 rigid bodies: torso, head, upper arms, forearms, hands, thighs, shins and feet.
- Independent left/right hand grip and release, each with its own physical anchor; parallel-bars mode places each hand on a separate rail.
- Playable high-bar and parallel-bars modes with separate hand-anchor positions.
- Swing pumping, tuck input, forward/backward rotation impulses and touch/keyboard controls.
- Landing mat, trampoline bounce prototype, follow camera and landing grades.
- Local score, coin rewards and cosmetic unlocks.

## Creation and progression
- Quick Map Workshop: place up to 300 obstacles by tapping the floor, select and drag them, rotate, resize, delete, save and reload five local map slots.
- Full-body replay capture/playback prototype, capped at 90 seconds to bound memory use.
- In-game quick guide explaining controls, modes, workshop and replay.
- Cosmetic colour shop, generated texture pattern and local wallet.
- Persistent badge progression: first landing, 10/50 landings, first perfect landing and five perfect landings, with an in-game badge panel.

## Online prototype
- Relay-backed rooms and remote player pose display are present.
- The relay server must be deployed and its URL configured by the player; multiplayer is not enabled by default.

## Not release-ready yet
- No signed or installable APK has been produced.
- Unity physics, controls, UI scaling and performance have not yet been play-tested on Android or in Unity Play Mode.
- The map editor is an early flat-course block editor; terrain editing, advanced object types, map thumbnails and map sharing remain future work.
- Replay playback covers all ragdoll body transforms, but a persistent replay library and timeline controls remain future work.
- Audio, campaign, tutorial, settings screens, advanced progression and polished art remain to be implemented.
