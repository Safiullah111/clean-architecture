namespace VRLBioVeriSys.EntityFrameWork.Exceptions;

public class RepositoryException : Exception
{
    public IEnumerable<object>? ExceptionsList { get; protected set; }

    public RepositoryException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
public class RepositoryException<T> : RepositoryException
{

    public RepositoryException(string message, Exception? innerException = null, List<T>? exceptions = null)
        : base(message, innerException)
    {
        ExceptionsList = exceptions?.Cast<object>().ToList();
    }
}

public class GetByIdAsyncException<T> : RepositoryException<T>
{
    public GetByIdAsyncException(string message, Exception? innerException = null, List<T>? exceptions = null)
        : base(message, innerException, exceptions)
    {
    }
}

public class GetAllAsyncException<T> : RepositoryException<T>
{
    public GetAllAsyncException(string message, Exception? innerException = null, List<T>? exceptions = null)
        : base(message, innerException, exceptions)
    {
    }
}

public class AddAsyncException<T> : RepositoryException<T>
{
    public AddAsyncException(string message, Exception? innerException = null, List<T>? exceptions = null)
        : base(message, innerException, exceptions)
    {
    }
}

public class UpdateAsyncException<T> : RepositoryException<T>
{
    public UpdateAsyncException(string message, Exception? innerException = null, List<T>? exceptions = null)
        : base(message, innerException, exceptions)
    {
    }
}

public class DeleteAsyncException<T> : RepositoryException<T>
{
    public DeleteAsyncException(string message, Exception? innerException = null, List<T>? exceptions = null)
        : base(message, innerException, exceptions)
    {
    }
}