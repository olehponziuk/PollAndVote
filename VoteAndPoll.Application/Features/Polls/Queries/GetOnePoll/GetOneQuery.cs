using MediatR;
using VoteAndPoll.Application.DTOs;
using VoteAndPoll.Domain.Entities;

namespace VoteAndPoll.Application.Features.Polls.Queries.GetOnePoll;

public class GetOneQuery : IRequest<PollDto>
{
    public Guid PollId { get; set; }
}