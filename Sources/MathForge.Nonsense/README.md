# MathForge.Nonsense

## Overview

MathForge.Nonsense explores experimental number systems and alternative arithmetic rules. Its pleccative numbers separate magnitude from a three-state sign. A rotation changes the sign while preserving the magnitude.

## API

- **Numbers and signs** — `Pleccative<T>`, `PleccativeSign`
- **Value factories** — `Pleccative`

## Rotate a value

```csharp
using MathForge.Nonsense.Pleccatives;

var initial = Pleccative.Positive(5);
var rotated = initial.Rotate(2);
var restored = rotated.Rotate(1);
```

The sign enum lives in `MathForge.Nonsense.Plecatives`. Use `Pleccative.Plecative` for the third sign.

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
