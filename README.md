# Hunt-to-Town-Gameplay-Systems-Showcase

## Overview

This repository showcases the core gameplay systems developed for a 2D metroidvania project built in Unity.
Although the project is no longer in active development, the main systems are fully implemented and demonstrate real production-level workflows.

---

## Core Gameplay Systems

### Enemy AI

* Modular AI system based on finite state machines (FSM)
* States implemented using ScriptableObjects for flexibility and reuse
* Decoupled components (vision, movement, animation, etc.) coordinated through a mediator

**Features:**

* Patrol, detection, chase, and attack behaviors
* Configurable per enemy type
* Easily extensible with new states and components

[GIF]

---

### Player Movement

* Responsive and modular movement system

**Abilities:**

* Jump, double jump
* Dash
* Wall jump
* Glide

[GIF]

---

### Combat System

* Directional basic attacks
* Charged attack
* Downward slam
* Throwable objects

[GIF]

---

## Supporting Systems

These systems support the overall gameplay loop and progression:

* Inventory system
* Dialogue system
* Quest system
* Save & Load system (multiple slots, JSON/Binary)
* Upgradeable systems

---

## Tools & Workflow

Custom Unity Editor tools were developed to improve productivity and iteration speed:

* Prefab organization tools
* Workflow automation for level design
* Data-driven configuration using ScriptableObjects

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

---

## Related Projects

* Advanced Timer System
* Modular AI Framework
* Unity Editor Tools

(See GitHub profile for more details)
