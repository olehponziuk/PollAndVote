using MediatR;
using VoteAndPoll.Domain.Entities;

namespace VoteAndPoll.Application.Features.Polls.Commands;

public class CreatePollCommand : IRequest<string?>
{
    public string Question { get; set; }
    public List<string> Options { get; set; }
    public bool IsOpen { get; set; }
    public DateTime? ShouldCloseAtUtc { get;  set; }
}