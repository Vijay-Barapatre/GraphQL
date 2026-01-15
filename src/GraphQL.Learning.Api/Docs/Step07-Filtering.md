# Step 7: Filtering & Sorting 🔍

Learn how to filter and sort data with Hot Chocolate.

## 🎯 Learning Objective
Understand built-in filtering and sorting capabilities provided by Hot Chocolate.

## 📖 Concept

Hot Chocolate provides **automatic filtering and sorting** that generates GraphQL schema and efficiently queries your data source.

```mermaid
graph LR
    A["Client Query<br/>+ Filters"] --> B[GraphQL Server]
    B --> C["[UseFiltering]<br/>[UseSorting]"]
    C --> D[IQueryable]
    D --> E[Database Query<br/>with WHERE/ORDER BY]
    
    style C fill:#e8f5e9
```

### Two Approaches

| Manual Filtering | Hot Chocolate Filtering |
|------------------|------------------------|
| Define each filter argument | Automatic from model |
| More control | Less boilerplate |
| Custom logic | Standard operators |
| Explicit | Convention-based |

## 🔧 Implementation

### Enable Filtering & Sorting

```csharp
// In Query.cs
[UseFiltering]
[UseSorting]
public IQueryable<Book> GetFilteredBooks([Service] BookRepository repository)
    => repository.GetAllBooks().AsQueryable();

// In Program.cs
builder.Services
    .AddGraphQLServer()
    .AddFiltering()
    .AddSorting();
```

## 🧪 Try These Queries!

### Query 1: Filter by Exact Value
```graphql
query {
  filteredBooks(where: { genre: { eq: "Software Engineering" } }) {
    title
    genre
    price
  }
}
```

### Query 2: Filter by Price Range
```graphql
query {
  filteredBooks(where: { price: { gte: 40, lte: 60 } }) {
    title
    price
  }
}
```

### Query 3: Filter with Contains (Like)
```graphql
query {
  filteredBooks(where: { title: { contains: "Clean" } }) {
    title
  }
}
```

### Query 4: Sort by Price (Ascending)
```graphql
query {
  filteredBooks(order: { price: ASC }) {
    title
    price
  }
}
```

### Query 5: Sort by Price (Descending)
```graphql
query {
  filteredBooks(order: { price: DESC }) {
    title
    price
  }
}
```

### Query 6: Multiple Sort Criteria
```graphql
query {
  filteredBooks(order: [{ genre: ASC }, { price: DESC }]) {
    title
    genre
    price
  }
}
```

### Query 7: Filter AND Sort Combined
```graphql
query {
  filteredBooks(
    where: { price: { gte: 35 } }
    order: { title: ASC }
  ) {
    title
    price
  }
}
```

### Query 8: Complex Filter with AND/OR
```graphql
query {
  filteredBooks(
    where: {
      or: [
        { genre: { eq: "Software Engineering" } }
        { genre: { eq: "Software Architecture" } }
      ]
    }
  ) {
    title
    genre
  }
}
```

### Query 9: Filter with StartsWith
```graphql
query {
  filteredBooks(where: { title: { startsWith: "Clean" } }) {
    title
  }
}
```

### Query 10: Nested Object Filter
```graphql
query {
  filteredBooks(where: { author: { name: { contains: "Martin" } } }) {
    title
    author {
      name
    }
  }
}
```

## 📊 Available Filter Operations

### String Operations
| Operation | Description | Example |
|-----------|-------------|---------|
| `eq` | Equals | `{ title: { eq: "Clean Code" } }` |
| `neq` | Not equals | `{ title: { neq: "Bad Book" } }` |
| `contains` | Contains substring | `{ title: { contains: "Code" } }` |
| `ncontains` | Not contains | `{ title: { ncontains: "Bad" } }` |
| `startsWith` | Starts with | `{ title: { startsWith: "Clean" } }` |
| `nstartsWith` | Not starts with | `{ title: { nstartsWith: "The" } }` |
| `endsWith` | Ends with | `{ title: { endsWith: "Guide" } }` |
| `in` | In list | `{ genre: { in: ["Fiction", "Drama"] } }` |
| `nin` | Not in list | `{ genre: { nin: ["Horror"] } }` |

### Numeric Operations
| Operation | Description | Example |
|-----------|-------------|---------|
| `eq` | Equals | `{ price: { eq: 39.99 } }` |
| `neq` | Not equals | `{ price: { neq: 0 } }` |
| `gt` | Greater than | `{ price: { gt: 50 } }` |
| `gte` | Greater or equal | `{ price: { gte: 50 } }` |
| `lt` | Less than | `{ price: { lt: 30 } }` |
| `lte` | Less or equal | `{ price: { lte: 30 } }` |
| `in` | In list | `{ rating: { in: [4, 5] } }` |

### Logical Operations
| Operation | Description | Example |
|-----------|-------------|---------|
| `and` | All must match | `{ and: [{ price: { gt: 30 } }, { price: { lt: 50 } }] }` |
| `or` | Any must match | `{ or: [{ genre: { eq: "Fiction" } }, { genre: { eq: "Drama" } }] }` |

## 🔑 Key Takeaways

1. **Zero boilerplate**: Just add `[UseFiltering]` and `[UseSorting]`
2. **Automatic schema**: Filter types generated from your model
3. **EF Core friendly**: Works directly with Entity Framework
4. **Composable**: Combine filters and sorting
5. **Type-safe**: Operations match field types

## 💡 Interview Question

**Q: How does Hot Chocolate filtering work with Entity Framework Core?**

**A:** Hot Chocolate filtering translates GraphQL filter arguments into LINQ expressions that are applied to the `IQueryable`. When used with EF Core, these expressions are translated into SQL WHERE clauses by EF Core's query provider. This means:

1. Filtering happens at the **database level**, not in memory
2. Only matching rows are transferred
3. Database indexes can be utilized
4. Performance is optimal

Example:
```graphql
{ filteredBooks(where: { price: { gte: 50 } }) { title } }
```
Becomes:
```sql
SELECT Title FROM Books WHERE Price >= 50
```

---

**Next Step:** [Step 8: Pagination →](./Step08-Pagination.md)
