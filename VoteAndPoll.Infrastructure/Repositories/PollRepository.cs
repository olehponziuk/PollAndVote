using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using VoteAndPoll.Application.Absructions;
using VoteAndPoll.Domain.Entities;

namespace VoteAndPoll.Infrastructure.Repositories;

public class PollRepository : IPollRepository
{
    private IMongoCollection<Poll> _polls;

    public PollRepository(IMongoDatabase db)
    {
        _polls = db.GetCollection<Poll>("polls");
    }
    
    public async Task<ICollection<Poll>> GetAll(int page, int pageSize, CancellationToken ct)
    {
        if (page <= 0)
            page = 1;
        int skip = pageSize * (page - 1);
        int take;
        if(pageSize < 3)
            take = 3;
        else if (pageSize > 20)
            take = 20;
        else
            take = pageSize;
        
        return await _polls.Find(FilterDefinition<Poll>.Empty)
            .Skip(skip)
            .Limit(take)
            .ToListAsync(ct);
    }

    public async Task<Poll?> GetById(Guid key, CancellationToken ct)
    {
        var filter = Builders<Poll>.Filter.Eq(p => p.Id, key);
        var poll = await _polls.Find(filter).FirstOrDefaultAsync(ct);
        return poll;
    }

    public async Task Add(Poll poll, CancellationToken ct)
    {
        await _polls.InsertOneAsync(poll, cancellationToken: ct);
    }

    public async Task Remove(Guid key, CancellationToken ct)
    {
        var filter = Builders<Poll>.Filter.Eq(p => p.Id, key);
        await _polls.DeleteOneAsync(filter, cancellationToken: ct);
    }

    public async Task Update(Poll data, CancellationToken ct)
    {
        var filter = Builders<Poll>.Filter.Eq(p => p.Id, data.Id);
        var update = Builders<Poll>.Update
            .Set(p => p.IsOpen, data.IsOpen)
            .Set(p => p.Options, data.Options);
        await _polls.ReplaceOneAsync(filter, data, cancellationToken: ct);
    }
}