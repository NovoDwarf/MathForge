using MathForge.LinearAlgebra.Vectors;
using MathForge.Physics;
using MathForge.Physics.Mechanics;
using MathForge.Physics.Mechanics.Forces;
using MathForge.Physics.Mechanics.Integration;
using MathForge.Physics.Quantities;

namespace MathForge.Tests.Physics;

public sealed class ValidationTests
{
    [Theory]
    [InlineData(0.0)]
    [InlineData(-1.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Particle_RejectsInvalidDynamicMass(double kilograms)
    {
        Action createParticle = () => new Particle(new Mass(kilograms));

        Assert.Throws<ArgumentOutOfRangeException>(createParticle);
    }

    [Theory]
    [InlineData(-1.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Forces_RejectInvalidCoefficients(double coefficient)
    {
        Action createSpring = () => new SpringForce(coefficient);
        Action createDrag = () => new LinearDragForce(coefficient);

        Assert.Throws<ArgumentOutOfRangeException>(createSpring);
        Assert.Throws<ArgumentOutOfRangeException>(createDrag);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void StateAndModels_RejectNonFiniteVectors(double component)
    {
        var vector = new Double3(0, component, 0);

        Action createPosition = () => new KinematicState(vector, default);
        Action createVelocity = () => new KinematicState(default, vector);
        Action createAcceleration = () => new ConstantAccelerationForce(vector);
        Action createSpring = () => new SpringForce(1, vector);
        Action createDrag = () => new LinearDragForce(1, vector);

        Assert.Throws<ArgumentOutOfRangeException>(createPosition);
        Assert.Throws<ArgumentOutOfRangeException>(createVelocity);
        Assert.Throws<ArgumentOutOfRangeException>(createAcceleration);
        Assert.Throws<ArgumentOutOfRangeException>(createSpring);
        Assert.Throws<ArgumentOutOfRangeException>(createDrag);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-1.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Integrator_RejectsInvalidStep(double seconds)
    {
        var integrator = new SemiImplicitEulerIntegrator(new Particle(new Mass(1)));

        Action integrate = () => integrator.Integrate(default, 0, new Duration(seconds));

        Assert.Throws<ArgumentOutOfRangeException>(integrate);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void ParticleAndIntegrator_RejectNonFiniteTime(double time)
    {
        var particle = new Particle(new Mass(1));
        var integrator = new SemiImplicitEulerIntegrator(particle);

        Action calculateAcceleration = () => particle.CalculateAcceleration(time, default);
        Action integrate = () => integrator.Integrate(default, time, new Duration(1));

        Assert.Throws<ArgumentOutOfRangeException>(calculateAcceleration);
        Assert.Throws<ArgumentOutOfRangeException>(integrate);
    }

    [Fact]
    public void Integrator_RejectsStepsThatCannotAdvanceRepresentableTime()
    {
        var integrator = new SemiImplicitEulerIntegrator(new Particle(new Mass(1)));

        Action integrateSmallStep = () => integrator.Integrate(default, 1e100, new Duration(1));
        Action integrateOverflowingStep = () => integrator.Integrate(default, double.MaxValue, new Duration(double.MaxValue));

        Assert.Throws<ArgumentOutOfRangeException>(integrateSmallStep);
        Assert.Throws<ArgumentOutOfRangeException>(integrateOverflowingStep);
    }

    [Theory]
    [InlineData(-1.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void AnalyticalMotion_RejectsInvalidElapsedTime(double seconds)
    {
        Action evaluate = () => ConstantAccelerationMotion.Evaluate(default, default, new Duration(seconds));

        Assert.Throws<ArgumentOutOfRangeException>(evaluate);
    }

    [Fact]
    public void Constructors_RejectNullDependencies()
    {
        Action createParticleWithNullForces = () => new Particle(new Mass(1), null!);
        Action createParticleWithNullForce = () => new Particle(new Mass(1), new IForceModel[] { null! });
        Action createIntegrator = () => new SemiImplicitEulerIntegrator(null!);

        Assert.Throws<ArgumentNullException>(createParticleWithNullForces);
        Assert.Throws<ArgumentException>(createParticleWithNullForce);
        Assert.Throws<ArgumentNullException>(createIntegrator);
    }

    [Fact]
    public void Calculations_RejectNonFiniteResultsWithoutChangingInput()
    {
        var initial = new KinematicState(default, new Double3(double.MaxValue, 0, 0));
        var free = new SemiImplicitEulerIntegrator(new Particle(new Mass(1)));

        Action integrate = () => free.Integrate(initial, 0, new Duration(2));
        Action evaluate = () => ConstantAccelerationMotion.Evaluate(initial, default, new Duration(2));
        Action calculateAcceleration = () => new Particle(new Mass(1), new NonFiniteForce()).CalculateAcceleration(0, default);

        Assert.Throws<ArithmeticException>(integrate);
        Assert.Throws<ArithmeticException>(evaluate);
        Assert.Throws<ArithmeticException>(calculateAcceleration);
        Assert.Equal(new Double3(double.MaxValue, 0, 0), initial.Velocity);
    }

    private sealed class NonFiniteForce : IForceModel
    {
        public Double3 CalculateForce(Mass mass, double time, KinematicState state)
            => new(double.NaN, 0, 0);
    }
}
