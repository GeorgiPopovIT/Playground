using GraphQLTutorial.GraphQL.Data;
using GraphQLTutorial.GraphQL.Extensions;
using GreenDonut.Data;
using HotChocolate.Execution;
using HotChocolate.Types.Pagination;

namespace GraphQLTutorial.GraphQL.Tracks;

[ObjectType<Track>]
public static partial class TrackType
{
    [UsePaging]
    public static async Task<Connection<Session>> GetSessionsAsync(
     [Parent] Track track,
     ISessionsByTrackIdDataLoader sessionsByTrackId,
     PagingArguments pagingArguments,
     ISelection selection,
     CancellationToken cancellationToken)
    {
        return await sessionsByTrackId
            .With(pagingArguments)
            .Select(selection)
            .LoadAsync(track.Id, cancellationToken)
            .ToConnectionAsync();
    }   

    static partial void Configure(IObjectTypeDescriptor<Track> descriptor)
    {
        descriptor
            .Field(t => t.Name)
            .ParentRequires(nameof(Track.Name))
            .UseUpperCase();
    }

}