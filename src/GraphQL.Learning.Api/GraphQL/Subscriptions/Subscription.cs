using GraphQL.Learning.Api.Models;

namespace GraphQL.Learning.Api.GraphQL.Mutations;

/// <summary>
/// STEP 6: Subscriptions - Real-time Updates
/// ==========================================
/// Subscriptions allow clients to receive real-time updates
/// when data changes. They use WebSocket connections.
/// 
/// GraphQL Schema:
/// ```graphql
/// type Subscription {
///   bookAdded: Book!
/// }
/// ```
/// 
/// HOW IT WORKS:
/// 1. Client sends subscription query over WebSocket
/// 2. Server keeps connection open
/// 3. When mutation triggers an event, server pushes data to client
/// 
/// Example Subscription (run in Banana Cake Pop):
/// ```graphql
/// subscription {
///   bookAdded {
///     id
///     title
///     author {
///       name
///     }
///   }
/// }
/// ```
/// 
/// Then in another tab, run the AddBook mutation.
/// You'll see the new book appear in the subscription tab!
/// </summary>
public class Subscription
{
    /// <summary>
    /// Subscribes to new books being added.
    /// 
    /// LEARNING NOTE:
    /// - [Subscribe] makes this a subscription resolver
    /// - [Topic] specifies the event name to listen for
    /// - The parameter receives the event payload
    /// 
    /// The Mutation.AddBook method publishes to this subscription using:
    /// await eventSender.SendAsync(nameof(Subscription.BookAdded), book);
    /// </summary>
    [Subscribe]
    [Topic]
    public Book BookAdded([EventMessage] Book book) => book;
}
