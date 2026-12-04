using GraphQLTutorial.GraphQL.Data;

namespace GraphQLTutorial.GraphQL.Sessions;

public sealed record ScheduleSessionInput(
    [property: ID<Session>] int SessionId,
    [property: ID<Track>] int TrackId,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime);