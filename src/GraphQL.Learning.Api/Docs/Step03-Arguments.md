# Step 3: Arguments & Variables 🎯

Learn how to pass parameters to GraphQL queries.

## 🎯 Learning Objective
Understand query arguments, variables, and how method parameters map to GraphQL.

## 📖 Concept

**Arguments** allow you to filter or specify which data to retrieve. **Variables** make your queries reusable and type-safe.

```mermaid
sequenceDiagram
    participant Client
    participant GraphQL Server
    participant Resolver
    
    Client->>GraphQL Server: query { book(id: 1) { title } }
    GraphQL Server->>Resolver: GetBook(id: 1)
    Resolver->>GraphQL Server: Book object
    GraphQL Server->>Client: { "data": { "book": { "title": "..." } } }
```

## 🔧 How Arguments Work

In C#, method parameters become GraphQL arguments:

```csharp
// C# Method
public Book? GetBook(int id, [Service] BookRepository repository)
    => repository.GetBookById(id);

// Becomes GraphQL field:
// book(id: Int!): Book
```

The `[Service]` attribute tells Hot Chocolate to inject the dependency - it's NOT exposed as an argument.

## 🧪 Try These Queries!

### Query 1: Inline Argument
```graphql
query {
  book(id: 1) {
    id
    title
    price
    author {
      name
    }
  }
}
```

### Query 2: Using Variables (Recommended!)
```graphql
query GetBook($bookId: Int!) {
  book(id: $bookId) {
    id
    title
    price
    author {
      name
    }
  }
}
```

**Variables panel:**
```json
{
  "bookId": 1
}
```

### Query 3: Multiple Arguments (Search)
```graphql
query SearchBooks($genre: String, $minPrice: Decimal) {
  searchBooks(genre: $genre, minPrice: $minPrice) {
    title
    genre
    price
  }
}
```

**Variables:**
```json
{
  "genre": "Software Engineering",
  "minPrice": 35
}
```

### Query 4: Optional Arguments
```graphql
query {
  searchBooks(title: "Clean") {
    title
    price
  }
}
```

### Query 5: Get Non-existent Book (Returns null)
```graphql
query {
  book(id: 999) {
    title
  }
}
```

**Response:**
```json
{
  "data": {
    "book": null
  }
}
```

## 💡 Why Use Variables?

| Inline Arguments | Variables |
|------------------|-----------|
| `query { book(id: 1) { ... } }` | `query GetBook($id: Int!) { book(id: $id) { ... } }` |
| Hardcoded values | Dynamic values |
| Can't reuse query | Reusable query |
| String concatenation risks | Type-safe |

## 🔧 Null Handling

```mermaid
graph TD
    A["Return Type: Book?"]
    B{"Book exists?"}
    C["Return Book object"]
    D["Return null"]
    
    A --> B
    B -->|Yes| C
    B -->|No| D
    
    E["Return Type: Book"]
    F{"Book exists?"}
    G["Return Book object"]
    H["Throw Error!"]
    
    E --> F
    F -->|Yes| G
    F -->|No| H
    
    style A fill:#e8f5e9
    style E fill:#ffebee
```

- **Nullable return** (`Book?` / `Book`): Returns `null` if not found
- **Non-nullable return** (`Book` / `Book!`): Must throw error if not found

## 🔑 Key Takeaways

1. **Method parameters → Arguments**: C# parameters become GraphQL arguments
2. **`[Service]` injection**: Dependencies are not exposed as arguments
3. **Variables**: Make queries reusable and prevent injection attacks
4. **Null handling**: Nullable types return null; non-nullable must throw

## 💡 Interview Question

**Q: Why should you use GraphQL variables instead of string concatenation?**

**A:** 
1. **Security**: Prevents GraphQL injection attacks
2. **Caching**: The query string stays constant, enabling better caching
3. **Type safety**: Variables are validated against the schema
4. **Reusability**: The same query can be used with different values

---

**Next Step:** [Step 4: Mutations →](./Step04-Mutations.md)
