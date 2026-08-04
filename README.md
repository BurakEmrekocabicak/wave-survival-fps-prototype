# 🧟‍♂️ 3D Arcade FPS & Tower Defense (Wave Survival)

![Unity](https://img.shields.io/badge/Unity-100000?style=for-the-badge&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![Architecture](https://img.shields.io/badge/Architecture-Event--Driven-blue?style=for-the-badge)

##  Overview
A high-paced, 3D wave-based survival FPS game featuring tower defense elements. Developed as a solo project, the primary focus of this repository is on **clean architecture, scalable design patterns, and memory optimization** to ensure a smooth gameplay experience without garbage collection spikes.

##  Core Architecture & Design Patterns

* **Event-Driven Architecture (Observer Pattern):** 
  Implemented a centralized `EventManager` to prevent tight coupling. Core systems (Combat, Player, Wave, Shop, Game) communicate via modular events. *(Example: When a zombie dies, it doesn't search for the UI or Economy scripts; it simply invokes `OnEnemyDied`, and the respective listeners update themselves.)*
* **Data-Driven Design (Scriptable Objects):** 
  Weapon logic (`WeaponSO`), procedural recoil profiles (`WeaponRecoilProfile`), and trap mechanics (`TrapSO`) are decoupled from MonoBehaviours. This allows for rapid balancing and tweaking via the Inspector without touching the codebase.
* **Object Pooling Pattern:** 
  Zero memory leak architecture. Spawning enemies (`WaveManager`) and combat VFX (`FXPoolManager`) are managed via object pools using `SetActive(false)` rather than `Instantiate/Destroy`, eliminating GC spikes during intense combat phases.
* **Single Source of Truth (FSM):** 
  The game's flow and `TimeScale` are dictated by a centralized State Machine (`GameTimeController`), handling states like *Normal, HitPause, SupplyPhase,* and *Paused* safely to prevent script conflicts.

##  Game Feel & Combat Juice
* **Procedural Recoil:** Mathematical, animation-independent camera and weapon recoil system utilizing `Mathf.Lerp` for smooth recovery.
* **Hit Pause Mechanics:** The game freezes for 0.07 seconds upon headshots (`HitPauseRoutine`), maximizing impact and combat satisfaction.
* **Cinemachine Impulse:** Dynamic, varied camera shakes tied to specific weapons and enemy hit events.
* **Micro-Aiming:** Overrode the default Unity Input System "Stick Deadzone" processors, utilizing raw mouse input to ensure precise and fluid aiming.

##  Artificial Intelligence (NavMesh & FSM)
* Developed a custom State Machine for enemy behavior (*Spawning, Chasing, Attacking, Staggered*).
* **Performance Optimization:** Instead of calculating paths every frame, NavMesh pathfinding is handled asynchronously via Coroutines with a `decisionRate` (e.g., 0.2s), significantly reducing CPU overhead during high-density waves.

##  Engineering Challenges & Solutions

| Challenge | Solution |
| :--- | :--- |
| **NullReference & Singleton Destruction** <br> External AI tools incorrectly destroyed the `PlayerHealth` object, crashing the camera rendering. | Implemented Null-Safe Caching (`Transform.Find`) and Guard Clauses (`if (PlayerHealth.Instance == null) return;`). Safely handled missing references to prevent game-breaking crashes. |
| **FX Pool Crashes & Damage Routing** <br> VFX objects were destroying themselves breaking the Object Pool, and Raycasts were hitting child colliders without registering damage. | Refactored VFX to use `SetActive(false)` for pool compatibility. Implemented hierarchy traversal `GetComponentInParent<IDamageable>()` to ensure raycast hits on limb colliders always reach the root health script. |
| **Weapon State Desync** <br> Switching to the Trap Placement mode while reloading caused local position bugs. | Engineered a robust `OnDisable` weapon state reset architecture that stops active coroutines and clamps `Transform.localPosition` to cached `Awake` values. |

##  Pacing & Economy
Replaced traditional mid-combat looting with a dedicated **Supply Phase**. Between waves, `TimeScale` drops to 0.05f, initiating a tactical "Run Gold" system where the player makes rapid economic decisions (Ammo, Health, Traps) using hotkeys without breaking the combat loop.

---
### 👨‍💻 Developer
**Burak Emre Kocabıçak** 
*Lead Programmer & Game Designer*

🎮 **Play the Demo:** [Click here to play on itch.io!](https://burak-emre-kocabicak.itch.io/kill-the-zombie)
