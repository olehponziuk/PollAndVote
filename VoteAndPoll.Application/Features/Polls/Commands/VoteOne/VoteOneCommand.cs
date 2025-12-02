using MediatR;
using VoteAndPoll.Application.DTOs;

namespace VoteAndPoll.Application.Features.Polls.Commands;

public class VoteOneCommand : IRequest<VoteRequest>
{
    public Guid PollId { get; set; }
    public int OptionIndex { get; set; }
}