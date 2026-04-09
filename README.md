# Hunt-to-Town-Gameplay-Systems-Showcase

Gameplay systems developed for a 2D metroidvania built in Unity.  
I worked as the **sole programmer and technical lead**, designing and implementing all core systems over ~2 years of development.

## Overview

This repository showcases the core gameplay systems developed for a 2D metroidvania project built in Unity.
Although the project is no longer in active development, the main systems are fully implemented and demonstrate real production-level workflows.

![Main menu](Media/Images/MainMenu.png)
---

## Core Systems

### Player Movement

* Responsive and modular movement system

* Jump, double jump
* Dash
* Wall jump
* Glide

![Player movement: jump, double jump, dash, wall jump, glide](Media/Videos/MovementDemo.gif)

---

### Combat System

* Directional basic attacks
* Charged attack
* Downward slam
* Throwable objects

![Player combat system demonstrating basic, charged, and slam attacks](Media/Videos/AttacksDemo.gif)

---

### Enemy AI

* Modular AI system based on finite state machines (FSM)
* States implemented using ScriptableObjects for flexibility and reuse
* Decoupled components (vision, movement, animation, etc.) coordinated through a mediator

**Features:**

* Patrol, detection, chase, and attack behaviors
* Configurable per enemy type
* Easily extensible with new states and components

![Enemy AI components using FSM + ScriptableObjects. Modular behavior system.](Media/Images/Enemy1.png)
![Enemy AI components using FSM + ScriptableObjects. Modular behavior system.](Media/Images/Enemy2.png)

---

## Supporting Systems

* Inventory system

![Inventory system: picking up, moving, and managing items](Media/Videos/InventoryDemo.gif)

* Dialogue system

![Dialogue system with branching conversations and NPC interaction](Media/Videos/DialoguesDemo.gif)

* Quest system

![Quest system demo: collecting resources to complete objectives](Media/Videos/QuestsDemo.gif)

* Save & Load system (multiple slots, JSON/Binary)
* Upgradeable buildings

---

## Tools & Workflow

Custom Unity Editor tools to improve iteration speed:

* Prefab organization tools
* Workflow automation for level design
* Data-driven configuration using ScriptableObjects

![Visual Prefab Browser: Categorized asset management and drag-and-drop workflow](Media/Videos/PrefabBrowser_video.gif)

---

## Technical Highlights

* C# modular architecture
* FSM-based AI system
* Data-driven design
* Decoupled systems using composition
* Custom Editor Tooling in Unity

---

## Notes

This project was developed as an independent production and later discontinued.  
Despite this, all core systems are functional and demonstrate real-world development practices.

---

## Related Projects

This project is supported by several reusable systems developed separately:

- Modular AI Framework  
  Reusable FSM-based AI system with ScriptableObjects and decoupled architecture  
  https://github.com/tuusuario/Modular-AI-Framework  

- Advanced Timer System  
  Centralized timer system using callbacks, independent from Unity lifecycle  
  https://github.com/tuusuario/Unity-advanced-timer-system  

- Unity Editor Tools
  Custom tools to improve workflow and productivity (Prefab Browser, etc.)  
  https://github.com/tuusuario/Unity-Prefab-Browser  

These systems were used during the development of this project and are also available as standalone repositories.

---