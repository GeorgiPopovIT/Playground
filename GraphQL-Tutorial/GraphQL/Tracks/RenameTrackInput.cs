using GraphQLTutorial.GraphQL.Data;

namespace GraphQLTutorial.GraphQL.Tracks;

public sealed record RenameTrackInput([property: ID<Track>] int Id, string Name);
