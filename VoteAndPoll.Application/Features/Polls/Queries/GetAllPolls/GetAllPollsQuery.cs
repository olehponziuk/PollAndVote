using MediatR;
using VoteAndPoll.Application.DTOs;
using VoteAndPoll.Domain.Entities;

namespace VoteAndPoll.Application.Features.Polls.Queries.GetAllPolls;

public class GetAllPollsQuery : IRequest<IEnumerable<PollDto>>
{
    public int Page { get; set; }
    public int PageSize { get; set; }
}