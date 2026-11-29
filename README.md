# 3D FPS Wave Survival Prototype

![Unity](https://img.shields.io/badge/Unity-100000?style=for-the-badge&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)

## Overview

A solo-developed 3D FPS prototype combining wave-based survival with tower defense elements.

The project focuses on gameplay programming, combat mechanics, enemy behavior, and reusable game systems using Unity and C#.

## Gameplay Features

- Wave-based enemy spawning
- FPS combat and weapon switching
- Headshot and body damage system
- Trap placement and defense mechanics
- In-game economy and supply phases
- Enemy behavior using FSM and NavMesh

## Architecture & Design Patterns

### Event-Driven Architecture

A centralized `EventManager` handles communication between combat, player, wave, shop, and game systems, reducing direct dependencies between components.

### ScriptableObjects

Weapon data, recoil profiles, and trap configurations are managed through ScriptableObjects, allowing gameplay parameters to be adjusted through the Unity Inspector.

### Object Pooling

Enemies and combat visual effects are managed through object pools to reduce runtime instantiation and destruction.

### Game State Management

A centralized `GameTimeController` manages game states such as Normal, HitPause, SupplyPhase, and Paused.

## Game Feel & Combat

- Procedural weapon and camera recoil
- Weapon animations
- Headshot hit pause
- Cinemachine camera shake
- Dynamic crosshair and hit markers
- Mouse input and aiming
- Combat sound and visual effects

## Enemy AI

Enemy behavior is controlled through a Finite State Machine (FSM) with NavMesh-based navigation.

Enemy states include:

- Spawning
- Chasing
- Attacking
- Staggered
- Dead

Pathfinding decisions are updated at intervals rather than every frame to reduce unnecessary calculations.

## Technical Challenges

| Problem | Solution |
| --- | --- |
| Missing component references | Null checks and reference caching |
| Pooled VFX being destroyed | Replaced destruction with object deactivation |
| Damage not registering on child colliders | Used `GetComponentInParent<IDamageable>()` for damage routing |
| Weapon position issues when switching modes | Reset weapon state and active coroutines through `OnDisable` |

## Wave System & Economy

The game includes a wave-based difficulty system and a supply phase between waves, where players can purchase ammunition and traps using earned currency.

## Technologies

- Unity
- C#
- Cinemachine
- Unity Input System
- NavMesh
- Git

## Project Status

This project is an unfinished but playable prototype developed to explore FPS combat, gameplay architecture, and wave-based survival mechanics.

## Developer

**Burak Emre Kocabıçak**

Gameplay Programming & Game Design

**Play the prototype:** [itch.io](https://burak-emre-kocabicak.itch.io/kill-the-zombie)
