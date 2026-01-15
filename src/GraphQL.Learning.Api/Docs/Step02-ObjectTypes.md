# Step 2: Object Types 📦

Learn how to define and return complex objects in GraphQL.

## 🎯 Learning Objective
Understand how C# classes map to GraphQL Object Types and how to query nested data.

## 📖 Concept

**Object Types** are the foundation of your GraphQL schema. They represent entities with fields that can be queried.

```mermaid
graph TB
    subgraph "GraphQL Schema"
        A[type Book]
        B[id: Int!]
        C[title: String!]
        D[author: Author!]
        E[reviews: Review!!]
    end
    
    subgraph "C# Model"
        F[class Book]
        G["public int Id"]
        H["public string Title"]
        I["public Author Author"]
        J["public List<Review> Reviews"]
    end
    
    F -.->|"maps to"| A
    G -.-> B
    H -.-> C
    I -.-> D
    J -.-> E
    
    style A fill:#e8f5e9
    style F fill:#e1f5fe
```

## 🔧 Type Mapping

| C# Type | GraphQL Type | Notes |
|---------|--------------|-------|
| `int` | `Int!` | Non-nullable |
| `int?` | `Int` | Nullable |
| `string` | `String!` | Non-nullable |
| `string?` | `String` | Nullable |
| `List<T>` | `[T!]!` | Non-nullable list of non-nullable items |
| `DateTime` | `DateTime!` | Scalar type |
| `decimal` | `Decimal!` | Scalar type |

## 🧪 Try These Queries!

### Query 1: Get All Books
```graphql
query GetAllBooks {
  books {
    id
    title
    price
    genre
  }
}
```

### Query 2: Get Books with Authors (Nested Objects)
```graphql
query GetBooksWithAuthors {
  books {
    title
    price
    author {
      name
      biography
    }
  }
}
```

### Query 3: Get Authors with Their Books
```graphql
query GetAuthorsWithBooks {
  authors {
    name
    birthDate
    books {
      title
      price
    }
  }
}
```

### Query 4: Deep Nesting (Books → Author → All Author's Books)
```graphql
query DeepQuery {
  books {
    title
    author {
      name
      books {
        title
        reviews {
          rating
          comment
        }
      }
    }
  }
}
```

## 💡 The Power of GraphQL

Notice how in Query 2, we only requested `title`, `price`, and nested `author` data. The server returns **exactly** what we asked for - no more, no less!

In REST, you'd typically get:
```json
{
  "id": 1,
  "title": "Clean Code",
  "description": "...",
  "price": 39.99,
  "authorId": 1,
  "author": { ... },
  "isbn": "...",
  "genre": "...",
  "publishedDate": "...",
  "reviews": [...]
}
```

With GraphQL, you get exactly:
```json
{
  "title": "Clean Code",
  "price": 39.99,
  "author": {
    "name": "Robert C. Martin",
    "biography": "..."
  }
}
```

## 🔑 Key Takeaways

1. **Auto-mapping**: Hot Chocolate automatically maps C# classes to GraphQL types
2. **Field selection**: Clients request only the fields they need
3. **Nested queries**: Related objects can be requested in a single query
4. **No over-fetching**: Unlike REST, GraphQL never returns unwanted data

## 💡 Interview Question

**Q: What is over-fetching and under-fetching in REST, and how does GraphQL solve it?**

**A:** 
- **Over-fetching**: REST returns all fields of an entity, even if the client only needs a few
- **Under-fetching**: REST may require multiple API calls to get related data
- **GraphQL solution**: Clients specify exactly what fields they need, and can request nested related data in a single query

---

**Next Step:** [Step 3: Arguments & Variables →](./Step03-Arguments.md)
