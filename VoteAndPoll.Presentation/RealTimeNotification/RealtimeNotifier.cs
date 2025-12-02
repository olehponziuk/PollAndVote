using MediatR;
using Microsoft.AspNetCore.SignalR;
using VoteAndPoll.Abstructions;
using VoteAndPoll.Application.DTOs;

namespace VoteAndPoll.Infrastructure.RealTimeNotification;

public class RealtimeNotifier : INotifier
{
    private readonly IHubContext<PollHub, IPollsClient> _hubContext;

    public RealtimeNotifier(IHubContext<PollHub, IPollsClient> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task NotifyPollUpdated(PollDto poll)
    {
        await _hubContext.Clients.Group(poll.PollId).PollUpdated(poll);
    }

    public async Task NotifyPollClosed(string pollId)
    {
        await _hubContext.Clients.Group(pollId).PollClosed(pollId);
    }

    public async Task NotifyPollVoted(VoteDto vote)
    {
        await _hubContext.Clients.Group(vote.PollId.ToString()).PollVoted(vote);
    }
}