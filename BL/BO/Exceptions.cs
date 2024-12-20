namespace BO;


[Serializable]
public class BlInvalidValueException : Exception
{
    public BlInvalidValueException(string? message) : base(message) { }
    public BlInvalidValueException(string message, Exception innerException)
                : base(message, innerException) { }
}

[Serializable]
public class BlInvalidOperationException : Exception
{
    public BlInvalidOperationException(string? message) : base(message) { }
    public BlInvalidOperationException(string message, Exception innerException)
                : base(message, innerException) { }
}

[Serializable]
public class BlDoesNotExistException : Exception
{
    public BlDoesNotExistException(string? message) : base(message) { }
    public BlDoesNotExistException(string message, Exception innerException)
            : base(message, innerException) { }
}

[Serializable]
public class BlAlreadyExistsException : Exception
{
    public BlAlreadyExistsException(string? message) : base(message) { }
    public BlAlreadyExistsException(string message, Exception innerException)
            : base(message, innerException) { }
}

[Serializable]
public class BlUnauthorizedAccessException : Exception
{
    public BlUnauthorizedAccessException(string? message) : base(message) { }
    public BlUnauthorizedAccessException(string message, Exception innerException)
            : base(message, innerException) { }
}
[Serializable]
public class BlNotImplementedException : Exception
{
    public BlNotImplementedException(string? message) : base(message) { }
    public BlNotImplementedException(string message, Exception innerException)
            : base(message, innerException) { }
}
[Serializable]
public class BlFormatException : Exception
{
    public BlFormatException(string? message) : base(message) { }
    public BlFormatException(string message, Exception innerException)
            : base(message, innerException) { }
}
/// <summary>
/// Exception thrown when a logical error occurs in the business logic layer.
/// </summary>
[Serializable]
public class BlLogicException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BlLogicException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public BlLogicException(string? message) : base(message) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="BlLogicException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public BlLogicException(string message, Exception innerException)
            : base(message, innerException) { }
}