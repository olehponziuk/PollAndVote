namespace VoteAndPoll.Application.DTOs;

public record VoteDto
(
    Guid PollId,
    int OptionIndex
);