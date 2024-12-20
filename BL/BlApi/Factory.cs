namespace BlApi;

/// <summary>
/// Factory class to create instances of IBl.
/// </summary>
public static class Factory
{
    /// <summary>
    /// Creates and returns an instance of IBl.
    /// </summary>
    /// <returns>An instance of IBl.</returns>
    public static IBl Get() => new BlImplementation.Bl();
}
