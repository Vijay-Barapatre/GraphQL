# Step 6: Subscriptions 📡

Learn real-time data with GraphQL subscriptions.

## 🎯 Learning Objective
Understand how to implement real-time updates using GraphQL subscriptions.

## 📖 Concept

**Subscriptions** provide real-time data by maintaining a persistent connection (WebSocket) between client and server.

```mermaid
sequenceDiagram
    participant Client
    participant WebSocket
    participant Server
    participant Mutation
    
    Client->>WebSocket: Subscribe to bookAdded
    Note over WebSocket: Connection stays open
    
    loop Every time a book is added
        Mutation->>Server: AddBook mutation
        Server->>WebSocket: Publish "bookAdded" event
        WebSocket->>Client: Push new book data
    end
    
    Client->>WebSocket: Unsubscribe
    Note over WebSocket: Connection closed
```

### Query vs Mutation vs Subscription

| Type | Transport | Duration | Use Case |
|------|-----------|----------|----------|
| Query | HTTP POST | Single request | Read data |
| Mutation | HTTP POST | Single request | Modify data |
| Subscription | WebSocket | Persistent | Real-time updates |

## 🔧 Implementation

### 1. Define the Subscription

```csharp
public class Subscription
{
    [Subscribe]
    [Topic]
    public Book BookAdded([EventMessage] Book book) => book;
}
```

### 2. Publish from Mutation

```csharp
public async Task<AddBookPayload> AddBook(
    AddBookInput input,
    [Service] ITopicEventSender eventSender)
{
    var book = // ... create book
    
    // Publish to subscription
    await eventSender.SendAsync(nameof(Subscription.BookAdded), book);
    
    return new AddBookPayload(book);
}
```

### 3. Configure in Program.cs

```csharp
builder.Services
    .AddGraphQLServer()
    .AddSubscriptionType<Subscription>()
    .AddInMemorySubscriptions(); // In-memory pub/sub

app.UseWebSockets(); // Enable WebSocket support
```

## 🧪 Try It!

### Step 1: Open Two Tabs in Banana Cake Pop

**Tab 1 - Start the Subscription:**
```graphql
subscription OnBookAdded {
  bookAdded {
    id
    title
    author {
      name
    }
    price
  }
}
```

Click "Execute" - the query will show "Listening..." status.

### Step 2: Add a Book in Tab 2

**Tab 2 - Execute this Mutation:**
```graphql
mutation AddNewBook {
  addBook(input: {
    title: "Real-Time GraphQL"
    description: "Subscriptions in action"
    price: 35.99
    authorId: 1
    isbn: "978-1111111111"
    genre: "Programming"
  }) {
    book {
      id
      title
    }
  }
}
```

### Step 3: Watch Tab 1

The subscription in Tab 1 will automatically receive:
```json
{
  "data": {
    "bookAdded": {
      "id": 5,
      "title": "Real-Time GraphQL",
      "author": {
        "name": "Robert C. Martin"
      },
      "price": 35.99
    }
  }
}
```

## 📊 How It Works

```mermaid
graph TB
    subgraph "Pub/Sub System"
        A[Topic: bookAdded]
    end
    
    subgraph "Mutation"
        B[AddBook Mutation]
        C[eventSender.SendAsync]
    end
    
    subgraph "Subscription"
        D[Client 1: Subscribed]
        E[Client 2: Subscribed]
        F[Client 3: Not Subscribed]
    end
    
    B --> C
    C --> A
    A --> D
    A --> E
    A -.->|"Not delivered"| F
    
    style A fill:#fff3e0
    style D fill:#e8f5e9
    style E fill:#e8f5e9
    style F fill:#ffebee
```

## 💡 Production Considerations

### In-Memory (Development)
```csharp
.AddInMemorySubscriptions()
```
- Simple setup
- Works on single server only
- Data lost on restart

### Redis (Production)
```csharp
.AddRedisSubscriptions((sp) => ConnectionMultiplexer.Connect("localhost"));
```
- Distributed pub/sub
- Works across multiple servers
- Persistent if Redis is configured

## 🔑 Key Takeaways

1. **WebSocket-based**: Subscriptions use persistent WebSocket connections
2. **Pub/Sub pattern**: Server publishes events, subscribed clients receive them
3. **Real-time**: Updates are pushed immediately when events occur
4. **Selective**: Only subscribed clients receive updates
5. **Production**: Use Redis or similar for multi-server deployments

## 💡 Interview Question

**Q: What are the key differences between polling and GraphQL subscriptions?**

**A:**

| Polling | Subscriptions |
|---------|---------------|
| Client repeatedly queries server | Server pushes to client |
| Fixed interval (e.g., every 5s) | Instant when event occurs |
| Uses HTTP requests | Uses WebSocket connection |
| Wastes bandwidth on no-change | Only sends when there's data |
| Easy to implement | More complex infrastructure |
| Works everywhere | Requires WebSocket support |

**Use subscriptions when:**
- Real-time is critical (chat, live updates)
- Data changes frequently
- Immediate notification needed

**Use polling when:**
- WebSocket not available
- Data changes infrequently
- Simplicity preferred

---

**Next Step:** [Step 7: Filtering & Sorting →](./Step07-Filtering.md)
