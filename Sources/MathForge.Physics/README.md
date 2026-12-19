# MathForge.Physics

## Overview

MathForge.Physics is dedicated to mathematical models of physical systems and their simulation. Its scope extends from the behavior of individual bodies to interactions among particles, materials and fields across space and time.

A physical model identifies the quantities that describe a system, the laws that relate them and the conditions under which they apply. Those relationships form the basis for calculating observable behavior and studying how a system evolves.

## API

- **Physical quantities** — `Mass`, `Length`, `Duration`, `Velocity`, `Acceleration`, `Force`
- **Kinematics** — `KinematicState`, `ConstantAccelerationMotion`
- **Dynamics** — `Particle`, `SpringForce`, `LinearDragForce`, `ConstantAccelerationForce`
- **Time integration** — `IIntegrator<TState>`, `SemiImplicitEulerIntegrator`

## Drop a body from rest

```csharp
using MathForge.LinearAlgebra.Vectors;
using MathForge.Physics.Mechanics;
using MathForge.Physics.Quantities;

var initial = new KinematicState(Double3.Zero, Double3.Zero);
var gravity = new Double3(0, -9.81, 0);
var state = ConstantAccelerationMotion.Evaluate(initial, gravity, new Duration(2));
var height = state.Position.Y; // -19.62 metres
```

This example takes positive Y as upward and starts at the origin. The analytical model has no ground plane.

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
