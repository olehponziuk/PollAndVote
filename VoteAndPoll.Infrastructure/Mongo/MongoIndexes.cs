using MongoDB.Driver;
using VoteAndPoll.Domain.Entities;

namespace VoteAndPoll.Infrastructure.Mongo;

public static class MongoIndexes
{
    public static async Task EnsureAsync(IMongoDatabase db, CancellationToken ct)
    {
        var polls = db.GetCollection<Poll>("polls");

        var idx = Builders<Poll>.IndexKeys
            .Ascending(x => x.Question)
            .Ascending(x => x.IsOpen);
        await polls.Indexes.CreateOneAsync(
            new CreateIndexModel<Poll>(idx),
            cancellationToken: ct
        );
    }
}