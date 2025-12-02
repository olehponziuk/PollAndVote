using VoteAndPoll.Application.DTOs;

namespace VoteAndPoll.Abstructions;

public interface IPollsClient
{
    Task PollUpdated(PollDto poll);
    Task PollClosed(string pollId);
    Task PollVoted(VoteDto vote);
}