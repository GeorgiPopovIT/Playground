using GraphQLTutorial.GraphQL.Data;

namespace GraphQLTutorial.GraphQL.Sessions;

public sealed record AddSessionInput(
    string Title,
    string? Abstract,
    [property: ID<Speaker>] IReadOnlyList<int> SpeakerIds);
