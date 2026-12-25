# MathForge.StochasticProcesses

Finite discrete-time Markov chains and transition matrices. Matrix rows describe transition probabilities from a current state to possible next states. This package does not currently implement a general continuous-time stochastic-process solver.

## Selected APIs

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
