# MathForge.Physics

> **Release status:** Deferred from MathForge 1.1.0. This source project is not packaged in that release.

Physical quantity types, analytical constant-acceleration kinematics, particle force models and time integration. These APIs are building blocks for simulation, not a complete physics engine with collision handling or contact resolution.

## Selected APIs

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
