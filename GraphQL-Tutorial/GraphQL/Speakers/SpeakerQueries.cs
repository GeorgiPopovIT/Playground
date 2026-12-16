using GraphQLTutorial.GraphQL.Data;
using GraphQLTutorial.GraphQL.Speakers;
using GreenDonut.Data;
using HotChocolate.Execution;
using Microsoft.EntityFrameworkCore;

namespace GraphQLTutorial.GraphQL;

public class Queries
{
    [UsePaging]
    public static IQueryable<Speaker> GetSpeakers(ApplicationDbContext dbContext)
    {
        return dbContext.Speakers.AsNoTracking().OrderBy(s => s.Name).ThenBy(s => s.Id);
    }
    //[Query]
    //public static async Task<IEnumerable<Speaker>> GetSpeakersAsync(
    //     ApplicationDbContext dbContext,
    //     CancellationToken cancellationToken)
    //{
    //    var speakers = await dbContext.Speakers.AsNoTracking().ToListAsync(cancellationToken);

    //    return speakers;
    //}

    [NodeResolver]
    public static async Task<Speaker> GetSpeakerByIdAsync(
        int id,
        ISpeakerByIdDataLoader speakerById,
        ISelection selection,
        CancellationToken cancellationToken)
    {
        var speakers = await speakerById.Select(selection).LoadAsync(id, cancellationToken);
        return speakers;
    }

    public static async Task<IEnumerable<Speaker>> GetSpeakersByIdAsync(
    [ID<Speaker>] int[] ids,
    ISpeakerByIdDataLoader speakerById,
    CancellationToken cancellationToken)
    {
        return await speakerById.LoadRequiredAsync(ids, cancellationToken);
    }
}
