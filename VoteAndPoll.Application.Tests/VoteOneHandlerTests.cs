using Moq;
using VoteAndPoll.Abstructions;
using VoteAndPoll.Application.Absructions;
using VoteAndPoll.Application.DTOs;
using VoteAndPoll.Application.Features.Polls.Commands;
using VoteAndPoll.Domain.Entities;

namespace VoteAndPoll.Application.Tests;

[TestFixture]
public class VoteOneHandlerTests
{
    private Mock<IPollRepository> _mockPollRepository;
    private Mock<INotifier> _mockNotifier;
    private VoteOneHandler _handler;

    [SetUp]
    public void Setup()
    {
        _mockPollRepository = new Mock<IPollRepository>();
        _mockNotifier = new Mock<INotifier>();
        _handler = new VoteOneHandler(_mockPollRepository.Object, _mockNotifier.Object);
    }

    [Test]
    public async Task Handle_WithValidVote_ShouldAddVoteAndNotify()
    {
        var pollId = Guid.NewGuid();
        var command = new VoteOneCommand { PollId = pollId, OptionIndex = 0 };
        var poll = Poll.Create("Test", true, null, new List<string> { "Yes", "No" });
        
        _mockPollRepository
            .Setup(x => x.GetById(pollId, CancellationToken.None))
            .ReturnsAsync(poll);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.That(result.Success, Is.EqualTo(true));
        _mockPollRepository.Verify(x => x.Update(It.IsAny<Poll>(), CancellationToken.None), Times.Once);
        _mockNotifier.Verify(x => x.NotifyPollVoted(It.IsAny<VoteDto>()), Times.Once);
    }

    [Test]
    public void Handle_WithNonExistentPoll_ShouldThrowKeyNotFoundException()
    {
        var pollId = Guid.NewGuid();
        var command = new VoteOneCommand { PollId = pollId, OptionIndex = 0 };
        
        _mockPollRepository
            .Setup(x => x.GetById(pollId, CancellationToken.None))
            .ReturnsAsync((Poll)null!);

        var ex = Assert.ThrowsAsync<KeyNotFoundException>(() => _handler.Handle(command, CancellationToken.None));
        Assert.That(ex.Message, Does.Contain("PollId not found"));
    }

    [Test]
    public async Task Handle_WithClosedPoll_ShouldReturnUnsuccessful()
    {
        var pollId = Guid.NewGuid();
        var command = new VoteOneCommand { PollId = pollId, OptionIndex = 0 };
        var poll = Poll.Create("Closed Poll", false, null, new List<string> { "Yes", "No" });
        
        _mockPollRepository
            .Setup(x => x.GetById(pollId, CancellationToken.None))
            .ReturnsAsync(poll);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.That(result.Success, Is.EqualTo(false));
        _mockPollRepository.Verify(x => x.Update(It.IsAny<Poll>(), It.IsAny<CancellationToken>()), Times.Never);
        _mockNotifier.Verify(x => x.NotifyPollVoted(It.IsAny<VoteDto>()), Times.Never);
    }

    [Test]
    public void Handle_WithInvalidOptionIndex_ShouldThrowException()
    {
        var pollId = Guid.NewGuid();
        var command = new VoteOneCommand { PollId = pollId, OptionIndex = 10 };
        var poll = Poll.Create("Test", true, null, new List<string> { "Yes", "No" });
        
        _mockPollRepository
            .Setup(x => x.GetById(pollId, CancellationToken.None))
            .ReturnsAsync(poll);

        Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Test]
    public async Task Handle_WithValidVote_ShouldNotifyWithCorrectData()
    {
        var pollId = Guid.NewGuid();
        var optionIndex = 1;
        var command = new VoteOneCommand { PollId = pollId, OptionIndex = optionIndex };
        var poll = Poll.Create("Test", true, null, new List<string> { "A", "B", "C" });
        
        _mockPollRepository
            .Setup(x => x.GetById(pollId, CancellationToken.None))
            .ReturnsAsync(poll);

        await _handler.Handle(command, CancellationToken.None);

        _mockNotifier.Verify(x => x.NotifyPollVoted(It.Is<VoteDto>(v => 
            v.PollId == pollId && v.OptionIndex == optionIndex)), Times.Once);
    }

    [Test]
    public async Task Handle_WithMultipleVotes_ShouldIncrementVoteCount()
    {
        var pollId = Guid.NewGuid();
        var command = new VoteOneCommand { PollId = pollId, OptionIndex = 0 };
        var poll = Poll.Create("Test", true, null, new List<string> { "Yes", "No" });
        var initialVotes = poll.Options[0].VotesCount;
        
        _mockPollRepository
            .Setup(x => x.GetById(pollId, CancellationToken.None))
            .ReturnsAsync(poll);

        await _handler.Handle(command, CancellationToken.None);

        _mockPollRepository.Verify(x => x.Update(It.Is<Poll>(p => 
            p.Options[0].VotesCount == initialVotes + 1), CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Handle_WithCancellationToken_ShouldPassToken()
    {
        var pollId = Guid.NewGuid();
        var command = new VoteOneCommand { PollId = pollId, OptionIndex = 0 };
        var poll = Poll.Create("Test", true, null, new List<string> { "Yes" });
        var cts = new CancellationTokenSource();
        
        _mockPollRepository
            .Setup(x => x.GetById(pollId, cts.Token))
            .ReturnsAsync(poll);

        await _handler.Handle(command, cts.Token);

        _mockPollRepository.Verify(x => x.GetById(pollId, cts.Token), Times.Once);
    }
}
