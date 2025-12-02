namespace VoteAndPoll.Infrastructure.Mongo;

public class MongoDbSettings
{
    public string ConnectionString { get; init; } = default!;
    public string Databasename { get; init; } = default!;
}