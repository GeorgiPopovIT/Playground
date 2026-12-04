using GraphQLTutorial.GraphQL.Data;
using GraphQLTutorial.GraphQL.Sessions;
using HotChocolate.Execution;
using GreenDonut.Data;
using Microsoft.EntityFrameworkCore;

namespace GraphQLTutorial.GraphQL.Speakers;

[QueryType]
public static partial class SessionQueries
{
    public static async Task<IEnumerable<Session>> GetSessionsAsync(
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken)
    {
        return await dbContext.Sessions.AsNoTracking().ToListAsync(cancellationToken);
    }

    [NodeResolver]
    public static async Task<Session?> GetSessionByIdAsync(
        int id,
        ISessionByIdDataLoader sessionById,
        ISelection selection,
        CancellationToken cancellationToken)
    {
        return await sessionById.Select(selection).LoadAsync(id, cancellationToken);
    }

    public static async Task<IEnumerable<Session>> GetSessionsByIdAsync(
        [ID<Session>] int[] ids,
        ISessionByIdDataLoader sessionById,
        ISelection selection,
        CancellationToken cancellationToken)
    {
        return await sessionById.Select(selection).LoadRequiredAsync(ids, cancellationToken);
    }
}
