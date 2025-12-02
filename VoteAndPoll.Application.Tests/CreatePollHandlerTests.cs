using Moq;
using VoteAndPoll.Application.Absructions;
using VoteAndPoll.Application.Features.Polls.Commands;
using VoteAndPoll.Domain.Entities;

namespace VoteAndPoll.Application.Tests;

[TestFixture]
public class CreatePollHandlerTests
{
    private Mock<IPollRepository> _mockPollRepository;
    private CreatePollHandler _handler;

    [SetUp]
    public void Setup()
    {
        _mockPollRepository = new Mock<IPollRepository>();
        _handler = new CreatePollHandler(_mockPollRepository.Object);
    }

    [Test]
    public async Task Handle_WithValidCommand_ShouldCreateAndAddPoll()
    {
        var command = new CreatePollCommand
        {
            Question = "What is your favorite color?",
            Options = new List<string> { "Red", "Blue", "Green" },
            IsOpen = true,
            ShouldCloseAtUtc = null
        };

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.Not.Empty);
        Assert.That(Guid.TryParse(result, out _), Is.True);
        _mockPollRepository.Verify(x => x.Add(It.IsAny<Poll>(), CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Handle_WithClosingTime_ShouldCreatePollWithClosingTime()
    {
        var closingTime = DateTime.UtcNow.AddHours(2);
        var command = new CreatePollCommand
        {
            Question = "Test Question",
            Options = new List<string> { "Option1", "Option2" },
            IsOpen = true,
            ShouldCloseAtUtc = closingTime
        };

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.That(result, Is.Not.Null);
        _mockPollRepository.Verify(x => x.Add(It.Is<Poll>(p => 
            p.ShouldCloseAtUtc == closingTime), CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Handle_WithMultipleOptions_ShouldCreatePollWithAllOptions()
    {
        var options = new List<string> { "A", "B", "C", "D" };
        var command = new CreatePollCommand
        {
            Question = "Multiple Choice",
            Options = options,
            IsOpen = true,
            ShouldCloseAtUtc = null
        };

        var result = await _handler.Handle(command, CancellationToken.None);

        _mockPollRepository.Verify(x => x.Add(It.Is<Poll>(p => 
            p.Options.Count == 4), CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Handle_WithClosedPoll_ShouldCreateClosedPoll()
    {
        var command = new CreatePollCommand
        {
            Question = "Closed Poll",
            Options = new List<string> { "Yes", "No" },
            IsOpen = false,
            ShouldCloseAtUtc = null
        };

        var result = await _handler.Handle(command, CancellationToken.None);

        _mockPollRepository.Verify(x => x.Add(It.Is<Poll>(p => 
            !p.IsOpen), CancellationToken.None), Times.Once);
    }
}