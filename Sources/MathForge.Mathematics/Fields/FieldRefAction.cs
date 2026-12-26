namespace MathForge.Fields;

/// <summary>Receives a writable reference to a field cell.</summary>
/// <typeparam name="T">Type of each field element.</typeparam>
public delegate void FieldRefAction<T>(ref T value);