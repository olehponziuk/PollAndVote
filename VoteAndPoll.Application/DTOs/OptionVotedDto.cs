namespace VoteAndPoll.Application.DTOs;

public record OptionVotedDto
(
    string OptionId,
    int VotesCount,
    string Text
);