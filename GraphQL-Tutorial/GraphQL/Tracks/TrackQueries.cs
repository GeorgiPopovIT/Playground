using GraphQLTutorial.GraphQL.Data;
using GreenDonut.Data;
using HotChocolate.Execution;
using Microsoft.EntityFrameworkCore;

namespace GraphQLTutorial.GraphQL.Tracks;

[QueryType]
public static partial class TrackQueries
{

    [UsePaging]
    public static IQueryable<Track> GetTracks(ApplicationDbContext dbContext)
    {
        return dbContext.Tracks.AsNoTracking().OrderBy(t => t.Name).ThenBy(t => t.Id);
    }

    //public static async Task<IEnumerable<Track>> GetTracksAsync(
    //    ApplicationDbContext dbContext,
    //    CancellationToken cancellationToken)
    //{
    //    return await dbContext.Tracks.AsNoTracking().ToListAsync(cancellationToken);
    //}

    [NodeResolver]
    public static async Task<Track?> GetTrackByIdAsync(
        int id,
        ITrackByIdDataLoader trackById,
        ISelection selection,
        CancellationToken cancellationToken)
    {
        return await trackById.Select(selection).LoadAsync(id, cancellationToken);
    }

    public static async Task<IEnumerable<Track>> GetTracksByIdAsync(
        [ID<Track>] int[] ids,
        ITrackByIdDataLoader trackById,
        ISelection selection,
        CancellationToken cancellationToken)
    {
        return await trackById.Select(selection).LoadRequiredAsync(ids, cancellationToken);
    }
}
