using MathForge.LinearAlgebra.Vectors;
using MathForge.Physics;
using MathForge.Physics.Mechanics;
using MathForge.Physics.Mechanics.Forces;
using MathForge.Physics.Mechanics.Integration;
using MathForge.Physics.Quantities;
using MathForge.Utilities;
using MathForge.Utilities.Comparers;

namespace MathForge.Tests.Physics;

public sealed class MotionTests
{
    [Fact]
    public void FreeMotion_PreservesVelocityAndMatchesAnalyticalPosition()
    {
        var initial = new KinematicState(new Double3(1, 2, 3), new Double3(4, -2, 1));
        var integrator = new SemiImplicitEulerIntegrator(new Particle(new Mass(3)));
        var state = initial;
        var time = 0.0;
        var step = new Duration(0.01);

        for (var i = 0; i < 100; i++)
        {
            state = integrator.Integrate(state, time, step);
            time += step.Seconds;
        }

        Assert.Equal(initial.Velocity, state.Velocity);
        AssertVector(new Double3(5, 0, 4), state.Position);
        Assert.Equal(new Double3(1, 2, 3), initial.Position);
    }

    [Fact]
    public void ConstantAcceleration_AnalyticalSolutionMatchesKnownTrajectory()
    {
        var initial = new KinematicState(new Double3(1, 2, 3), new Double3(2, 4, -1));
        var result = ConstantAccelerationMotion.Evaluate(initial, new Double3(0, -10, 2), new Duration(2));

        Assert.Equal(new Double3(5, -10, 5), result.Position);
        Assert.Equal(new Double3(2, -16, 3), result.Velocity);
        Assert.Equal(initial, ConstantAccelerationMotion.Evaluate(initial, new Double3(0, -10, 2), default));
    }

    [Fact]
    public void SemiImplicitEuler_UsesNewVelocityForPosition()
    {
        var particle = new Particle(new Mass(2), new ConstantAccelerationForce(new Double3(0, -10, 0)));
        IIntegrator<KinematicState> integrator = new SemiImplicitEulerIntegrator(particle);
        var initial = new KinematicState(default, new Double3(2, 4, 0));
        var result = integrator.Integrate(initial, 5, new Duration(0.1));

        AssertVector(new Double3(2, 3, 0), result.Velocity);
        AssertVector(new Double3(0.2, 0.3, 0), result.Position);
    }

    [Fact]
    public void ConstantAcceleration_HalvingStepHalvesPositionError()
    {
        var acceleration = new Double3(0, -10, 0);
        var initial = new KinematicState(default, new Double3(1, 5, 0));
        var integrator = new SemiImplicitEulerIntegrator(new Particle(new Mass(1), new ConstantAccelerationForce(acceleration)));
        var exact = ConstantAccelerationMotion.Evaluate(initial, acceleration, new Duration(1));
        var coarse = Integrate(integrator, initial, 10, 0.1);
        var fine = Integrate(integrator, initial, 20, 0.05);
        var coarseError = Math.Abs(coarse.Position.Y - exact.Position.Y);
        var fineError = Math.Abs(fine.Position.Y - exact.Position.Y);

        Assert.InRange(coarseError / fineError, 1.999999, 2.000001);
       
        AssertVector(exact.Velocity, fine.Velocity);
    }

    [Fact]
    public void SpringOscillator_RemainsBoundedAndEnergyErrorDecreasesWithStep()
    {
        var coarseError = MaximumSpringEnergyError(0.1, 1000);
        var fineError = MaximumSpringEnergyError(0.05, 2000);

        Assert.InRange(coarseError, 0, 0.03);
        Assert.True(fineError < coarseError * 0.6);
    }

    [Fact]
    public void Drag_ReducesKineticEnergyAndConvergesToExponentialDecay()
    {
        var particle = new Particle(new Mass(2), new LinearDragForce(1));
        var integrator = new SemiImplicitEulerIntegrator(particle);
        var initial = new KinematicState(default, new Double3(4, 0, 0));
        var state = initial;
        var previousEnergy = state.Velocity.LengthSquared;

        for (var i = 0; i < 100; i++)
        {
            state = integrator.Integrate(state, i * 0.01, new Duration(0.01));
            var energy = state.Velocity.LengthSquared;
            Assert.True(energy < previousEnergy);
            previousEnergy = energy;
        }

        var expectedVelocity = 4 * Math.Exp(-0.5);
        Assert.InRange(Math.Abs(state.Velocity.X - expectedVelocity), 0, 0.004);
        var fine = Integrate(integrator, initial, 200, 0.005);
        Assert.True(Math.Abs(fine.Velocity.X - expectedVelocity) < Math.Abs(state.Velocity.X - expectedVelocity));
    }

    [Fact]
    public void Integrator_ReevaluatesTimeAndStateOnEveryStep()
    {
        var model = new TimeDependentForce();
        var integrator = new SemiImplicitEulerIntegrator(new Particle(new Mass(1), model));
        var first = integrator.Integrate(default, 2, new Duration(0.1));
        var second = integrator.Integrate(first, 2.1, new Duration(0.1));

        Assert.Equal(2, model.Calls.Count);
        Assert.Equal((2.0, default(KinematicState)), model.Calls[0]);
        Assert.Equal((2.1, first), model.Calls[1]);
        AssertVector(new Double3(0.41, 0, 0), second.Velocity);
    }

    private static KinematicState Integrate(IIntegrator<KinematicState> integrator,
        KinematicState initial, int count, double step)
    {
        var state = initial;

        for (var i = 0; i < count; i++)
        {
            state = integrator.Integrate(state, i * step, new Duration(step));
        }

        return state;
    }

    private static double MaximumSpringEnergyError(double step, int count)
    {
        var integrator = new SemiImplicitEulerIntegrator(new Particle(new Mass(1), new SpringForce(1)));
        var state = new KinematicState(new Double3(1, 0, 0), default);
        var maximumError = 0.0;

        for (var i = 0; i < count; i++)
        {
            state = integrator.Integrate(state, i * step, new Duration(step));
            var energy = 0.5 * (state.Position.LengthSquared + state.Velocity.LengthSquared);
            maximumError = Math.Max(maximumError, Math.Abs(energy - 0.5));
            Assert.True(FloatingPointComparer.IsNearlyZero(state.Position.Y));
            Assert.True(FloatingPointComparer.IsNearlyZero(state.Position.Z));
        }

        return maximumError;
    }

    private static void AssertVector(Double3 expected, Double3 actual)
    {
        Assert.True(FloatingPointComparer.NearlyEquals(expected.X, actual.X));
        Assert.True(FloatingPointComparer.NearlyEquals(expected.Y, actual.Y));
        Assert.True(FloatingPointComparer.NearlyEquals(expected.Z, actual.Z));
    }

    private sealed class TimeDependentForce : IForceModel
    {
        public List<(double Time, KinematicState State)> Calls { get; } = [];

        public Double3 CalculateForce(Mass mass, double time, KinematicState state)
        {
            Calls.Add((time, state));
            return new Double3(time, 0, 0);
        }
    }
}
