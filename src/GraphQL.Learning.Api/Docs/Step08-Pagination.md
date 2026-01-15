# Step 8: Pagination 📄

Learn cursor-based pagination with Hot Chocolate.

## 🎯 Learning Objective
Understand cursor-based pagination and the Connection pattern.

## 📖 Concept

GraphQL uses **cursor-based pagination** (Relay-style) instead of offset-based pagination. This provides stable pagination even when data changes.

```mermaid
graph LR
    subgraph "Offset Pagination (REST)"
        A["Page 1: items 0-9"]
        B["Page 2: items 10-19"]
        C["Page 3: items 20-29"]
    end
    
    subgraph "Cursor Pagination (GraphQL)"
        D["First 10 after cursor: null"]
        E["First 10 after cursor: xyz"]
        F["First 10 after cursor: abc"]
    end
    
    style A fill:#ffebee
    style D fill:#e8f5e9
```

### Offset vs Cursor Pagination

| Offset Pagination | Cursor Pagination |
|-------------------|-------------------|
| `?page=2&limit=10` | `first: 10, after: "cursor"` |
| Breaks if data changes | Stable references |
| Can skip to any page | Must traverse sequentially |
| O(n) database skip | O(1) with indexed cursor |

## 🔧 Implementation

```csharp
[UsePaging(IncludeTotalCount = true)]
public IQueryable<Book> GetPaginatedBooks([Service] BookRepository repository)
    => repository.GetAllBooks().AsQueryable();
```

## 🧪 Try These Queries!

### Query 1: First Page (First 2 Books)
```graphql
query {
  paginatedBooks(first: 2) {
    edges {
      cursor
      node {
        id
        title
      }
    }
    pageInfo {
      hasNextPage
      hasPreviousPage
      startCursor
      endCursor
    }
    totalCount
  }
}
```

**Response:**
```json
{
  "data": {
    "paginatedBooks": {
      "edges": [
        { "cursor": "MA==", "node": { "id": 1, "title": "Clean Code" } },
        { "cursor": "MQ==", "node": { "id": 2, "title": "Clean Architecture" } }
      ],
      "pageInfo": {
        "hasNextPage": true,
        "hasPreviousPage": false,
        "startCursor": "MA==",
        "endCursor": "MQ=="
      },
      "totalCount": 4
    }
  }
}
```

### Query 2: Next Page (After cursor)
```graphql
query {
  paginatedBooks(first: 2, after: "MQ==") {
    edges {
      cursor
      node {
        id
        title
      }
    }
    pageInfo {
      hasNextPage
      hasPreviousPage
      endCursor
    }
  }
}
```

### Query 3: With Full Book Data
```graphql
query {
  paginatedBooks(first: 2) {
    edges {
      node {
        id
        title
        price
        author {
          name
        }
      }
    }
    pageInfo {
      hasNextPage
      endCursor
    }
    totalCount
  }
}
```

### Query 4: Last Items (Reverse Pagination)
```graphql
query {
  paginatedBooks(last: 2) {
    edges {
      node {
        id
        title
      }
    }
    pageInfo {
      hasPreviousPage
      startCursor
    }
  }
}
```

### Query 5: Before a Cursor
```graphql
query {
  paginatedBooks(last: 2, before: "Mw==") {
    edges {
      node {
        id
        title
      }
    }
  }
}
```

## 📊 Connection Pattern Structure

```mermaid
graph TB
    A["Connection<br/>(paginatedBooks)"]
    
    B["edges<br/>[Edge!]!"]
    C["pageInfo<br/>PageInfo!"]
    D["totalCount<br/>Int"]
    
    E["cursor<br/>String!"]
    F["node<br/>Book"]
    
    G["hasNextPage<br/>Boolean!"]
    H["hasPreviousPage<br/>Boolean!"]
    I["startCursor<br/>String"]
    J["endCursor<br/>String"]
    
    A --> B
    A --> C
    A --> D
    
    B --> E
    B --> F
    
    C --> G
    C --> H
    C --> I
    C --> J
    
    style A fill:#e8f5e9
    style B fill:#e1f5fe
    style C fill:#fff3e0
```

## 🔧 Pagination Arguments

| Argument | Type | Description |
|----------|------|-------------|
| `first` | Int | Return first N items |
| `after` | String | Return items after this cursor |
| `last` | Int | Return last N items |
| `before` | String | Return items before this cursor |

### Valid Combinations
- `first` + `after` → Forward pagination
- `last` + `before` → Backward pagination
- `first` alone → First page
- `last` alone → Last page

## 💡 Understanding Cursors

Cursors are **opaque strings** that encode a position in the result set:

```
"MA==" → base64("0") → Position 0 (first item)
"MQ==" → base64("1") → Position 1 (second item)
"Mg==" → base64("2") → Position 2 (third item)
```

**Why base64?**
- Hides implementation details
- Prevents client from manipulating positions
- Allows changing cursor format without breaking clients

## 🔧 Customizing Pagination

```csharp
// Set default and max page size
[UsePaging(
    DefaultPageSize = 10,
    MaxPageSize = 50,
    IncludeTotalCount = true
)]
public IQueryable<Book> GetPaginatedBooks([Service] BookRepository repository)
    => repository.GetAllBooks().AsQueryable();
```

## 🔑 Key Takeaways

1. **Cursor-based**: Uses cursors instead of page numbers
2. **Stable**: Works correctly even when data changes
3. **Connection pattern**: Edges, nodes, pageInfo
4. **Bidirectional**: Supports forward and backward traversal
5. **Automatic**: Hot Chocolate generates pagination types

## 💡 Interview Question

**Q: Why does GraphQL use cursor-based pagination instead of offset-based?**

**A:** Cursor-based pagination solves several problems:

1. **Stability**: If items are added/removed, offset pagination shows duplicates or skips items. Cursors are tied to specific items.

2. **Performance**: `OFFSET 10000` requires scanning 10,000 rows. Cursor-based uses `WHERE id > cursor` which is O(1) with an index.

3. **Real-time data**: In live-updating lists, offset becomes meaningless. Cursors remain valid.

**Example of the offset problem:**
```
Initial: [A, B, C, D, E] → Page 1 (offset 0, limit 2): [A, B]
Delete A
List: [B, C, D, E]       → Page 2 (offset 2, limit 2): [D, E]
                          → Skipped C!
```

With cursors:
```
After cursor for B: [C, D] → Correctly shows next items
```

---

**Next Step:** [Step 9: DataLoader →](./Step09-DataLoader.md)
