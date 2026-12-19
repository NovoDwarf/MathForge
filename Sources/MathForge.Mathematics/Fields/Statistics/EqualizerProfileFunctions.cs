namespace MathForge.Fields.Statistics;

internal static class EqualizerProfileFunctions
{
    public static float Evaluate(float value, EqualizerProfile profile) => profile switch
    {
        EqualizerProfile.Uniform => value,
        EqualizerProfile.Exponential => (MathF.Exp(value * 4f) - 1f) / (MathF.Exp(4f) - 1f),
        EqualizerProfile.Logarithmic => MathF.Log(1f + value * 4f) / MathF.Log(5f),
        EqualizerProfile.SmoothStep => value * value * (3f - 2f * value),
        _ => throw new ArgumentOutOfRangeException(nameof(profile))
    };
}
