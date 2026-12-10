using GraphQLTutorial.GraphQL.Data;
using GraphQLTutorial.GraphQL.Extensions;
using GreenDonut.Data;
using HotChocolate.Execution;

namespace GraphQLTutorial.GraphQL.Tracks;

[ObjectType<Track>]
public static partial class TrackType
{
    public static async Task<IEnumerable<Session>> GetSessionsAsync(
        [Parent] Track track,
        ISessionsByTrackIdDataLoader sessionsByTrackId,
        ISelection selection,
        CancellationToken cancellationToken)
    {
        return await sessionsByTrackId
            .Select(selection)
            .LoadRequiredAsync(track.Id, cancellationToken);
    }

    static partial void Configure(IObjectTypeDescriptor<Track> descriptor)
    {
        descriptor
            .Field(t => t.Name)
            .ParentRequires(nameof(Track.Name))
            .UseUpperCase();
    }

}