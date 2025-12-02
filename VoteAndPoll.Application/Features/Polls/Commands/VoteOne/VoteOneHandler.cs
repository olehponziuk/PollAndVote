using MediatR;
using MongoDB.Bson;
using VoteAndPoll.Abstructions;
using VoteAndPoll.Application.Absructions;
using VoteAndPoll.Application.DTOs;
using VoteAndPoll.Application.DTOs.Mappers;
using VoteAndPoll.Domain.Entities;

namespace VoteAndPoll.Application.Features.Polls.Commands;

public class VoteOneHandler : IRequestHandler<VoteOneCommand, VoteRequest>
{
    private readonly IPollRepository _pollRepository;
    private readonly INotifier _notifier;

    public VoteOneHandler(IPollRepository pollRepository, INotifier notifier)
    {
        _pollRepository = pollRepository;
        _notifier = notifier;
    }

    public async Task<VoteRequest> Handle(VoteOneCommand request, CancellationToken cancellationToken)
    {
        Poll? poll = await _pollRepository.GetById(request.PollId, cancellationToken);
        if (poll is null)
        {
            throw new KeyNotFoundException("PollId not found");
        }
        
        
        var option = poll.Options[request.OptionIndex];
        if (option is null)
        {
            throw new KeyNotFoundException("OptionId not found");
        }

        if (poll.AddVote(option.Id))
        {
            await _pollRepository.Update(poll, cancellationToken);
            await _notifier.NotifyPollVoted(new VoteDto(request.PollId, request.OptionIndex));
            return new VoteRequest(true);
        }

        return new VoteRequest(false);
    }
}