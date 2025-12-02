using MediatR;

namespace VoteAndPoll.Application.Features.Polls.Commands.DeletePoll;

public class DeletePollCommand : IRequest<Unit>
{
    public Guid PollId { get; set; }
}