# EcoSim – Economy Simulation

EcoSim is a personal game development project inspired by city-building and economic simulation games such as Anno. It focuses on interconnected gameplay systems, resource management, production chains, and population simulation, gradually evolving from a technical prototype into a playable city-building game.

## Technologies

Unity 6 (6000.6.4f1), C#, Universal Render Pipeline (URP), Unity Input System, ScriptableObjects and Shader Graph.

## Core Features

### Economy and Production

- Central tick-based simulation using an `ITickable` interface, with adjustable simulation speed and pause functionality.
- Data-driven production recipes with configurable inputs, outputs and production times.
- Global resource storage shared by production, construction and population systems.
- ScriptableObject-based resource definitions.
- Basic production chains, including wood and plank production.

### Population and Needs

- Residential buildings with configurable population capacity.
- Population-dependent resource consumption, including fractional consumption accumulated over time.
- Data-driven needs with configurable population thresholds for unlocking.
- Individual resource supply and fulfillment calculations.
- Population growth influenced by average needs fulfillment.

### Building and Construction

- ScriptableObject-based building definitions with construction costs and footprints.
- Resource availability checks before construction.
- Building selection through UI and mouse-based placement.
- Physics-based overlap detection.
- Transparent building previews with real-time green/red placement feedback using a custom Shader Graph material.

### Player Interaction

- Camera movement, rotation and zoom.
- Building selection and placement cancellation.
- Basic resource and population overview.
- Simulation speed controls.

## Architecture and Design

Dedicated components manage production, storage, population, construction, input and simulation timing. ScriptableObjects define resources, recipes, buildings and population needs, allowing content to be extended without rewriting the underlying gameplay logic for each new building or resource.

The central tick system lets simulation components register for gameplay updates independently of Unity's regular frame-based Update loop.

## Current Development State

EcoSim is an early-stage gameplay and technical prototype. Visuals are intentionally kept as placeholder cubes while development focuses on gameplay mechanics and system architecture.

Building placement currently uses free positioning and physics-based overlap detection. The preview indicates whether a position is available; construction costs are checked separately when placing a building.

## Planned Features

- Grid-based building placement
- Additional resources and production chains
- Expanded population and needs systems
- Improved construction validation
- Improved user interface and gameplay feedback

The scope and architecture may evolve during development.

## Development Progress

### September 18, 2026

Each Woodcutter produces 1 Wood every 5 seconds.

<img width="1611" height="897" alt="First production cycle of 5 Woodcutters" src="https://github.com/user-attachments/assets/0d1b5957-5a93-4fc8-aef8-2a98b0e0c60a" />

A Sawmill costs 5 Wood. This test attempts to build multiple Sawmills while
only having enough resources to build one. A Sawmill consumes 2 Wood and
produces 1 Plank every 5 seconds.

<img width="1602" height="901" alt="Only one Sawmill can be spawned because there is not enough Wood" src="https://github.com/user-attachments/assets/77864bd2-b461-4cdf-af38-76a13829f856" />

### September 21, 2026

Basic population growth test. Each residential building gains 1 population
every 2 seconds until reaching its maximum population.

<img width="1442" height="361" alt="Basic population growth test" src="https://github.com/user-attachments/assets/7a48c1cc-696f-4bdb-ba20-0532ebf290b8" />

First resource-dependent population growth test. For now, 1 Wood per current
population is treated as 100% resource availability. Resources are not consumed
yet. If less Wood is available, the population growth rate is reduced
proportionally.

The next step is to implement actual resource consumption, for example a
certain amount of a resource per 100 population over a defined time period.
Different needs can later have their own consumption rates.

<img width="1422" height="620" alt="Resource-dependent population growth test" src="https://github.com/user-attachments/assets/bbf38082-3594-4462-a7dd-c0ae3dd10d97" />

### October 12, 2026

Implemented the first version of the population needs system. Needs are defined through ScriptableObjects and can be unlocked based on population size.

Each need tracks its resource consumption over time, including fractional amounts. Once enough consumption has accumulated, whole resource units are removed from storage.

The first test uses 100 population consuming 1 Wood per minute. The next step is to connect the needs system to population growth and handle insufficient resources.

<img width="1550" height="332" alt="populationEatsNowStuff" src="https://github.com/user-attachments/assets/273b9f25-dc19-4799-aebd-8c6b5fd49133" />

### October 26, 2026 – First Resource UI

Implemented an initial resource overview. Resource icons are planned for a later version, and the interface may evolve as storage buildings are introduced.

<img width="962" height="611" alt="First resource UI implementation" src="https://github.com/user-attachments/assets/80c4f117-c25c-4050-89c4-35dbdbcee1af" />


### December 7, 2026 – Building Placement Preview

Implemented a transparent building preview that follows the mouse and uses the same placement validator as the construction system. Green indicates an available position; red indicates an overlap with an existing building.

Valid placement (green transparent preview).

<img width="1447" height="1085" alt="Green building placement preview" src="https://github.com/user-attachments/assets/c1f6bb6e-7366-4edc-aa88-ca9c6b87865c" />

Invalid placement (red transparent preview).

<img width="200" height="183" alt="Red building placement preview" src="https://github.com/user-attachments/assets/4c86e47f-ac74-4833-9337-f55bb52364d3" />

## AI Assistance

AI tools were used to assist with writing, proofreading, and structuring this documentation, as well as supporting development through brainstorming, technical explanations, code suggestions, and troubleshooting.
