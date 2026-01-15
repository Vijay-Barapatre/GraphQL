using GraphQL.Learning.Api.Data;
using GraphQL.Learning.Api.GraphQL.DataLoaders;
using GraphQL.Learning.Api.GraphQL.Mutations;
using GraphQL.Learning.Api.GraphQL.Queries;
using GraphQL.Learning.Api.GraphQL.Types;

/// <summary>
/// GraphQL Learning API - Program.cs
/// ==================================
/// 
/// LEARNING NOTE - Setting Up Hot Chocolate
/// =========================================
/// This file configures the GraphQL server using Hot Chocolate.
/// 
/// Key Components:
/// 1. AddGraphQLServer() - Registers the GraphQL services
/// 2. AddQueryType<Query>() - Registers the root Query type
/// 3. AddMutationType<Mutation>() - Registers the root Mutation type
/// 4. AddSubscriptionType<Subscription>() - Registers Subscriptions
/// 5. AddType<T>() - Registers object types
/// 6. AddDataLoader<T>() - Registers DataLoaders
/// 7. AddFiltering() / AddSorting() - Enables filtering/sorting
/// 8. AddProjections() - Enables field projections
/// </summary>

var builder = WebApplication.CreateBuilder(args);

// =============================================================================
// STEP 1: Register Services
// =============================================================================

// Register the BookRepository as a singleton (in-memory data store)
// In production, you'd register DbContext with AddDbContext<T>()
builder.Services.AddSingleton<BookRepository>();

// =============================================================================
// STEP 2: Configure Hot Chocolate GraphQL Server
// =============================================================================
builder.Services
    .AddGraphQLServer()
    
    // Register root types (Query, Mutation, Subscription)
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddSubscriptionType<Subscription>()
    
    // Register object types (for custom configuration)
    .AddType<AuthorType>()
    .AddType<BookType>()
    .AddType<ReviewType>()
    
    // Register DataLoaders (for N+1 problem solution)
    .AddDataLoader<AuthorBatchDataLoader>()
    .AddDataLoader<BooksByAuthorDataLoader>()
    
    // Enable filtering and sorting (Step 7)
    // This adds automatic filtering capabilities to marked queries
    .AddFiltering()
    .AddSorting()
    
    // Enable projections (optimizes database queries)
    .AddProjections()
    
    // Enable in-memory pub/sub for subscriptions (Step 6)
    // In production, use Redis or another distributed pub/sub system
    .AddInMemorySubscriptions();

var app = builder.Build();

// =============================================================================
// STEP 3: Configure Middleware Pipeline
// =============================================================================

// Enable WebSocket support for GraphQL Subscriptions
// Subscriptions use WebSocket protocol for real-time communication
app.UseWebSockets();

// Map the GraphQL endpoint
// This enables:
// - POST /graphql - For queries and mutations
// - GET /graphql - For GraphQL IDE (Banana Cake Pop)
// - WebSocket /graphql - For subscriptions
app.MapGraphQL();

// =============================================================================
// ROOT REDIRECT
// =============================================================================
// Redirect root URL to GraphQL Playground for convenience
app.MapGet("/", () => Results.Redirect("/graphql"));

Console.WriteLine();
Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
Console.WriteLine("║       🚀 GraphQL Learning API is running!                    ║");
Console.WriteLine("║                                                              ║");
Console.WriteLine("║  Open your browser and navigate to:                          ║");
Console.WriteLine("║  👉 https://localhost:5001/graphql                           ║");
Console.WriteLine("║                                                              ║");
Console.WriteLine("║  This opens Banana Cake Pop - GraphQL IDE                    ║");
Console.WriteLine("║                                                              ║");
Console.WriteLine("║  Try these queries:                                          ║");
Console.WriteLine("║  • { hello }                      - Step 1: Hello World      ║");
Console.WriteLine("║  • { books { title author { name } } } - Step 2: Objects     ║");
Console.WriteLine("║  • { book(id: 1) { title } }     - Step 3: Arguments         ║");
Console.WriteLine("║                                                              ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
Console.WriteLine();

app.Run();
