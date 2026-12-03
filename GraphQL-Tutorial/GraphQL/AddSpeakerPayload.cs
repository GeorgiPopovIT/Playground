using GraphQLTutorial.GraphQL.Data;

namespace GraphQLTutorial.GraphQL;

public sealed class AddSpeakerPayload(Speaker speaker)
{
    public Speaker Speaker { get; } = speaker;
}