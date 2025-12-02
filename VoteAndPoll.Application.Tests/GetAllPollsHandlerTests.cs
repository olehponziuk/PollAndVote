using Moq;
using VoteAndPoll.Application.Absructions;
using VoteAndPoll.Application.DTOs;
using VoteAndPoll.Application.Features.Polls.Queries.GetAllPolls;
using VoteAndPoll.Domain.Entities;

namespace VoteAndPoll.Application.Tests;

[TestFixture]
public class GetAllPollsHandlerTests
{
    private Mock<IPollRepository> _mockPollRepository;
    private GetAllPollsHandler _handler;

    [SetUp]
    public void Setup()
    {
        _mockPollRepository = new Mock<IPollRepository>();
        _handler = new GetAllPollsHandler(_mockPollRepository.Object);
    }

    [Test]
    public async Task Handle_WithValidQuery_ShouldReturnPollsFromRepository()
    {
        var query = new GetAllPollsQuery { Page = 1, PageSize = 10 };
        var polls = new List<Poll>
        {
            Poll.Create("Question 1", true, null, new List<string> { "Yes", "No" }),
            Poll.Create("Question 2", false, null, new List<string> { "Option A", "Option B" })
        };

        _mockPollRepository
            .Setup(x => x.GetAll(1, 10, CancellationToken.None))
            .ReturnsAsync(polls);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count(), Is.EqualTo(2));
        _mockPollRepository.Verify(x => x.GetAll(1, 10, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Handle_WithEmptyList_ShouldReturnEmptyEnumerable()
    {
        var query = new GetAllPollsQuery { Page = 1, PageSize = 10 };
        _mockPollRepository
            .Setup(x => x.GetAll(1, 10, CancellationToken.None))
            .ReturnsAsync(new List<Poll>());

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count(), Is.EqualTo(0));
    }

    [Test]
    public async Task Handle_WithDifferentPages_ShouldPassCorrectPageParameters()
    {
        var query = new GetAllPollsQuery { Page = 2, PageSize = 20 };
        _mockPollRepository
            .Setup(x => x.GetAll(2, 20, CancellationToken.None))
            .ReturnsAsync(new List<Poll>());

        await _handler.Handle(query, CancellationToken.None);

        _mockPollRepository.Verify(x => x.GetAll(2, 20, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Handle_ShouldMapPollsToDto()
    {
        var query = new GetAllPollsQuery { Page = 1, PageSize = 10 };
        var poll = Poll.Create("Test Question", true, null, new List<string> { "A", "B" });
        _mockPollRepository
            .Setup(x => x.GetAll(1, 10, CancellationToken.None))
            .ReturnsAsync(new List<Poll> { poll });

        var result = await _handler.Handle(query, CancellationToken.None);

        var dtoList = result.ToList();
        Assert.That(dtoList[0], Is.TypeOf<PollDto>());
        Assert.That(dtoList[0].Question, Is.EqualTo("Test Question"));
        Assert.That(dtoList[0].IsOpen, Is.EqualTo(true));
        Assert.That(dtoList[0].Options.Count, Is.EqualTo(2));
    }

    [Test]
    public async Task Handle_WithCancellationToken_ShouldPassToken()
    {
        var cts = new CancellationTokenSource();
        var query = new GetAllPollsQuery { Page = 1, PageSize = 10 };
        _mockPollRepository
            .Setup(x => x.GetAll(1, 10, cts.Token))
            .ReturnsAsync(new List<Poll>());

        await _handler.Handle(query, cts.Token);

        _mockPollRepository.Verify(x => x.GetAll(1, 10, cts.Token), Times.Once);
    }
}
