using System;
using System.Runtime.Serialization;

[Serializable]
public class UnreachableException : Exception
{
    public UnreachableException()
    {}

    public UnreachableException(string message) : base($"UnreachableException : {message}")
    {}

    public UnreachableException(string message, Exception innerException) : base($"UnreachableException : {message}", innerException)
    {}

    protected UnreachableException(SerializationInfo info, StreamingContext context) : base(info, context)
    {}
}