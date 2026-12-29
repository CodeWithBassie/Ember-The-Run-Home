
# Ember — The Run Home
*Keep the light alive. Find your way home.*
You stayed out too late. The forest is the only way home. Don't let the light go out.

## Project Overview
Ember — The Run Home is a 3D endless-runner game developed using Unity and C# during my software and game development internship at Sozo Labs in December 2026.
Guide Johnny through a dark forest for one night, overcome obstacles, collect fireflies and keep his lantern burning until the sun comes up.
The game combines obstacle avoidance, resource management and dynamic environmental mechanics with a narrative centred on courage and perseverance.

## Play the Game
**[Play Ember on itch.io](https://bassie365.itch.io/ember-the-run-home)**
Play directly in your browser. No download required.

## How to Play (keyboard keys)
Left / Right Arrow - Change lane 
Up Arrow - Jump 
Down Arrow - Roll 

**Your goal:** Run through the forest before your lantern goes out.
- **Logs:** Jump over them.
- **Roots:** Roll under them.
- **Boulders:** Move around them by switching lanes.
- **Fireflies:** Collect them to restore your lantern's light.
- **Shadow creature:** The dimmer your lantern gets, the closer it creeps. If the light goes out or it catches you, the night is over.

Fill the distance bar to survive the night and make it home.

## Key Features
- Three-lane movement system with jumping, rolling and lane switching.
- Endless forest environment using ground tile recycling.
- Dynamic obstacle spawning with three obstacle types.
- Firefly spawning and collection system.
- Lantern health system that affects environmental lighting.
- Enemy pursuit system that responds to the player's lantern status.
- Distance tracking and progression system.
- First-run interactive tutorial.
- Title screen, Game Over screen with instant retry, and sunrise Victory screen.
- Music and sound effects.

## Technology Stack
| Unity 6 - Game engine and 3D environment.
| C# - Gameplay programming and game logic.
| Unity UI - User interface and HUD development.
| Object-Oriented Programming - Organisation of gameplay systems.
| Git and GitHub - Version control.
| Trello - Task management and agile development.

## Software Development Experience
Ember was developed during my internship at Sozo Labs as part of an internal game jam.

My development work included:
- Designing and implementing core gameplay mechanics using C# and object-oriented programming.
- Developing player movement, lane navigation, jumping and rolling mechanics.
- Implementing obstacle spawning and ground tile recycling systems.
- Developing collectible mechanics and lantern resource management.
- Implementing enemy pursuit behaviour.
- Building the game interface, progress indicators, menus and game state transitions.
- Testing, debugging and refining gameplay functionality.
- Using Git and GitHub for version control.
- Participating in daily stand-ups, sprint meetings and task management using Trello.
- Presenting the playable game at the end-of-internship game jam.

## Main Scripts

The game's functionality is organised into individual C# scripts located in `Assets/Scripts`.

| Script & Responsibility |

| `PlayerMovement` - Forward movement, lane switching, jumping and rolling 
| `TileManager` - Ground tile recycling for the endless environment 
| `TileObstacleSpawner` - Obstacle spawning and placement 
| `FireflySpawner` | Firefly spawning 
| `FireflyCollectible` - Firefly collection and lantern restoration 
| `LanternController` - Lantern light depletion and restoration 
| `Pursuer` - Shadow creature pursuit behaviour 
| `NightManager` - Distance tracking and game completion 
| `HUDManager` - Lantern bar and firefly count 
| `TitleScreen` | Main menu functionality 
| `FirstRunPrompts` - Interactive tutorial prompts 
| `GameOverScreen` - Game over and retry functionality 
| `VictoryScreen` - Successful game completion 

## Theme: Commitment to Courage
Johnny cannot go around the forest and cannot wait for morning. The only way home is straight through the dark.
Every dodge, jump and firefly is a small act of courage.
The lantern represents Johnny's ability to persevere despite uncertainty, while the shadow creature represents the growing danger of losing his light.
The game explores the idea that courage is not the absence of fear, but the decision to continue despite it.

## Skills Developed
- C# programming
- Object-oriented programming
- Software development
- Game systems development
- Modular programming
- Debugging and troubleshooting
- Iterative testing
- User interface development
- Version control
- Agile development
- Technical presentation

## Project Information
- **Developer:** Basetsana Rasekhokha (Bassie)
- **Organisation:** Sozo Labs
- **Date:** December 2026
- **Project Type:** Internship game jam project
- **Genre:** 3D Endless Runner
- **Game Engine:** Unity 6
- **Programming Language:** C#
- **Status:** Playable build

---

*Keep the light alive. Find your way home.*
