using MediatR;
using VoteAndPoll.Application.Absructions;
using VoteAndPoll.Application.DTOs;
using VoteAndPoll.Application.DTOs.Mappers;
using VoteAndPoll.Domain.Entities;

namespace VoteAndPoll.Application.Features.Polls.Queries.GetAllPolls;

public class GetAllPollsHandler : IRequestHandler<GetAllPollsQuery, IEnumerable<PollDto>>
{
    private readonly IPollRepository _pollRepository;

    public GetAllPollsHandler(IPollRepository pollRepository)
    {
        _pollRepository = pollRepository;
    }

    public async Task<IEnumerable<PollDto>> Handle(GetAllPollsQuery request, CancellationToken cancellationToken)
    {
        ICollection<Poll> polls = await _pollRepository.GetAll(request.Page, request.PageSize, cancellationToken);
        var resultList = polls.Select(PollMapper.MapToUpdatedDto);
        return resultList;
    }
}