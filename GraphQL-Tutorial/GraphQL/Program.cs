using GraphQLTutorial.GraphQL.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddDbContext<ApplicationDbContext>(
        options => options.UseNpgsql("Host=localhost;Port=5432;Database=ConferencePlanner;Username=gorges;Password=123456"))
    .AddGraphQLServer()
    .AddGraphQLTypes();


var app = builder.Build();

app.MapGraphQL();

await app.RunWithGraphQLCommandsAsync(args);