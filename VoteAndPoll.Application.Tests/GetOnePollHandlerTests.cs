using Moq;
using VoteAndPoll.Application.Absructions;
using VoteAndPoll.Application.DTOs;
using VoteAndPoll.Application.Features.Polls.Queries.GetOnePoll;
using VoteAndPoll.Application.Exceptions;
using VoteAndPoll.Domain.Entities;

namespace VoteAndPoll.Application.Tests;

[TestFixture]
public class GetOnePollHandlerTests
{
    private Mock<IPollRepository> _mockPollRepository;
    private GetOnePollHandler _handler;

    [SetUp]
    public void Setup()
    {
        _mockPollRepository = new Mock<IPollRepository>();
        _handler = new GetOnePollHandler(_mockPollRepository.Object);
    }

    [Test]
    public async Task Handle_WithExistingPollId_ShouldReturnPollDto()
    {
        var pollId = Guid.NewGuid();
        var query = new GetOneQuery { PollId = pollId };
        var poll = Poll.Create("Test Question", true, null, new List<string> { "Yes", "No" });
        
        _mockPollRepository
            .Setup(x => x.GetById(pollId, CancellationToken.None))
            .ReturnsAsync(poll);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.That(result, Is.TypeOf<PollDto>());
        Assert.That(result.Question, Is.EqualTo("Test Question"));
        Assert.That(result.IsOpen, Is.EqualTo(true));
        _mockPollRepository.Verify(x => x.GetById(pollId, CancellationToken.None), Times.Once);
    }

    [Test]
    public void Handle_WithNonExistentPollId_ShouldThrowKeyNotFoundException()
    {
        var pollId = Guid.NewGuid();
        var query = new GetOneQuery { PollId = pollId };
        
        _mockPollRepository
            .Setup(x => x.GetById(pollId, CancellationToken.None))
            .ReturnsAsync((Poll)null!);

        var ex = Assert.ThrowsAsync<KeyNotFoundException>(() => _handler.Handle(query, CancellationToken.None));
        Assert.That(ex.Message, Does.Contain("poll key is not found"));
    }

    [Test]
    public async Task Handle_ShouldMapPollToDto()
    {
        var pollId = Guid.NewGuid();
        var query = new GetOneQuery { PollId = pollId };
        var options = new List<string> { "Option A", "Option B", "Option C" };
        var poll = Poll.Create("Multi-choice question", true, null, options);
        
        _mockPollRepository
            .Setup(x => x.GetById(pollId, CancellationToken.None))
            .ReturnsAsync(poll);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.That(result.Options.Count, Is.EqualTo(3));
        Assert.That(result.Options[0].Text, Is.EqualTo("Option A"));
        Assert.That(result.Options[1].Text, Is.EqualTo("Option B"));
        Assert.That(result.Options[2].Text, Is.EqualTo("Option C"));
    }

    [Test]
    public async Task Handle_WithClosedPoll_ShouldReturnClosedPollDto()
    {
        var pollId = Guid.NewGuid();
        var query = new GetOneQuery { PollId = pollId };
        var poll = Poll.Create("Closed Poll", false, null, new List<string> { "Yes", "No" });
        
        _mockPollRepository
            .Setup(x => x.GetById(pollId, CancellationToken.None))
            .ReturnsAsync(poll);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.That(result.IsOpen, Is.EqualTo(false));
    }

    [Test]
    public async Task Handle_WithCancellationToken_ShouldPassToken()
    {
        var pollId = Guid.NewGuid();
        var query = new GetOneQuery { PollId = pollId };
        var cts = new CancellationTokenSource();
        var poll = Poll.Create("Test", true, null, new List<string> { "A" });
        
        _mockPollRepository
            .Setup(x => x.GetById(pollId, cts.Token))
            .ReturnsAsync(poll);

        await _handler.Handle(query, cts.Token);

        _mockPollRepository.Verify(x => x.GetById(pollId, cts.Token), Times.Once);
    }

    [Test]
    public async Task Handle_ShouldReturnPollIdAsString()
    {
        var pollId = Guid.NewGuid();
        var query = new GetOneQuery { PollId = pollId };
        var poll = Poll.Create("Test", true, null, new List<string> { "A" });
        
        _mockPollRepository
            .Setup(x => x.GetById(pollId, CancellationToken.None))
            .ReturnsAsync(poll);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.That(result.PollId, Is.EqualTo(poll.Id.ToString()));
    }
}
