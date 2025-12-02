using MongoDB.Bson;
using VoteAndPoll.Domain.Entities;

namespace VoteAndPoll.Application.Absructions;

public interface IPollRepository
{
    public Task<ICollection<Poll>> GetAll(int page, int pageSize, CancellationToken ct);

    public Task<Poll?> GetById(Guid key, CancellationToken ct);

    public Task Add(Poll poll, CancellationToken ct);

    public Task Remove(Guid key, CancellationToken ct);

    public Task Update(Poll data, CancellationToken ct);
}