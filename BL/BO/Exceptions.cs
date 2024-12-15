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
[Serializable]
public class BlLogicException : Exception
{
    public BlLogicException(string? message) : base(message) { }
    public BlLogicException(string message, Exception innerException)
            : base(message, innerException) { }
}