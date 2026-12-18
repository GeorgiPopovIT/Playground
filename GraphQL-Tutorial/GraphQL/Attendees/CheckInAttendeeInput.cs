using GraphQLTutorial.GraphQL.Data;

namespace GraphQLTutorial.GraphQL.Attendees;

public sealed record CheckInAttendeeInput(
 [property: ID<Session>] int SessionId,
 [property: ID<Attendee>] int AttendeeId);
