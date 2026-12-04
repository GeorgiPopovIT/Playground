using GraphQLTutorial.GraphQL.Data;
using GreenDonut.Data;
using Microsoft.EntityFrameworkCore;

namespace GraphQLTutorial.GraphQL.Speakers;

public static class SpeakerDataLoaders
{
    [DataLoader]
    public static async Task<IReadOnlyDictionary<int, Speaker>> SpeakerByIdAsync(
        IReadOnlyList<int> ids,
        ApplicationDbContext dbContext,
        ISelectorBuilder selector,
        CancellationToken cancellationToken)
    {
        var speakers = dbContext.Speakers
            .AsNoTracking()
            .Where(s => ids.Contains(s.Id));
        speakers = speakers.Select(s => s.Id, selector);
        var speakersDict = await speakers.ToDictionaryAsync(s => s.Id, cancellationToken);

        return speakersDict;
    }

    [DataLoader]
    public static async Task<IReadOnlyDictionary<int, Session[]>> SessionsBySpeakerIdAsync(
    IReadOnlyList<int> speakerIds,
    ApplicationDbContext dbContext,
    ISelectorBuilder selector,
    CancellationToken cancellationToken)
    {
        var speakers = await dbContext.Speakers
            .AsNoTracking()
            .Where(s => speakerIds.Contains(s.Id))
            .Select(s => s.Id, s => s.Sessions, selector)
            .ToDictionaryAsync(r => r.Key, r => r.Value.ToArray(), cancellationToken);

        return speakers;
    }
}
