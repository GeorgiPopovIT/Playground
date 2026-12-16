using GraphQLTutorial.GraphQL.Data;
using Microsoft.EntityFrameworkCore;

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
    .AddDbContextCursorPagingProvider();


var app = builder.Build();

app.MapGraphQL();

await app.RunWithGraphQLCommandsAsync(args);