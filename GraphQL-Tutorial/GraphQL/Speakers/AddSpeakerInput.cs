namespace GraphQLTutorial.GraphQL.Speakers;

public sealed record AddSpeakerInput(
    string Name,
    string? Bio,
    string? Website);

