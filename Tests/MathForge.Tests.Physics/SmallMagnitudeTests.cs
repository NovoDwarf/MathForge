using MathForge.LinearAlgebra.Vectors;
using MathForge.Physics.Mechanics;
using MathForge.Physics.Mechanics.Forces;
using MathForge.Physics.Quantities;
using Xunit;

namespace MathForge.Tests.Physics;

public sealed class SmallMagnitudeTests
{
    private const double Small = 1e-14;
    private static readonly Double3 Unit = new(1, 0, 0);

    [Fact]
    public void MotionPreservesSmallPositiveTimeSteps()
    {
        var state = new KinematicState(Double3.Zero, Unit);
        var result = ConstantAccelerationMotion.Evaluate(state, Double3.Zero, new Duration(Small));

        Assert.Equal(Small, result.Position.X);
    }

    [Fact]
    public void SpringPreservesSmallPositiveStiffness()
    {
        var spring = new SpringForce(Small);
        var force = spring.CalculateForce(new Mass(1), 0, new KinematicState(Unit, Double3.Zero));

        Assert.Equal(-Small, force.X);
    }

    [Fact]
    public void DragPreservesSmallPositiveCoefficients()
    {
        var drag = new LinearDragForce(Small);
        var force = drag.CalculateForce(new Mass(1), 0, new KinematicState(Double3.Zero, Unit));

        Assert.Equal(-Small, force.X);
    }
}
