# MathForge.StochasticProcesses

Discrete and continuous Markov chains, diffusion transitions, counting processes, time series and queueing models. Matrix rows describe transition probabilities from a current state to possible next states. This package does not currently implement a general continuous-time stochastic-process solver.

## Selected APIs

- **Time series** — `ArmaProcess` starts with zero history. Pass an empty moving-average vector for AR or an empty autoregressive vector for MA. Supply innovations directly or draw Gaussian innovations with a seeded random source.
- **Renewals** — `RenewalProcess.Fill` writes consecutive arrival times using a positive waiting-time sampler. Pass the returned time as the start of the next batch.
- **Queues** — `ErlangC.Calculate` returns steady-state M/M/1 or M/M/c performance for Poisson arrivals, identical exponential servers and unlimited waiting space. Arrival rate must be strictly below total service capacity.

- **Continuous chains** — `ContinuousMarkovChain<TState>` takes off-diagonal rates with a zero diagonal. `Next` returns the next state and exponential holding time. A zero row yields an infinite holding time.
- **Absorption** — `TransitionMatrix<T>.AbsorptionProbabilities(destination)` gives the probability of absorption at one specified absorbing state from each start. All states must reach absorption almost surely.
- **Scalar Itô equations** — `ItoStep.EulerMaruyama` and `ItoStep.Milstein` use drift and diffusion evaluated at the start of the step. Supply the actual Wiener increment, for example `DiffusionStep.Wiener(random, 0.0, dt)`. Milstein also takes the spatial derivative of diffusion.

- **Finite chain analysis** — `MarkovChainAnalysis` solves balance and hitting-time systems by QR. `StationaryDistribution` requires a unique stationary law. `MeanAbsorptionTimes` requires almost sure absorption from every state. Rank-deficient systems raise an arithmetic exception.
- **Discrete jumps** — `RandomWalk.Next` takes one nearest-neighbor step. `BirthDeathProcess.Next` takes total rates at the current state and returns the next state and exponential waiting time. Both rates zero indicate absorption.

- **Diffusions** — `DiffusionStep` samples exact Wiener, geometric Brownian and Ornstein–Uhlenbeck transitions for constant parameters. Supply an `IRandom` and a nonnegative elapsed time.
- **Counting processes** — `PoissonProcess.Increment` returns the number of arrivals in an interval, with expected count equal to rate times elapsed time.

- **Transition matrices** — `TransitionMatrix<T>`
- **Discrete Markov chains** — `DiscreteMarkovChain<TState, T>`

## Model daily weather

```csharp
using MathForge.StochasticProcesses;

double[,] rows = { { 0.8, 0.2 }, { 0.4, 0.6 } };
var matrix = new TransitionMatrix<double>(rows, 1e-12);
var weather = new DiscreteMarkovChain<string, double>(["dry", "wet"], matrix);
var rainTomorrow = weather.GetProbability("dry", "wet"); // 0.2
var rainInTwoDays = weather.DistributionAfter("dry", 2)[1]; // 0.28
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
