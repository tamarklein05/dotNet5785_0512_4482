namespace DO;

/// <summary>
/// Contains custom exception classes specific to the Data Objects (DO) layer.
/// </summary>

/// <summary>
/// Exception thrown when an entity is expected to exist in the data store but does not.
/// </summary>
/// <param name="message">The error message describing the exception.</param>
[Serializable]
public class DalDoesNotExistException : Exception
{
    public DalDoesNotExistException(string? message) : base(message) { }
}

/// <summary>
/// Exception thrown when an entity being added already exists in the data store.
/// </summary>
/// <param name="message">The error message describing the exception.</param>
[Serializable]
public class DalAlreadyExistsException : Exception
{
    public DalAlreadyExistsException(string? message) : base(message) { }
}

/// <summary>
/// Exception thrown when deletion of an entity is not possible (e.g., due to dependencies or constraints).
/// </summary>
/// <param name="message">The error message describing the exception.</param>
[Serializable]
public class DalDeletionImpossibleException : Exception
{
    public DalDeletionImpossibleException(string? message) : base(message) { }
}

/// <summary>
/// Exception thrown when the input provided to a DAL operation is invalid.
/// </summary>
/// <param name="message">The error message describing the exception.</param>
[Serializable]
public class InvalidInputException : Exception
{
    public InvalidInputException(string? message) : base(message) { }
}

/// <summary>
/// Exception thrown when a null object is passed to a DAL operation that requires a non-null object.
/// </summary>
/// <param name="message">The error message describing the exception.</param>
[Serializable]
public class DalObjectCanNotBeNullException : Exception
{
    public DalObjectCanNotBeNullException(string? message) : base(message) { }
}
[Serializable]
public class DalXMLFileLoadCreateException : Exception
{
    public DalXMLFileLoadCreateException(string? message) : base(message) { }
}

[Serializable]
public class FormatException : Exception
{
    public FormatException (string? message) : base(message) { }
}