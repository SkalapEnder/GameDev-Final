# FPS Shooter

**Auhtor:** Alisher Berik  
**For Course:** Introduction to Game Development  
**Project Title:** FPS Shooter

---

## Project Overview

FPS Shooter is a **3D first-person survival shooter** developed in **Unity** as an independent game prototype.  
The project demonstrates the design and implementation of core gameplay systems, interactive mechanics, and audiovisual feedback using Unity’s engine and **C# scripting**.

The game prototype demonstrates:

- Real-time combat
- Simple awareness system of enemies
- Tactical decision-making

The project delivers a **complete gameplay loop** including:

- Main menu (+ settings with audio)
- In-game HUD
- Shooting & grenade mechanics
- Basic enemy AI
- End state based on player success or failure

---

## Gameplay and Design

The primary player goal is to **survive against zombie enemies** while eliminating threats using firearms and grenades.

### Win / Lose Conditions

**Success**
- Survive enemy encounters
- Reach the end of the level

**Failure**
- Player health reaches zero

### Gameplay Mechanics

The game includes several interacting systems:

1. Player movement and aiming (**first-person controller**)
2. Weapon firing, reloading, and ammunition management
3. Grenade throwing with **physics-based explosions**
4. Basic Zombie AI navigation and melee attacks
5. Health and damage systems for both player and enemies

### Player Feedback

Player actions are reinforced through:

**Visual Feedback**
- Weapon animations
- Hit effects
- Ragdoll physics

**Audio Feedback**
- Gunshots
- Zombie sounds
- Explosions

**UI Feedback**
- Health bar
- Ammo counter
- Grenade count

---

## Physics and Interaction

Unity’s **physics system** is used extensively:

- **Raycasting** for weapon hits
- **Rigidbody forces** for explosions and interactions
- **CharacterController** for player movement
- **Ragdoll physics** for defeated zombies

### Object Types Used

- **Static Objects** — environment
- **Dynamic Objects** — ragdoll bodies, grenades
- **Kinematic Objects** — animated enemies before death

A physics-based interaction is implemented through **grenade explosions**, applying force and damage to nearby entities.

---

## Scripting and Architecture

The project contains multiple custom **C# scripts** responsible for:

- Player input handling
- Interaction with objects (doors, TVs)
- Weapon logic and shooting mechanics
- Zombie AI using **NavMeshAgent**
- Health and damage systems
- Ragdoll activation
- UI updates via events
- Game state management (pause, menus, transitions)

The codebase follows **modular design principles** and uses **event-driven communication** between systems.

Example interaction chain:
Health → AI Disabled → Ragdoll Activated


Scripts are structured for **readability and maintainability**.

---

## Animation and Audio

Unity's **Mecanim animation system** is used for:

- Zombie locomotion (Idle / Move / Attack)
- Weapon firing
- Weapon reloading

Animations are controlled by gameplay parameters such as:

- Movement speed
- Attack state

### Sound Effects

Most sound effects were taken from the **Half-Life 2 Beta repository**.

Sound triggers include:

- Weapon firing
- Zombie attacks
- Explosions
- In-game/UI interactions
- Footsteps

---

## User Interface

The HUD and menu interfaces are inspired by **Half-Life 2**.

### UI Elements

The game includes:

1. **Main Menu**
   - Start game
   - Settings
   - Choose Dev Level or Game Level

2. **In-Game HUD**
   - Player health
   - Ammunition counter
   - Grenade count

3. **Pause Menu / End Screen**

The In-Game HUD dynamically updates based on **game state and player input**.

---

## Build and Platform

The project is built for **PC** and can be run as a **standalone executable**.

The build includes:

- All required assets
- Scripts
- Scenes

The game ***should be*** run **without critical runtime errors**.

### Known Issue

Some mouse-related bugs may occur during gameplay  
(for example: cursor locking in menus).

**Fix:** Press `ESC` to toggle the cursor.

---

## Conclusion

This project demonstrates a **complete Unity game prototype** integrating:

- Graphics
- Physics
- Animation
- Audio
- C# scripting
- User interface systems

The work reflects a **practical understanding of game development fundamentals**, real-time interaction design, and **modular gameplay architecture**.

---

## Screenshots

### DevLevel Scene
![DevLevel](screenshots/devlevel.png)

### GameLevel Scene
![GameLevel](screenshots/gamelevel.png)

### HUD
![HUD](screenshots/hud.png)

### Menu Scene
![Menu](screenshots/menu.png)

### Level Layout

The roof was removed to demonstrate the level layout.

![GameLevelPlan](screenshots/gamelevelplan.png)

### DevLevel Gameplay

![DevLevelPlay](screenshots/devlevelplay.png)

### Others

![Screenshot1](screenshots/screenshot1.png)

![Screenshot2](screenshots/screenshot2.png)

