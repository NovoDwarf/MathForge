using MathForge.LinearAlgebra.Vectors;
using MathForge.Physics;
using MathForge.Physics.Mechanics;
using MathForge.Physics.Mechanics.Forces;
using MathForge.Physics.Quantities;

namespace MathForge.Tests.Physics;

public sealed class ForceModelTests
{
    [Theory]
    [InlineData(1.0)]
    [InlineData(5.0)]
    public void ConstantAcceleration_ProducesMassIndependentAcceleration(double kilograms)
    {
        var acceleration = new Double3(0, -9.81, 2);
        var particle = new Particle(new Mass(kilograms), new ConstantAccelerationForce(acceleration));

        var force = particle.CalculateForce(0, default);
        var actualAcceleration = particle.CalculateAcceleration(0, default);

        AssertVector(acceleration * kilograms, force);
        AssertVector(acceleration, actualAcceleration);
    }

    [Fact]
    public void Spring_PullsTowardAnchorAndVanishesAtAnchor()
    {
        var anchor = new Double3(2, 3, 4);
        var spring = new SpringForce(5, anchor);
        var state = new KinematicState(new Double3(4, 0, 5), default);
        var force = spring.CalculateForce(new Mass(2), 0, state);
        var forceAtAnchor = spring.CalculateForce(new Mass(2), 0, new KinematicState(anchor, default));

        Assert.Equal(new Double3(-10, 15, -5), force);
        Assert.True(Double3.Dot(force, state.Position - anchor) < 0);
        Assert.Equal(Double3.Zero, forceAtAnchor);
    }

    [Fact]
    public void Drag_OpposesMotionRelativeToMedium()
    {
        var mediumVelocity = new Double3(1, 2, 3);
        var drag = new LinearDragForce(2, mediumVelocity);
        var state = new KinematicState(default, new Double3(4, -2, 5));
        var force = drag.CalculateForce(new Mass(2), 0, state);
        var forceAtRest = drag.CalculateForce(new Mass(2), 0, new KinematicState(default, mediumVelocity));

        Assert.Equal(new Double3(-6, 8, -4), force);
        Assert.True(Double3.Dot(force, state.Velocity - mediumVelocity) < 0);
        Assert.Equal(Double3.Zero, forceAtRest);
    }

    [Fact]
    public void Particle_AddsForcesAndDoesNotRetainCallerArray()
    {
        IForceModel[] forces = [new ConstantAccelerationForce(new Double3(0, -10, 0)), new LinearDragForce(2)];
        var particle = new Particle(new Mass(2), forces);
        forces[0] = new ConstantAccelerationForce(new Double3(100, 100, 100));
        var state = new KinematicState(default, new Double3(3, 0, 0));

        var force = particle.CalculateForce(0, state);
        var acceleration = particle.CalculateAcceleration(0, state);
        var freeForce = new Particle(new Mass(2)).CalculateForce(0, state);

        Assert.Equal(new Double3(-6, -20, 0), force);
        Assert.Equal(new Double3(-3, -10, 0), acceleration);
        Assert.Equal(Double3.Zero, freeForce);
    }

    [Fact]
    public void DisabledForces_ReturnZeroEvenWhenCoordinateDifferenceWouldOverflow()
    {
        var state = new KinematicState(new Double3(double.MaxValue, 0, 0), new Double3(double.MaxValue, 0, 0));
        var opposite = new Double3(-double.MaxValue, 0, 0);
        var spring = new SpringForce(0, opposite);
        var drag = new LinearDragForce(0, opposite);

        var springForce = spring.CalculateForce(new Mass(1), 0, state);
        var dragForce = drag.CalculateForce(new Mass(1), 0, state);

        Assert.Equal(Double3.Zero, springForce);
        Assert.Equal(Double3.Zero, dragForce);
    }

    private static void AssertVector(Double3 expected, Double3 actual)
    {
        Assert.Equal(expected.X, actual.X, 12);
        Assert.Equal(expected.Y, actual.Y, 12);
        Assert.Equal(expected.Z, actual.Z, 12);
    }
}
