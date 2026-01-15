# Step 5: Input Types 📥

Learn about dedicated input types for mutations.

## 🎯 Learning Objective
Understand the difference between Object Types and Input Types, and why we use them.

## 📖 Concept

**Input Types** are special types designed for mutation arguments. They're similar to Object Types but used only for input.

```mermaid
graph TB
    subgraph "GraphQL Type System"
        A["Object Type<br/>(Output)"]
        B["Input Type<br/>(Input)"]
    end
    
    subgraph "Usage"
        C["Query/Mutation<br/>Return Values"]
        D["Mutation<br/>Arguments"]
    end
    
    A --> C
    B --> D
    
    style A fill:#e8f5e9
    style B fill:#e1f5fe
```

### Why Separate Input Types?

| Object Types | Input Types |
|--------------|-------------|
| Can have resolvers (computed fields) | No resolvers |
| Can have circular references | Cannot have circular references |
| Used for output | Used for input |
| Can include interface types | Only scalar and input types |

## 🔧 Implementation

Input types are defined as C# records (or classes):

```csharp
// This becomes: input AddBookInput
public record AddBookInput(
    string Title,
    string? Description,
    decimal Price,
    int AuthorId,
    string Isbn,
    string Genre
);
```

**Generated GraphQL Schema:**
```graphql
input AddBookInput {
  title: String!
  description: String  # Nullable because of string?
  price: Decimal!
  authorId: Int!
  isbn: String!
  genre: String!
}
```

## 🧪 Try These Examples!

### Example 1: Full Input
```graphql
mutation AddBook {
  addBook(input: {
    title: "Code Complete"
    description: "A comprehensive guide to software construction"
    price: 45.00
    authorId: 1
    isbn: "978-0735619678"
    genre: "Software Engineering"
  }) {
    book { id title }
  }
}
```

### Example 2: Minimal Input (Optional fields omitted)
```graphql
mutation AddBook {
  addBook(input: {
    title: "New Book"
    price: 29.99
    authorId: 1
    isbn: "978-0000000000"
    genre: "Programming"
  }) {
    book { id title description }
  }
}
```

The `description` field will be `null` since we didn't provide it.

### Example 3: Update with Partial Data
```graphql
mutation UpdateBook {
  updateBook(input: {
    id: 1
    price: 39.99
    # Only updating price, other fields remain unchanged
  }) {
    book {
      id
      title
      price
    }
  }
}
```

## 📊 Input Type Flow

```mermaid
sequenceDiagram
    participant Client
    participant GraphQL Server
    participant Validator
    participant Mutation
    
    Client->>GraphQL Server: mutation { addBook(input: {...}) }
    GraphQL Server->>Validator: Validate against AddBookInput schema
    
    alt Validation Passed
        Validator->>Mutation: Execute with validated input
        Mutation-->>Client: Success payload
    else Validation Failed
        Validator-->>Client: Validation error
    end
```

## 💡 Best Practices

### 1. Naming Convention
- Suffix with `Input`: `AddBookInput`, `UpdateBookInput`
- Prefix matches the mutation: `addBook` → `AddBookInput`

### 2. Optional vs Required Fields
```csharp
public record AddBookInput(
    string Title,          // Required (non-nullable)
    string? Description,   // Optional (nullable)
    decimal Price,         // Required
    int AuthorId           // Required
);

public record UpdateBookInput(
    int Id,                // Required (must know what to update)
    string? Title,         // Optional (update only if provided)
    decimal? Price,        // Optional
    string? Genre          // Optional
);
```

### 3. Validation
```csharp
public AddBookPayload AddBook(AddBookInput input)
{
    // Validate input
    if (string.IsNullOrWhiteSpace(input.Title))
    {
        return new AddBookPayload(
            new UserError("Title is required", "VALIDATION_ERROR"));
    }
    
    if (input.Price < 0)
    {
        return new AddBookPayload(
            new UserError("Price cannot be negative", "VALIDATION_ERROR"));
    }
    
    // Process valid input...
}
```

## 🔑 Key Takeaways

1. **Input ≠ Output**: Input types are separate from Object types
2. **No resolvers**: Input types can only have simple fields
3. **Naming**: Use `Input` suffix for clarity
4. **Partial updates**: Use nullable fields for optional updates
5. **Validation**: Validate input in the mutation resolver

## 💡 Interview Question

**Q: Can you reuse an Object Type as an Input Type in GraphQL?**

**A:** No! GraphQL strictly separates Object Types (output) from Input Types (input). This is because:
1. Object Types can have resolvers (computed fields) - input types cannot
2. Object Types can reference interfaces - input types cannot
3. Object Types can have circular references - input types cannot

In Hot Chocolate/C#, the same class CAN be used for both if you only use simple properties, but GraphQL will generate two separate types in the schema.

---

**Next Step:** [Step 6: Subscriptions →](./Step06-Subscriptions.md)
