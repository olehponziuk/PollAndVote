using MediatR;
using VoteAndPoll.Application.Absructions;
using VoteAndPoll.Application.DTOs;
using VoteAndPoll.Domain.Entities;
using VoteAndPoll.Application.DTOs.Mappers;
using VoteAndPoll.Application.Exceptions;

namespace VoteAndPoll.Application.Features.Polls.Queries.GetOnePoll;

public class GetOnePollHandler : IRequestHandler<GetOneQuery, PollDto>
{
    private readonly IPollRepository _pollRepository;

    public GetOnePollHandler(IPollRepository pollRepository)
    {
        _pollRepository = pollRepository;
    }

    public async Task<PollDto> Handle(GetOneQuery request, CancellationToken cancellationToken)
    {
        var poll = await _pollRepository.GetById(request.PollId, cancellationToken);
        if (poll == null)
        {
            throw new KeyNotFoundException("poll key is not found!");
        }

        var resultPoll = PollMapper.MapToUpdatedDto(poll);
        if (resultPoll == null)
        {
            throw new ObjectNotMappedException("Mapping from Poll to PollDto did`t succeed");
        }

        return resultPoll;
    }
}