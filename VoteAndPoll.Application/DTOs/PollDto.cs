namespace VoteAndPoll.Application.DTOs;

public record PollDto
(
    string PollId,
    bool IsOpen, 
    string Question,
    List<OptionVotedDto> Options
);