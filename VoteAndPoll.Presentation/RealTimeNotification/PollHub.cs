using MediatR;
using Microsoft.AspNetCore.SignalR;
using VoteAndPoll.Abstructions;
using VoteAndPoll.Application.Features.Polls.Commands;

namespace VoteAndPoll.Infrastructure.RealTimeNotification;

public class PollHub : Hub<IPollsClient>
{
    private readonly IMediator _mediator;

    public PollHub(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task JoinToPoll(string pollId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, pollId);
    }

    public async Task LeaveFromPoll(string pollId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, pollId);
    }

    public async Task VoteForOption(VoteOneCommand request)
    {
        await _mediator.Send(request);
    }
}