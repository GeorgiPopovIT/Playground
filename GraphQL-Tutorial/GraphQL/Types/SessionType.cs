using GraphQLTutorial.GraphQL.Data;

namespace GraphQLTutorial.GraphQL.Types;

[ObjectType<Session>]
public static partial class SessionType
{
    public static TimeSpan Duration([Parent("StartTime EndTime")] Session session)
        => session.Duration;
}
