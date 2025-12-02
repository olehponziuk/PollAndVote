using Moq;
using MediatR;
using VoteAndPoll.Application.Absructions;
using VoteAndPoll.Application.Features.Polls.Commands.DeletePoll;
using VoteAndPoll.Domain.Entities;

namespace VoteAndPoll.Application.Tests;

[TestFixture]
public class DeletePollHandlerTests
{
    private Mock<IPollRepository> _mockPollRepository;
    private DeletePollHandler _handler;

    [SetUp]
    public void Setup()
    {
        _mockPollRepository = new Mock<IPollRepository>();
        _handler = new DeletePollHandler(_mockPollRepository.Object);
    }

    [Test]
    public async Task Handle_WithValidPollId_ShouldRemovePoll()
    {
        var pollId = Guid.NewGuid();
        var command = new DeletePollCommand { PollId = pollId };
        
        _mockPollRepository
            .Setup(x => x.Remove(pollId, CancellationToken.None))
            .Returns(Task.CompletedTask);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.That(result, Is.EqualTo(Unit.Value));
        _mockPollRepository.Verify(x => x.Remove(pollId, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Handle_ShouldCallRemoveOnce()
    {
        var pollId = Guid.NewGuid();
        var command = new DeletePollCommand { PollId = pollId };
        
        _mockPollRepository
            .Setup(x => x.Remove(pollId, CancellationToken.None))
            .Returns(Task.CompletedTask);

        await _handler.Handle(command, CancellationToken.None);

        _mockPollRepository.Verify(x => x.Remove(pollId, CancellationToken.None), Times.Exactly(1));
    }

    [Test]
    public async Task Handle_WithDifferentPollIds_ShouldRemoveCorrectPoll()
    {
        var pollId1 = Guid.NewGuid();
        var pollId2 = Guid.NewGuid();
        var command1 = new DeletePollCommand { PollId = pollId1 };
        var command2 = new DeletePollCommand { PollId = pollId2 };
        
        _mockPollRepository
            .Setup(x => x.Remove(It.IsAny<Guid>(), CancellationToken.None))
            .Returns(Task.CompletedTask);

        await _handler.Handle(command1, CancellationToken.None);
        await _handler.Handle(command2, CancellationToken.None);

        _mockPollRepository.Verify(x => x.Remove(pollId1, CancellationToken.None), Times.Once);
        _mockPollRepository.Verify(x => x.Remove(pollId2, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Handle_WithCancellationToken_ShouldPassToken()
    {
        var pollId = Guid.NewGuid();
        var command = new DeletePollCommand { PollId = pollId };
        var cts = new CancellationTokenSource();
        
        _mockPollRepository
            .Setup(x => x.Remove(pollId, cts.Token))
            .Returns(Task.CompletedTask);

        await _handler.Handle(command, cts.Token);

        _mockPollRepository.Verify(x => x.Remove(pollId, cts.Token), Times.Once);
    }

    [Test]
    public async Task Handle_ShouldReturnUnitValue()
    {
        var pollId = Guid.NewGuid();
        var command = new DeletePollCommand { PollId = pollId };
        
        _mockPollRepository
            .Setup(x => x.Remove(pollId, CancellationToken.None))
            .Returns(Task.CompletedTask);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.That(result, Is.EqualTo(Unit.Value));
    }

    [Test]
    public void Handle_WhenRepositoryThrowsException_ShouldPropagateException()
    {
        var pollId = Guid.NewGuid();
        var command = new DeletePollCommand { PollId = pollId };
        
        _mockPollRepository
            .Setup(x => x.Remove(pollId, CancellationToken.None))
            .ThrowsAsync(new InvalidOperationException("Poll not found"));

        var ex = Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(command, CancellationToken.None));
        Assert.That(ex.Message, Does.Contain("Poll not found"));
    }
}
