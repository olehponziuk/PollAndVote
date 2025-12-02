namespace VoteAndPoll.Application.Exceptions;

public class ObjectNotMappedException : Exception
{
    public ObjectNotMappedException(string message) : base(message)
    {
        
    }
}