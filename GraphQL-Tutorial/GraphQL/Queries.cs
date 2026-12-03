using GraphQLTutorial.GraphQL.Data;
using GreenDonut.Data;
using HotChocolate.Execution;
using Microsoft.EntityFrameworkCore;

namespace GraphQLTutorial.GraphQL;

public class Queries
{
    [Query]
    public static async Task<IEnumerable<Speaker>> GetSpeakersAsync(
         ApplicationDbContext dbContext,
         CancellationToken cancellationToken)
    {
        var speakers = await dbContext.Speakers.AsNoTracking().ToListAsync(cancellationToken);

        return speakers;
    }

    [Query]
    public static async Task<Speaker?> GetSpeakerAsync(
        int id,
        ISpeakerByIdDataLoader speakerById,
        ISelection selection,
        CancellationToken cancellationToken)
    {
        var speakers = await speakerById.Select(selection).LoadAsync(id, cancellationToken);

        return speakers;
    }
}
