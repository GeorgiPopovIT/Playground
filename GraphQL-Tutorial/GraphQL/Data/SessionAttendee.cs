using static System.Collections.Specialized.BitVector32;

namespace GraphQLTutorial.GraphQL.Data;

public sealed class SessionAttendee
{
    public int SessionId { get; init; }

    public Session Session { get; init; } = null!;

    public int AttendeeId { get; init; }

    public Attendee Attendee { get; init; } = null!;
}