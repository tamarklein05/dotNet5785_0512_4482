
namespace DO;
[Serializable]
public class DalDoesNotExistException : Exception
{
    public DalDoesNotExistException(string? message) : base(message) { }
}

public class DalAlreadyExistsException : Exception
{
    public DalAlreadyExistsException(string? message) : base(message) { }
}


public class DalDeletionImpossible : Exception
{
    public DalDeletionImpossible(string? message) : base(message) { }
}

public class InvalidInput : Exception
{
    public InvalidInput(string? message) : base(message) { }
}

public class DalObjectCanNotBeNull : Exception
{
    public DalObjectCanNotBeNull(string? message) : base(message) { }
}
