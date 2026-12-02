# NINJA SKY TRIAL — Unity 6 Game Development Project

## 1. Project Overview

**Ninja Sky Trial** is a 3D action-platformer game developed in Unity 6.3 LTS for the Game Development Fundamentals course.

The player controls a ninja who must jump across floating platforms, collect energy coins, avoid dangerous obstacles and enemies, and defeat the final boss known as the Guardian.

The project includes three playable levels, a main menu, a victory screen, mobile controls, a health system, and a functional pause menu.

The interface is designed for portrait mobile screens and supports different screen sizes.

## 2. Engine and Technologies

- **Game Engine:** Unity 6.3 LTS (6000.3.24f1)
- **Programming Language:** C#
- **Render Pipeline:** Universal Render Pipeline (URP)
- **Game Type:** 3D Action Platformer
- **Input:** Unity Input System
- **Character:** Rigged Mixamo Ninja
- **UI:** Unity Canvas, TextMeshPro, and IMGUI
- **Target Platform:** Mobile devices
- **Screen Orientation:** Portrait
- **Testing Tools:** Unity Editor, Device Simulator, Unity Profiler and physical Android device
- **Version Control:** Git and GitHub

## 3. Game Features

### Gameplay

- Three levels with increasing difficulty
- Floating and moving platforms
- Coins and collectible energy
- Enemy patrols and hazardous obstacles
- Jumping and shooting mechanics
- Player health and damage system
- Final boss battle against the Guardian
- Level progression through portals
- Victory screen after completing the game

### User Interface

- Main Menu with Start Game, How to Play, Settings, and Quit
- HUD displaying player HP, collected coins, and level number
- Virtual joystick for mobile movement
- JUMP and FIRE buttons
- PAUSE button on all three gameplay levels
- Pause Menu with Resume, Restart, and Main Menu
- Responsive layout for different screen resolutions
- Safe Area support for devices with notches and rounded corners

## 4. Scenes and Game Progression

The game contains five main scenes.

### Main Menu

`Assets/Scenes/Main menu.unity`

The player can start the game, view instructions, access settings, or quit.

### Level 1 — The Beginning

`Assets/Scenes/Level1.unity`

The player must jump across platforms, avoid hazards and enemies, collect at least two energy coins, and reach the cyan portal.

### Level 2 — Moving Platforms

`Assets/Scenes/Level2.unity`

The second level introduces additional obstacles and moving platforms. The player must collect at least three energy coins and reach the portal.

### Level 3 — Guardian Boss

`Assets/Scenes/Level3.unity`

The final level features a boss battle against the Guardian.

The player must avoid enemy attacks, use the FIRE mechanic to damage the boss, and reach the portal after defeating the Guardian.

The Guardian has 8 HP.

### Victory Screen

`Assets/Scenes/Win.unity`

After completing all three levels, the player reaches the victory screen and can return to the main menu.

The active game flow is:

**Main Menu → Level 1 → Level 2 → Level 3 → Win**

The original `SampleScene.unity` is retained as a backup and is not part of the main game flow.

## 5. Controls

### Desktop Controls

| Key | Action |
|---|---|
| WASD / Arrow Keys | Move |
| Space | Jump |
| X / Left Mouse Button | Shoot |
| UI Pause Button | Pause game |

### Mobile Controls

| Control | Action |
|---|---|
| Virtual Joystick | Move the ninja |
| JUMP | Jump between platforms |
| FIRE | Shoot projectiles |
| PAUSE (II) | Open Pause Menu |
| RESUME | Continue playing |
| RESTART | Restart the current level |
| MAIN MENU | Return to the main menu |

## 6. Health and HUD System

The player's HUD displays:

- Current level
- Player health (HP)
- Collected coins
- Required number of coins

The gameplay HUD shows the player starting with **3/3 HP**.

During Level 3, the interface also displays:

- Guardian boss HP
- A visual boss health bar
- Boss battle instructions

The HUD was improved to make important information more readable on mobile screens.

## 7. Pause Menu System

A functional Pause Menu was implemented for all three gameplay levels.

The system includes four main actions:

**Pause Game**

Stops gameplay by setting `Time.timeScale = 0`.

**Resume Game**

Restores `Time.timeScale = 1` and continues gameplay.

**Restart Level**

Restores normal time and reloads the current scene.

**Main Menu**

Restores normal time and loads the main menu scene.

The Pause Menu was saved as a reusable Unity Prefab:

`Assets/Prefabs/PauseCanvas.prefab`

The same Prefab is used in Level1, Level2, and Level3.

## 8. Responsive UI and Safe Area

The game interface was adapted for portrait mobile screens.

The UI uses:

- Canvas Scaler
- RectTransform anchors
- TextMeshPro
- Safe Area support
- Different layouts for mobile screen sizes

The `SafeAreaFitter.cs` script uses `Screen.safeArea` to adjust UI elements to the available screen area.

The HUD and pause controls were checked using Unity Device Simulator, including an iPhone with a screen notch and an iPad layout.

The responsive UI is intended to prevent important interface elements from being hidden behind device cutouts or screen edges.

## 9. Gameplay Architecture

The project is organized into reusable C# components.

### Character and Gameplay

**Movement.cs**

Handles character movement, jumping, rotation, animation parameters, and interactions.

**Health.cs**

Handles player health, damage, temporary invulnerability, and game-over behaviour.

**Shooter.cs and Bullet.cs**

Implement shooting, projectiles, and damage.

**MidtermLevel.cs**

Creates the different platforming levels using reusable 3D objects at runtime. It also manages objectives, HUD updates, audio, and level progression.

### Enemies and Obstacles

**BossEnemy.cs and BossProjectile.cs**

Control Guardian health, projectile attacks, and boss defeat.

**PatrolEnemy.cs**

Controls enemy patrol behaviour.

**DamageZone.cs**

Handles damage from dangerous objects.

**PlatformClipMotion.cs / MovingPlatform.cs**

Support moving-platform gameplay.

**SpinPickup.cs**

Controls collectible animation.

### Interface and Navigation

**NinjaModernMenu.cs**

Manages the modern main menu interface.

**PauseMenu.cs**

Controls pausing, resuming, restarting, and returning to the main menu.

**SafeAreaFitter.cs**

Adjusts UI layout to account for device safe areas and screen changes.

**VictoryScreen.cs**

Manages the final victory interface.

### Animation

`NInjaAnimator.controller`

Controls the Ninja's Idle, Run, and Jump animations using movement and grounded parameters.

## 10. Runtime Level Generation

An important part of this project is that Level1, Level2, and Level3 construct their gameplay environments at runtime.

Before entering Play mode, Unity may display the original template arena in Scene View.

When Play mode starts, `MidtermLevel.cs` creates the corresponding level environment and disables the original arena.

This is intentional behaviour, not a missing level.

## 11. Art and Audio

The project includes:

- A rigged Mixamo Ninja character
- 3D platforms and floating obstacles
- Coins and energy pickups
- Enemy models and boss objects
- Bright cyan, blue, and purple visual elements
- Character animations
- Sound effects and background music

Audio includes shooting, pickup, damage, jumping, boss-hit, and finish effects.

LevelMusic and BossMusic are stored with the project's audio resources and were synthesized for the project without third-party song samples.

## 12. How to Run the Project

1. Clone or download the GitHub repository.
2. Open **Unity Hub**.
3. Select **Add project from disk**.
4. Choose the downloaded project folder.
5. Open it with **Unity Editor 6000.3.24f1**.
6. Allow Unity to import all assets and packages.
7. Open `Assets/Scenes/Main menu.unity`.
8. Press **Play**.
9. Click **START GAME**.
10. Complete all three levels to reach the victory screen.

For mobile interface testing, open:

**Window → General → Device Simulator**

Select the desired device and use portrait orientation.

The game can also be tested with desktop controls in the Unity Editor.

## 13. Project Folder Structure

```text
Ninja_Sky_Trial/
├── Assets/
│   ├── Animations/
│   ├── Audio/
│   ├── Models/
│   ├── Prefabs/
│   │   └── PauseCanvas.prefab
│   ├── Resources/
│   ├── Scenes/
│   │   ├── Main menu.unity
│   │   ├── Level1.unity
│   │   ├── Level2.unity
│   │   ├── Level3.unity
│   │   └── Win.unity
│   └── Script/
│       ├── Movement.cs
│       ├── Health.cs
│       ├── Shooter.cs
│       ├── MidtermLevel.cs
│       ├── PauseMenu.cs
│       ├── JuicePass.cs
│       ├── BossEnemy.cs
│       ├── CameraFollow.cs
│       └── SafeAreaFitter.cs
├── Packages/
├── ProjectSettings/
├── README.md
├── DECISIONS.md
├── WEEK13_SETUP.md
└── AI_LOG.txt
```

## 14. Testing Status

The project has been tested in the Unity Editor.

Completed checks include:

- Main Menu navigation
- Level1 gameplay
- Level2 gameplay
- Level3 boss battle
- Victory screen flow
- Player movement and jumping
- Shooting and coin collection
- Pause and Resume
- Restart Level
- Return to Main Menu
- HUD readability improvements
- Device Simulator checks for different mobile screen layouts

The interface has been inspected in portrait mode using standard phone layouts, iPhone 12 Pro Max, and iPad simulations.

Earlier gameplay and UI checks were performed in the Unity Editor and with mobile testing tools. The Week 13 Android APK was installed and tested on a physical Xiaomi Redmi A3. See the Week 13 testing results below.


## 15. AI Assistance

AI tools, including ChatGPT, were used during development for:

- C# coding assistance
- Debugging and troubleshooting
- Gameplay feature implementation
- Pause Menu development
- Responsive UI and Safe Area adjustments
- Documentation and project planning

AI-assisted changes were reviewed and tested through the Unity Editor by the student.

Details of AI usage are documented in `AI_LOG.txt` and weekly decisions are recorded in `DECISIONS.md`.

## 16. Version Control

The project uses Git and GitHub for version control.

The current Assignment 13 feature branch is:

`feature/week13-juice-pass`

Earlier development includes the `feature/mobile-ui` and `feature/week12-sound-pass` branches.

The repository contains Unity scenes, source code, prefabs, and project configuration files.

The Unity `.gitignore` is used to exclude generated and temporary project files.

## 17. Course and Submission

**Course:** Game Development Fundamentals

**Project:** Ninja Sky Trial

**Assignment:** Assignment 13 — Juice Pass / RK2

The required submission materials are the GitHub repository link with Week 13 commits and `DECISIONS.md`, Android APK, on-device FPS screenshot, connected Unity Profiler screenshot, and a 2–3 minute MP4 demonstration with English narration. The video includes a side-by-side FX OFF/ON comparison, particle events, the Shader Graph and script map.

This project is an educational game prototype developed for academic assessment.

## Assignment 12 — Sound Pass

### Audio architecture
`GameAudio` persists across scenes, owns two music sources and a pool of SFX sources, routes them to `GameMixer`, and uses unscaled time for crossfades and pause snapshots. `NinjaModernMenu` changes Music and SFX independently; `SaveManager` and `SaveSystem` save both values in `save.json` (version 2, with migration of version 1 saves). `Movement`, `Health`, `Shooter`, `MidtermLevel`, enemy AI and `PauseMenu` trigger events through `GameAudio`.

### Sound sources and licenses
All active clips below are original procedural sounds/compositions synthesized for this project with AI-assisted Python code (sine/triangle harmonics and generated noise; no samples or external music). These newly generated clips are provided for use and modification under CC0 1.0: https://creativecommons.org/publicdomain/zero/1.0/.

| File (Assets/Resources/Audio/Week12/) | Event | Source / license |
|---|---|---|
| Jump.wav | Jump | Original synthesis for Ninja Sky Trial, CC0 1.0 |
| Hit.wav | Player damage | Original synthesis for Ninja Sky Trial, CC0 1.0 |
| Pickup.wav | Coin / healing | Original synthesis for Ninja Sky Trial, CC0 1.0 |
| Fire.wav | Player fire | Original synthesis for Ninja Sky Trial, CC0 1.0 |
| Click.wav | UI click | Original synthesis for Ninja Sky Trial, CC0 1.0 |
| Death.wav | Death | Original synthesis for Ninja Sky Trial, CC0 1.0 |
| Lose.wav | Level failure | Original synthesis for Ninja Sky Trial, CC0 1.0 |
| Win.wav | Level completion | Original synthesis for Ninja Sky Trial, CC0 1.0 |
| PatrolWarn.wav | Patroller wind-up | Original synthesis for Ninja Sky Trial, CC0 1.0 |
| ShooterWarn.wav | Shooter aim | Original synthesis for Ninja Sky Trial, CC0 1.0 |
| ChargeWarn.wav | Charger wind-up | Original synthesis for Ninja Sky Trial, CC0 1.0 |
| BossWarn.wav | Guardian wind-up | Original synthesis for Ninja Sky Trial, CC0 1.0 |
| EnemyAttack.wav | Enemy attack | Original synthesis for Ninja Sky Trial, CC0 1.0 |
| BossHit.wav | Boss damage | Original synthesis for Ninja Sky Trial, CC0 1.0 |
| MenuLoop.wav | Menu music | Original synthesis for Ninja Sky Trial, CC0 1.0 |
| LevelLoop.wav | Level music | Original synthesis for Ninja Sky Trial, CC0 1.0 |

Legacy audio files (Assets/Audio/Hurt.wav, Pickup.wav, Shoot.wav; Assets/Resources/Audio/Jump.wav, BossHit.wav, Finish.wav, LevelMusic.wav, BossMusic.wav) remain in the repository for historical compatibility. The old README identifies LevelMusic and BossMusic as synthesized for the project; the exact provenance/license for the remaining legacy clips is not documented in the provided archive. The Week 12 gameplay events now use the new documented clips instead. Verify any remaining legacy usage and remove unused legacy files only after checking references.

Week 12 audio features were tested successfully
in Unity and on an Android device.
Music crossfade, sound effects, pause snapshots,
and volume persistence work correctly.


## Assignment 13 — Juice Pass

### Game feel
- Seven particle event types: Guardian hit, player damage, pickup, death, jump, landing and level completion. Short, fading bursts use eight reused Particle Systems with 12–30 particles per event and a shared additive URP material.
- Guardian hit flash: a real URP Lit Shader Graph interpolates the original base color and white via `_FlashAmount`. The editor setup menu generates the graph and material; `JuiceHitFlash` changes the property per renderer without creating a material per hit.
- Strong hits: decaying camera offset (0.2 s) and a 0.05 s hit stop using real-time waiting. `PauseMenu` cancels hit stop when the player pauses, without accidentally resuming the game.
- The existing Global Volume receives a lightweight runtime profile: Bloom (threshold 0.9, intensity 0.45, quarter resolution, high-quality filtering off), Color Adjustments (contrast +10, saturation +5), Vignette (0.2, smoothness 0.4).
- The touch-friendly FX ON/OFF button (also F8 in Editor) toggles Week 13 visual effects; the FPS counter measures real frames over half-second intervals. Audio and game rules stay active in both modes.
- Death and completion transitions have the same short 0.45-second delay in both modes, so their particles can be seen without changing the comparison.

### Script map
`MidtermLevel` installs `JuicePass` in each gameplay scene and triggers completion. `Movement` triggers jump, landing and coin effects; `Health` triggers damage and death. `BossEnemy` triggers Guardian hit and death feedback. `JuicePass` manages the particle pool, URP Volume, FPS UI, FX toggle and hit-stop timer. `JuiceHitFlash` drives the generated Shader Graph. `CameraFollow` adds the shake offset after calculating its normal position. `PauseMenu` coordinates the pause state with hit stop. Week 12 audio and Week 11 save services remain unchanged.

### Setup and verification
Follow `WEEK13_SETUP.md`. In Unity, create the actual graph with Tools > Ninja Week 13 > Create Hit Flash Shader Graph. The build guard checks for the imported Shader Graph and linked material. The particle shader is an original lightweight ShaderLab shader; it is separate from the required Hit Flash Shader Graph. The project's URP settings retain runtime post-processing variants for the Android build.

### Mobile testing results

- Device: Xiaomi Redmi A3 (Android).
- The Shader Graph was generated in Unity and the project compiled successfully.
- The Android APK was installed and tested on the phone with FX ON.
- Observed gameplay performance: approximately 40–45 FPS, including a captured reading of 45 FPS with FX ON during Level 3. These are observed readings, not a full-session average or minimum.
- Unity Profiler was connected to the physical Android device during gameplay; a screenshot was captured.
- FX ON/OFF, particle effects, boss hit flash, camera shake, hit stop, pause/resume and level restart were checked during gameplay.
- The FPS display and FX toggle positions were adjusted to avoid overlapping the pause control.

The on-device FPS reading exceeds the required 30 FPS threshold. The mobile FPS screenshot and Profiler screenshot are included in the submission materials separately.
