namespace VoteAndPoll.Domain.Exceptions;

public class AlreadyExistsException : Exception
{
    public AlreadyExistsException(string itemName) : base($"{itemName} already exists!")
    {
    
    }
    
}