# Step 10: Error Handling ⚠️

Learn GraphQL error handling patterns and best practices.

## 🎯 Learning Objective
Understand different error types in GraphQL and how to handle them effectively.

## 📖 Types of Errors

```mermaid
graph TB
    A[GraphQL Errors]
    
    B["Syntax Errors"]
    C["Validation Errors"]
    D["Execution Errors"]
    E["Business Errors"]
    
    A --> B
    A --> C
    A --> D
    A --> E
    
    B --> F["Invalid query syntax"]
    C --> G["Field doesn't exist"]
    D --> H["Runtime exceptions"]
    E --> I["Domain logic failures"]
    
    style B fill:#ffebee
    style C fill:#fff3e0
    style D fill:#ffecb3
    style E fill:#e8f5e9
```

### Error Categories

| Type | Cause | Solution |
|------|-------|----------|
| Syntax | Invalid GraphQL | Fix query syntax |
| Validation | Schema mismatch | Check field names/types |
| Execution | Runtime errors | Handle exceptions |
| Business | Domain rules | Return in payload |

## 🧪 Error Examples

### 1. Syntax Error
```graphql
query {
  books { title  # Missing closing brace
```

**Response:**
```json
{
  "errors": [
    {
      "message": "Expected a '}' but found end of file.",
      "locations": [{ "line": 2, "column": 17 }]
    }
  ]
}
```

### 2. Validation Error (Unknown Field)
```graphql
query {
  books {
    unknownField
  }
}
```

**Response:**
```json
{
  "errors": [
    {
      "message": "The field `unknownField` does not exist on the type `Book`.",
      "locations": [{ "line": 3, "column": 5 }],
      "extensions": {
        "code": "HC0015"
      }
    }
  ]
}
```

### 3. Business Error (In Payload)
```graphql
mutation {
  addBook(input: {
    title: "Test"
    price: -10.00  # Invalid!
    authorId: 999   # Doesn't exist!
    isbn: "123"
    genre: "Test"
  }) {
    book { id }
    error {
      message
      code
    }
  }
}
```

**Response:**
```json
{
  "data": {
    "addBook": {
      "book": null,
      "error": {
        "message": "Author with ID 999 not found",
        "code": "INVALID_INPUT"
      }
    }
  }
}
```

## 🔧 Error Handling Patterns

### Pattern 1: Payload Pattern (Recommended)

```csharp
public class AddBookPayload
{
    public Book? Book { get; }      // Success data
    public UserError? Error { get; } // Business error
    
    public AddBookPayload(Book book) => Book = book;
    public AddBookPayload(UserError error) => Error = error;
}

public record UserError(string Message, string Code);
```

**Usage:**
```csharp
public AddBookPayload AddBook(AddBookInput input)
{
    if (authorNotFound)
        return new AddBookPayload(new UserError("Author not found", "NOT_FOUND"));
    
    return new AddBookPayload(createdBook);
}
```

### Pattern 2: Exception-based

```csharp
public Book AddBook(AddBookInput input)
{
    if (authorNotFound)
        throw new GraphQLException("Author not found");
    
    return createdBook;
}
```

**Response:**
```json
{
  "errors": [
    {
      "message": "Author not found",
      "path": ["addBook"],
      "extensions": { }
    }
  ],
  "data": {
    "addBook": null
  }
}
```

### Pattern 3: Error Interface (Advanced)

```csharp
// Define error interface
[InterfaceType("Error")]
public interface IError
{
    string Message { get; }
}

// Specific error types
public class ValidationError : IError
{
    public string Message { get; }
    public string Field { get; }
}

public class NotFoundError : IError
{
    public string Message { get; }
    public string ResourceType { get; }
    public string ResourceId { get; }
}

// Payload with multiple error types
public class AddBookPayload
{
    public Book? Book { get; }
    public IReadOnlyList<IError>? Errors { get; }
}
```

## 📊 When to Use Each Pattern

```mermaid
flowchart TD
    A{What kind of error?}
    
    A -->|"Validation/Business<br/>Logic Error"| B["Payload Pattern<br/>(Return in data)"]
    A -->|"Unexpected Error<br/>Server Bug"| C["Exception<br/>(Return in errors[])"]
    A -->|"Authorization<br/>Error"| D["Exception with<br/>specific extension"]
    
    style B fill:#e8f5e9
    style C fill:#ffebee
    style D fill:#fff3e0
```

| Scenario | Pattern | Why |
|----------|---------|-----|
| Validation failed | Payload | Expected, client can fix |
| Resource not found | Payload | Expected, client can handle |
| Server error | Exception | Unexpected, needs logging |
| Not authorized | Exception | Security concern |

## 🔧 Custom Error Formatting

```csharp
// In Program.cs
builder.Services
    .AddGraphQLServer()
    .AddErrorFilter<CustomErrorFilter>();

public class CustomErrorFilter : IErrorFilter
{
    public IError OnError(IError error)
    {
        // Log the error
        Console.WriteLine($"GraphQL Error: {error.Message}");
        
        // Add custom extension
        return error.WithExtensions(new Dictionary<string, object?>
        {
            { "timestamp", DateTime.UtcNow },
            { "traceId", Activity.Current?.TraceId.ToString() }
        });
    }
}
```

## 🧪 Try These Error Scenarios!

### Test Validation Error
```graphql
mutation {
  addReview(input: {
    bookId: 999
    reviewerName: "Test"
    comment: "Test"
    rating: 10  # Invalid! Must be 1-5
  }) {
    review { id }
    error { message code }
  }
}
```

### Test Not Found Error
```graphql
mutation {
  updateBook(input: {
    id: 999
    title: "New Title"
  }) {
    book { id }
    error { message code }
  }
}
```

### Test Delete Non-existent
```graphql
mutation {
  deleteBook(id: 999) {
    success
    message
  }
}
```

## 🔑 Key Takeaways

1. **Payload pattern**: Return errors in the data response for expected errors
2. **Exceptions**: Use for unexpected/system errors
3. **Error types**: Syntax, Validation, Execution, Business
4. **Logging**: Always log server-side errors
5. **Client-friendly**: Include error codes for programmatic handling

## 💡 Interview Question

**Q: Should GraphQL errors be returned in the `errors` array or in the response payload?**

**A:** It depends on the error type:

**Use `errors` array for:**
- Syntax errors (client bug)
- Validation errors (schema mismatch)
- Server errors (unexpected exceptions)
- Authorization failures (security)

**Use payload for:**
- Business/domain errors (expected scenarios)
- Validation of business rules
- Resource not found (404 equivalent)

**Why?**
The `errors` array is for "exceptional" cases the client didn't expect. Business errors are "expected" cases the client should handle gracefully.

With the payload pattern:
- Client always gets structured response
- Multiple errors can be returned
- Partial success is possible
- Type-safe error handling

---

## 🎉 Congratulations!

You've completed all 10 steps of the GraphQL Learning Path!

**What you learned:**
1. ✅ Hello World Query
2. ✅ Object Types
3. ✅ Arguments & Variables
4. ✅ Mutations
5. ✅ Input Types
6. ✅ Subscriptions
7. ✅ Filtering & Sorting
8. ✅ Pagination
9. ✅ DataLoader
10. ✅ Error Handling

**Next steps:**
- Integrate with Entity Framework Core
- Add authentication/authorization
- Deploy to Azure App Service
- Explore schema stitching and federation
