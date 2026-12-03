using GraphQLTutorial.GraphQL.Data;
using Microsoft.EntityFrameworkCore;

namespace GraphQLTutorial.GraphQL;

public class Queries
{
    [Query]
    public static async Task<IEnumerable<Speaker>> GetSpeakersAsync(
       ApplicationDbContext dbContext,
       CancellationToken cancellationToken)
    {
        return await dbContext.Speakers.AsNoTracking().ToListAsync(cancellationToken);
    }
}
