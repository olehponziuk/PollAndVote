using MediatR;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using VoteAndPoll.Abstructions;
using VoteAndPoll.Application.Absructions;
using VoteAndPoll.Application.Features.Polls.Commands;
using VoteAndPoll.Application.Features.Polls.Commands.DeletePoll;
using VoteAndPoll.Application.Features.Polls.Queries.GetAllPolls;
using VoteAndPoll.Application.Features.Polls.Queries.GetOnePoll;
using VoteAndPoll.Infrastructure.Mongo;
using VoteAndPoll.Infrastructure.RealTimeNotification;
using VoteAndPoll.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblies(typeof(CreatePollCommand).Assembly)
);
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblies(typeof(VoteOneCommand).Assembly)
);
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblies(typeof(DeletePollCommand).Assembly)
);
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblies(typeof(GetAllPollsQuery).Assembly)
);
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblies(typeof(GetOneQuery).Assembly)
);
builder.Services.AddSignalR(opt=>
    opt.EnableDetailedErrors = true);
BsonSerializer.RegisterSerializer(typeof(Guid), new GuidSerializer(GuidRepresentation.Standard));

builder.Services.AddSingleton<IMongoClient>(new MongoClient(builder.Configuration.GetSection("Mongo")
    .Get<MongoDbSettings>()
    ?.ConnectionString));

builder.Services.AddSingleton<IMongoDatabase>(sp =>
    sp.GetRequiredService<IMongoClient>().GetDatabase(
        builder.Configuration.GetSection("Mongo").Get<MongoDbSettings>()?.Databasename));

builder.Services.AddScoped<IPollRepository, PollRepository>();
builder.Services.AddScoped<INotifier, RealtimeNotifier>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});
var app = builder.Build();

app.UseCors("Frontend");
app.MapControllers();
app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();

app.MapHub<PollHub>("/hubs/poll");

app.Use(async (ctx, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        ctx.Response.StatusCode = 500;
        await ctx.Response.WriteAsJsonAsync(new { success = false, detail = ex.Message });
    }
});

app.Lifetime.ApplicationStarted.Register(async () =>
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();
    await MongoIndexes.EnsureAsync(db, CancellationToken.None);
});

app.Run();
