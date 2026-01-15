# Step 9: DataLoader 🔄

Learn how to solve the N+1 problem with DataLoader.

## 🎯 Learning Objective
Understand the N+1 problem and how DataLoader solves it through batching.

## 📖 The N+1 Problem

When fetching related data, naive implementations cause excessive database queries.

```mermaid
graph TB
    subgraph "Without DataLoader (N+1 Problem)"
        A["Query: Get 3 Books"]
        B["Query 1: Get Book 1"]
        C["Query 2: Get Book 2"]
        D["Query 3: Get Book 3"]
        E["Query 4: Get Author for Book 1"]
        F["Query 5: Get Author for Book 2"]
        G["Query 6: Get Author for Book 3"]
    end
    
    A --> B
    A --> C
    A --> D
    B --> E
    C --> F
    D --> G
    
    style A fill:#ffebee
    style E fill:#ffcdd2
    style F fill:#ffcdd2
    style G fill:#ffcdd2
```

**4 queries** for just 3 books! With 100 books, that's 101 queries!

```mermaid
graph TB
    subgraph "With DataLoader (Batched)"
        H["Query: Get 3 Books"]
        I["Query 1: Get Books 1, 2, 3"]
        J["Query 2: Get Authors 1, 2 (batched)"]
    end
    
    H --> I
    I --> J
    
    style H fill:#e8f5e9
    style J fill:#c8e6c9
```

**Only 2 queries** regardless of how many books!

## 🔧 How DataLoader Works

```mermaid
sequenceDiagram
    participant Resolver
    participant DataLoader
    participant BatchScheduler
    participant Repository
    
    Note over Resolver: Book 1 needs Author 1
    Resolver->>DataLoader: LoadAsync(authorId: 1)
    DataLoader-->>Resolver: Promise (pending)
    
    Note over Resolver: Book 2 needs Author 1
    Resolver->>DataLoader: LoadAsync(authorId: 1)
    DataLoader-->>Resolver: Promise (cached!)
    
    Note over Resolver: Book 3 needs Author 2
    Resolver->>DataLoader: LoadAsync(authorId: 2)
    DataLoader-->>Resolver: Promise (pending)
    
    Note over BatchScheduler: End of resolver phase
    BatchScheduler->>DataLoader: Execute batch
    DataLoader->>Repository: GetAuthorsByIds([1, 2])
    Repository-->>DataLoader: [Author1, Author2]
    DataLoader-->>Resolver: Resolve all promises
```

## 🔧 Implementation

### 1. Create the DataLoader

```csharp
public class AuthorBatchDataLoader : BatchDataLoader<int, Author>
{
    private readonly BookRepository _repository;

    public AuthorBatchDataLoader(
        BookRepository repository,
        IBatchScheduler batchScheduler,
        DataLoaderOptions? options = null)
        : base(batchScheduler, options)
    {
        _repository = repository;
    }

    protected override async Task<IReadOnlyDictionary<int, Author>> LoadBatchAsync(
        IReadOnlyList<int> keys,  // All requested author IDs
        CancellationToken cancellationToken)
    {
        // Single query for ALL authors
        var authors = _repository.GetAuthorsByIds(keys);
        return authors.ToDictionary(a => a.Id);
    }
}
```

### 2. Use in Type Resolver

```csharp
public class BookType : ObjectType<Book>
{
    protected override void Configure(IObjectTypeDescriptor<Book> descriptor)
    {
        descriptor
            .Field(b => b.Author)
            .ResolveWith<BookResolvers>(r => r.GetAuthor(default!, default!));
    }

    private class BookResolvers
    {
        public async Task<Author> GetAuthor(
            [Parent] Book book,
            AuthorBatchDataLoader dataLoader)
        {
            // This batches automatically!
            return await dataLoader.LoadAsync(book.AuthorId);
        }
    }
}
```

### 3. Register DataLoader

```csharp
builder.Services
    .AddGraphQLServer()
    .AddDataLoader<AuthorBatchDataLoader>();
```

## 🧪 Try This Query!

```graphql
query {
  books {
    id
    title
    author {
      id
      name
    }
  }
}
```

**Behind the scenes:**
1. `GetBooks()` returns 4 books
2. For each book, `GetAuthor(authorId)` is called
3. DataLoader collects: `[1, 1, 2, 3]`
4. Deduplicates to: `[1, 2, 3]`
5. Single call: `GetAuthorsByIds([1, 2, 3])`
6. Returns dictionary: `{1: Author1, 2: Author2, 3: Author3}`
7. Each book gets its author from the dictionary

## 📊 DataLoader Types

### BatchDataLoader (One-to-One)
```csharp
// Key → Single Value
public class AuthorBatchDataLoader : BatchDataLoader<int, Author>
```

Use for: Book → Author, Order → Customer

### GroupedDataLoader (One-to-Many)
```csharp
// Key → Multiple Values
public class BooksByAuthorDataLoader : GroupedDataLoader<int, Book>
```

Use for: Author → Books, Customer → Orders

## 💡 DataLoader Features

### Automatic Caching
```csharp
// These return the SAME cached promise!
await dataLoader.LoadAsync(1);  // First call - makes request
await dataLoader.LoadAsync(1);  // Cached - no request
```

### Automatic Deduplication
```csharp
// Even with duplicates, only unique IDs are fetched
await dataLoader.LoadAsync(1);
await dataLoader.LoadAsync(1);
await dataLoader.LoadAsync(2);
// Batch receives: [1, 2] (not [1, 1, 2])
```

### Request-scoped
DataLoader cache is cleared after each request, preventing stale data.

## 🔑 Key Takeaways

1. **N+1 Problem**: Common performance issue with related data
2. **Batching**: Collect all IDs, fetch in single query
3. **Caching**: Same IDs return cached results
4. **Deduplication**: Only unique IDs are fetched
5. **Request-scoped**: Cache cleared per request

## 💡 Interview Question

**Q: Explain the N+1 problem and how DataLoader solves it.**

**A:** The N+1 problem occurs when fetching related data:

1. **1 query** to fetch N parent items
2. **N queries** to fetch related data for each parent

With 100 items, that's 101 database queries!

**DataLoader solves this through:**

1. **Batching**: Instead of fetching one at a time, DataLoader collects all requested IDs and fetches them in a single query.

2. **Caching**: If the same ID is requested multiple times in a single request, it returns the cached result.

3. **Deduplication**: Duplicate IDs are removed before the batch query.

**Result**: Regardless of N, we make just **2 queries**:
1. Fetch all parent items
2. Fetch all related items (batched)

---

**Next Step:** [Step 10: Error Handling →](./Step10-ErrorHandling.md)
