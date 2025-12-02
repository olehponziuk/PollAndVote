using MediatR;
using VoteAndPoll.Application.Absructions;
using VoteAndPoll.Domain.Entities;

namespace VoteAndPoll.Application.Features.Polls.Commands;

public class CreatePollHandler : IRequestHandler<CreatePollCommand, string?>
{
    private readonly IPollRepository _pollRepository;

    public CreatePollHandler(IPollRepository pollRepository)
    {
        _pollRepository = pollRepository;
    }
    
    public async Task<string?> Handle(CreatePollCommand request, CancellationToken cancellationToken)
    {
        Poll poll = Poll.Create(request.Question, request.IsOpen, request.ShouldCloseAtUtc, request.Options);
        await _pollRepository.Add(poll, cancellationToken);
        return poll.Id.ToString();
    }
}