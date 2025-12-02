using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using VoteAndPoll.Domain.Exceptions;

namespace VoteAndPoll.Domain.Entities;

[BsonIgnoreExtraElements]
public class Poll
{
    [BsonId]
    public Guid Id { get; private set; }

    public string Question { get; private set; }
    public List<PollOption> Options { get; private set; }
    private bool _isOpen;
    public bool IsOpen
    {
        get
        {
            if (_isOpen && ShouldCloseAtUtc.HasValue && DateTime.UtcNow >= ShouldCloseAtUtc.Value)
                _isOpen = false;
            return _isOpen;
        }
        private set => _isOpen = value;
    }
    public DateTime CreatedAtUtc { get; private set; }
    [BsonElement("v")]
    public int Version { get; private set; } = 0;
    public DateTime? ShouldCloseAtUtc { get; private set; }

    private Poll(string question, bool isOpen, DateTime? shouldCloseAtUtc = null, List<PollOption>? list = null)
    {
        Id = Guid.NewGuid();
        Question = question;
        IsOpen = isOpen;
        ShouldCloseAtUtc = shouldCloseAtUtc;
        Options = list ?? new List<PollOption>();
        CreatedAtUtc = DateTime.UtcNow;
    }

    public static Poll Create(string question, bool isOpen, DateTime? shouldCloseAtUtc = null,
        List<string>? list = null)
    {
        List<PollOption?> options = list.Select(o => new PollOption(o)).ToList();
        return new Poll(question, isOpen, shouldCloseAtUtc, options);
    }

    public void AddPollOption(string text)
    {
        bool isUniqe = Options
            .FirstOrDefault(o => o.Text == text) == null;
        if (!isUniqe)
        {
            throw new AlreadyExistsException("Record with same text");
        }

        PollOption option = new PollOption(text);
        Options.Add(option);
    }

    public void RemovePollOption(PollOption option)
    {
        if(Options.Contains(option))
            Options.Remove(option);
    }
    
    public bool AddVote(Guid key)
    {
        var option = Options.FirstOrDefault(o=> o.Id == key);
        if (option == null)
            throw new NullReferenceException("Option does not exist in Options.");
        if (!_isOpen)
            return false;
        ++option;
        return true;
    }
}
[BsonIgnoreExtraElements]
public class PollOption
{
    public Guid Id { get; private set; }
    public string Text { get; set; }
    [BsonElement("votes")]
    public int VotesCount { get; private set; } = 0;

    public static PollOption operator ++(PollOption option)
    {
        option.VotesCount++;
        return option;
    }

    public PollOption(string text)
    {
        Id = Guid.NewGuid();
        Text = text;
        VotesCount = 0;
    }
}