using VoteAndPoll.Application.DTOs;

namespace VoteAndPoll.Abstructions;

public interface INotifier
{
    Task NotifyPollUpdated(PollDto poll);
    Task NotifyPollClosed(string pollId);
    
    Task NotifyPollVoted(VoteDto vote);
}
