# Step 4: Mutations ✏️

Learn how to modify data with GraphQL mutations.

## 🎯 Learning Objective
Understand mutations for Create, Update, and Delete operations.

## 📖 Concept

**Mutations** are GraphQL's way of modifying data. They're analogous to POST, PUT, PATCH, DELETE in REST.

```mermaid
graph LR
    subgraph "Data Operations"
        A[Query] -->|"Read"| B["GET data"]
        C[Mutation] -->|"Write"| D["POST/PUT/DELETE data"]
    end
    
    style A fill:#e8f5e9
    style C fill:#fff3e0
```

### Key Differences from Queries

| Queries | Mutations |
|---------|-----------|
| Read operations | Write operations |
| Executed in parallel | Executed sequentially |
| No side effects | Has side effects |

## 🔧 Implementation

Mutations are defined in `GraphQL/Mutations/Mutation.cs`:

```csharp
public class Mutation
{
    public AddBookPayload AddBook(AddBookInput input, [Service] BookRepository repository)
    {
        var book = repository.AddBook(input.Title, input.Price, ...);
        return new AddBookPayload(book);
    }
}
```

## 🧪 Try These Mutations!

### Mutation 1: Add a New Book
```graphql
mutation AddBook {
  addBook(input: {
    title: "The Pragmatic Programmer"
    description: "Your Journey to Mastery"
    price: 49.99
    authorId: 1
    isbn: "978-0135957059"
    genre: "Software Engineering"
  }) {
    book {
      id
      title
      price
      author {
        name
      }
    }
    error {
      message
      code
    }
  }
}
```

### Mutation 2: Update a Book
```graphql
mutation UpdateBook {
  updateBook(input: {
    id: 1
    price: 44.99
    title: "Clean Code: A Handbook of Agile Software Craftsmanship"
  }) {
    book {
      id
      title
      price
    }
    error {
      message
    }
  }
}
```

### Mutation 3: Delete a Book
```graphql
mutation DeleteBook {
  deleteBook(id: 5) {
    success
    message
  }
}
```

### Mutation 4: Add a Review
```graphql
mutation AddReview {
  addReview(input: {
    bookId: 1
    reviewerName: "John Developer"
    comment: "Best programming book ever written!"
    rating: 5
  }) {
    review {
      id
      rating
      comment
      createdAt
    }
    error {
      message
    }
  }
}
```

### Mutation 5: Using Variables
```graphql
mutation AddBook($input: AddBookInput!) {
  addBook(input: $input) {
    book {
      id
      title
    }
  }
}
```

**Variables:**
```json
{
  "input": {
    "title": "Design Patterns",
    "description": "Elements of Reusable Object-Oriented Software",
    "price": 54.99,
    "authorId": 2,
    "isbn": "978-0201633610",
    "genre": "Software Architecture"
  }
}
```

## 📊 Mutation Flow

```mermaid
sequenceDiagram
    participant Client
    participant GraphQL Server
    participant Mutation Resolver
    participant Repository
    participant Database
    
    Client->>GraphQL Server: mutation AddBook(input: {...})
    GraphQL Server->>Mutation Resolver: Execute AddBook
    Mutation Resolver->>Repository: AddBook(...)
    Repository->>Database: INSERT INTO Books...
    Database-->>Repository: New Book ID
    Repository-->>Mutation Resolver: Book object
    Mutation Resolver-->>GraphQL Server: AddBookPayload
    GraphQL Server-->>Client: { "data": { "addBook": { "book": {...} } } }
```

## 💡 The Payload Pattern

Notice how we return `AddBookPayload` instead of just `Book`:

```csharp
public class AddBookPayload
{
    public Book? Book { get; }      // Success case
    public UserError? Error { get; } // Error case
}
```

This pattern allows returning either success data OR error information in a structured way.

```mermaid
graph TD
    A[Mutation Result] --> B{Success?}
    B -->|Yes| C["Book: { id, title, ... }"]
    B -->|No| D["Error: { message, code }"]
    
    C --> E["{ book: {...}, error: null }"]
    D --> F["{ book: null, error: {...} }"]
```

## 🔑 Key Takeaways

1. **Mutations modify data**: Use them for create, update, delete
2. **Sequential execution**: Mutations run one after another
3. **Input types**: Use dedicated input objects for complex data
4. **Payload pattern**: Return success data AND possible errors
5. **Return updated data**: Mutations should return the affected entity

## 💡 Interview Question

**Q: Why do GraphQL mutations execute sequentially while queries execute in parallel?**

**A:** Mutations have side effects (they modify data). If executed in parallel, the order of operations would be unpredictable, potentially causing race conditions. For example:
- Mutation 1: Create user
- Mutation 2: Add profile to user

If run in parallel, Mutation 2 might execute before Mutation 1 completes, causing an error. Sequential execution ensures data consistency.

---

**Next Step:** [Step 5: Input Types →](./Step05-InputTypes.md)
