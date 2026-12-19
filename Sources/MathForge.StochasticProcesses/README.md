# MathForge.StochasticProcesses

## Overview

MathForge.StochasticProcesses focuses on random phenomena that evolve over time or vary across space. A stochastic process describes a collection of related random variables together with the dependence between them.

The field spans discrete and continuous models of change. Its questions concern entire trajectories as well as individual observations, including how a system reaches a state, how long it remains there and how its behavior changes over longer periods.

## API

- **Transition matrices** — `TransitionMatrix<T>`
- **Discrete Markov chains** — `DiscreteMarkovChain<TState, T>`

## Model daily weather

```csharp
using MathForge.StochasticProcesses;

double[,] rows = { { 0.8, 0.2 }, { 0.4, 0.6 } };
var matrix = new TransitionMatrix<double>(rows, 1e-12);
var weather = new DiscreteMarkovChain<string, double>(["dry", "wet"], matrix);
var rainTomorrow = weather.GetProbability("dry", "wet"); // 0.2
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
