using GraphQLTutorial.GraphQL.Data;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services
    .AddDbContext<ApplicationDbContext>(
        options => options.UseNpgsql(connectionString))
    .AddGraphQLServer()
    .AddGraphQLTypes()
    .AddGlobalObjectIdentification()
    .AddMutationConventions()
    .AddPagingArguments()
    .AddFiltering()
    .AddSorting()
    .AddRedisSubscriptions(_ => ConnectionMultiplexer.Connect("127.0.0.1:6379"))
    .AddDbContextCursorPagingProvider();


var app = builder.Build();

app.MapGraphQL();
app.UseWebSockets();

await app.RunWithGraphQLCommandsAsync(args);