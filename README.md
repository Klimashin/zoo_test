# Zoo World – Unity Technical Test

This project is an implementation of the **Zoo World** technical assignment.  
The goal was to create a small simulation where animals move around the screen, interact with each other, and follow simple predator/prey rules.

The focus of the implementation was on **clean architecture, extensibility, and separation of concerns**, rather than visual polish.

---

# Overview

The simulation contains two animal types:

- **Frogs** – prey animals that move by jumping.
- **Snakes** – predator animals that move linearly.

Animals spawn periodically, wander within the visible area, and interact when colliding.

Interaction rules:

| Animal A | Animal B | Result            |
|----------|----------|-------------------|
| Prey     | Prey     | Nothing happens   |
| Predator | Prey     | Prey dies         |
| Predator | Predator | One dies randomly |

When a predator eats prey, a floating `"Tasty!"` text appears above the animals.

The UI also tracks:

- Total dead prey
- Total dead predators

---

# Controls

There are no player controls.  
The simulation runs automatically once the scene starts.

---

# Architecture

The project is structured around several principles:

- **Separation of configuration and runtime state**
- **Service-oriented gameplay systems**
- **Data-driven animal behavior**
- **Minimal MonoBehaviour logic**

This makes the system easy to extend with additional animal types and behaviors.

---

# Core Concepts

## AnimalDefinition (ScriptableObject)

Each animal type is defined using a `ScriptableObject`.

It contains configuration data such as:

- movement behavior & parameters
- visuals prefab reference
- animal role (predator / prey)

Examples:

FrogDefinition
SnakeDefinition

This allows adding new animals without modifying gameplay systems.

---

## Runtime Movement Behaviors

Movement logic is separated into **definition-time configuration** (IMovementBehavior) and **runtime behavior instances** (IRuntimeMovementBehavior).

Each animal receives its own runtime movement instance.

Examples:

- `LinearMovement` → used by snakes
- `JumpMovement` → used by frogs

This approach prevents shared mutable state between animals.

---

# Services

Gameplay logic is organized into independent services.

## CameraBoundsService

Responsible for calculating the **visible world bounds** based on the camera frustum.
Animals use this service to ensure they stay within the playable area.
When leaving the bounds, movement behaviors redirect animals toward the center of the screen.

---

## AnimalCollisionService

Handles collision resolution between animals.

Responsibilities:

- listening to animal collision events
- resolving predator/prey rules
- deciding which animal dies
- publishing collision results

---

## ZooStatsService

Tracks simulation statistics:

- dead prey count
- dead predator count

The UI subscribes to this service to update counters.

---

## FloatingTextService

Utility service responsible for displaying floating world-space text such as **"Tasty!"**.  
It uses pooled `FloatingTextView` instances and automatically returns them to the pool after the animation completes.

# Controllers

There are also a couple of scene-level `MonoBehaviour` Controllers.
They are responsible for orchestration, initialization, and bridging scene events to services.

- `AnimalSpawnController`
- `CollisionFeedbackController`

Note that this project uses the terms **service** and **controller** pragmatically rather than academically.
**Services** encapsulate reusable logic behind a focused API.
Some of them are close to pure gameplay logic, while others are Unity-bound runtime services.
**Controllers** are lightweight MonoBehaviour-based orchestration components.
They connect scene lifecycle, serialized references, and services.

# Obstacles

The reference screenshot shows obstacles in the scene.  
However, obstacle interaction was not specified in the assignment requirements.

Because of this, obstacle avoidance was intentionally **not implemented**.  
The focus remained on the animal interaction system and architecture.

---

# Extensibility

The system is designed to support adding new animals easily.
For this purpose, animals are implemented using a composition-based approach rather than class inheritance.
Adding a new animal type typically requires:

1. Creating a new `AnimalDefinition`
2. Selecting or implementing a new movement behavior
3. Assigning predator/prey role, visuals, name, etc.

No changes to collision or spawning systems are required.

# Technologies Used

- **Unity**
- **C#**
- **TextMeshPro**
- **DoTween**
- **Unity ObjectPool**
- **Reflex DI**
- **Unity-SerializeReferenceExtensions** (solely to support SerializeReference editor UI for AnimalDefinition)

# Author

Technical test implementation by **Vasilii Klimashin**. Thanks for taking the time to review it!
