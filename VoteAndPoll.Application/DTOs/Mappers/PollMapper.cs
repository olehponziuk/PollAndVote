using VoteAndPoll.Domain.Entities;

namespace VoteAndPoll.Application.DTOs.Mappers;

public static class PollMapper
{
    public static PollDto MapToUpdatedDto(Poll poll)
    {
        var dtoList = new PollDto(
            poll.Id.ToString(),
            poll.IsOpen,
            poll.Question,
            poll.Options.Select(o =>
                new OptionVotedDto(
                    o.Id.ToString(),
                    o.VotesCount,
                    o.Text
                )
            ).ToList()
        );

        return dtoList;
    }
}