namespace MathForge.Fields;

/// <summary>Receives a cell by reference together with its grid coordinates.</summary>
/// <typeparam name="T">Type of each field element.</typeparam>
public delegate void FieldIndexedRefAction<T>(int x, int y, ref T value);