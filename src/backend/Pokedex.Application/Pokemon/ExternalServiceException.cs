namespace Pokedex.Application.Pokemon;

/// <summary>Represents a failure while communicating with an external service.</summary>
public class ExternalServiceException : Exception
{
    /// <summary>Initializes an external service failure.</summary>
    public ExternalServiceException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes an external service failure with its cause.</summary>
    public ExternalServiceException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>Represents an external service timeout.</summary>
public sealed class ExternalServiceTimeoutException : ExternalServiceException
{
    /// <summary>Initializes an external service timeout.</summary>
    public ExternalServiceTimeoutException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>Represents an invalid response from an external service.</summary>
public sealed class InvalidExternalResponseException : ExternalServiceException
{
    /// <summary>Initializes an invalid external response failure.</summary>
    public InvalidExternalResponseException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes an invalid external response failure with its cause.</summary>
    public InvalidExternalResponseException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
