using GraphQLTutorial.GraphQL.Data;
using GraphQLTutorial.GraphQL.Sessions;

namespace GraphQLTutorial.GraphQL;

[SubscriptionType]
public static partial class SessionSubscriptions
{
    [Subscribe]
    [Topic]
    public static async Task<Session> OnSessionScheduledAsync(
        [EventMessage] int sessionId,
        ISessionByIdDataLoader sessionById,
        CancellationToken cancellationToken)
    {
        return await sessionById.LoadRequiredAsync(sessionId, cancellationToken);
    }
}
