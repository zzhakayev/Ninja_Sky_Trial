# DECISIONS.md

## Week 10 — Enemy AI

1. I used ChatGPT to learn how to implement three different enemy types using finite state machines: Patroller, Shooter, and Charger.
2. During development, enemies were positioned incorrectly because the level platforms were generated at runtime. I fixed their placement and NavMesh setup.
3. I tested Level 1 with two players. Tester 1 completed it in 2 attempts, while Tester 2 needed 6 attempts.
4. After testing, I reduced Shooter View Range from 8 to 5.5 and increased Shooter Cooldown from 1.5 to 2.2 seconds to make attacks fairer.
5. I tested the updated game and found it easier to play. I reviewed the AI-assisted code and kept the changes that suited my game.

## Week 11 — Data and Saves

1. I used ChatGPT to help implement and debug the JSON save system, ScriptableObjects, and level progression in Ninja Sky Trial.
2. During testing, the main menu buttons and player movement stopped working because Unity's old and new input systems were configured inconsistently. I fixed the EventSystem configuration to use Input System UI Input Module with the New Input System and tested the updated game on my Android phone.
3. I tested saving and loading progress by unlocking Level 2, closing the application, and reopening it. The unlocked level and audio settings were successfully restored.
4. I tested the Reset Progress feature and demonstrated changing enemy movement speed through a ScriptableObject without modifying the code.
5. I tested corrupted JSON save data by intentionally modifying the save.json file. The game handled the invalid data without crashing and loaded default values. After testing, I restored the original save file.

## Week 12 — Sound Pass

1. I created GameMixer with Master, Music, SFX and Tracks groups, Normal and Paused snapshots, and exposed MusicVol and SFXVol.
2. I asked ChatGPT to review the audio implementation. The old music sources were created again each time a scene loaded, so I chose a persistent GameAudio service with two music sources and a crossfade.
3. I kept the Week 11 JSON system and added separate SFX volume with backward-compatible loading of version 1 saves.
4. I chose distinct synthesized warning cues for each enemy, with small random pitch variation on repeated effects and separate menu/level tracks.
5. Week 12 audio features were tested successfully in Unity and on an Android device. Music crossfade, sound effects, pause snapshots, and volume persistence work correctly.

## Week 13 — Juice Pass

1. I asked ChatGPT to integrate visual feedback into the Week 12 project while keeping the existing audio, save and input systems unchanged. I chose short particle bursts for seven gameplay events and a reusable particle pool.
2. I integrated screen shake into CameraFollow to avoid conflicting camera position updates. I used a 0.05-second real-time hit stop coordinated with PauseMenu so pausing and resuming would work correctly.
3. I generated and tested the Guardian Hit Flash Shader Graph in Unity. The flash uses a shared material and MaterialPropertyBlock to avoid creating new materials on every hit. I also used lightweight URP post-processing for mobile.
4. The initial FPS overlay overlapped the pause button. I moved the FPS panel from 106 to 190 and the FX toggle from 152 to 236 in JuicePass.cs to keep the controls accessible.
5. I tested the Android build on my Xiaomi Redmi A3 with FX enabled, observed 40–45 FPS, and captured a 45 FPS screenshot and a connected Unity Profiler screenshot. I kept the existing graphics settings because the observed performance met the 30 FPS requirement.



\## Week 14–15 — Release Sprint



\- 2026-12-10 — I asked ChatGPT to redesign the ninja character and improve level layouts. I kept the existing movement, physics and animations.

\- 2026-12-10 — I improved the portrait Canvas Scaler, enlarged mobile controls and redesigned the pause menu based on teacher feedback.

\- 2026-12-10 — I tested all three AdMob test ad formats in Unity. I rejected the AI suggestion to restore only one HP and kept full health restoration as the rewarded bonus.

\- 2026-12-10 — I tested the game on Redmi A3, observed 38–45 FPS, and checked English, Russian and Kazakh localization.

\- 2026-12-10 — I reviewed the before/after Object Pooling captures, checked the privacy policy link and prepared the store listing and script map. The profiler captures were recorded in the Unity Editor.

