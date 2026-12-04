using GraphQLTutorial.GraphQL.Data;
using GreenDonut.Data;
using HotChocolate.Execution;

namespace GraphQLTutorial.GraphQL.Speakers;

[ObjectType<Speaker>]
public static partial class SpeakerType
{
    [BindMember(nameof(Speaker.Sessions))]
    public static async Task<IEnumerable<Session>> GetSessionsAsync(
        [Parent] Speaker speaker,
        ISessionsBySpeakerIdDataLoader sessionsBySpeakerId,
        ISelection selection,
        CancellationToken cancellationToken)
    {
        var sessions = await sessionsBySpeakerId
            .Select(selection)
            .LoadRequiredAsync(speaker.Id, cancellationToken);

        return sessions;
    }
}

