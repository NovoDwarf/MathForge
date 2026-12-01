# MathForge.Physics

## Overview

Basic mechanics and SI quantities.

## Features

- Mass, time, length, velocity, and other quantities.
- Particles, force models, and semi-implicit Euler integration.
- Analytical motion under constant acceleration.

## Usage

```csharp
using MathForge.LinearAlgebra.Vectors;
using MathForge.Physics.Mechanics;
using MathForge.Physics.Quantities;

var initial = new KinematicState(Double3.Zero, Double3.Zero);
var acceleration = new Double3(0, -9.81, 0);
var state = ConstantAccelerationMotion.Evaluate(initial, acceleration, new Duration(2));
var position = state.Position;
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
