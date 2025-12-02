using MediatR;
using VoteAndPoll.Application.Absructions;

namespace VoteAndPoll.Application.Features.Polls.Commands.DeletePoll;

public class DeletePollHandler : IRequestHandler<DeletePollCommand, Unit>
{
    private readonly IPollRepository _pollRepository;

    public DeletePollHandler(IPollRepository pollRepository)
    {
        _pollRepository = pollRepository;
    }


    public async Task<Unit> Handle(DeletePollCommand request, CancellationToken cancellationToken)
    {
        await _pollRepository.Remove(request.PollId, cancellationToken);
        return Unit.Value;
    }
}

