# 🚀 GraphQL Learning Project - .NET 8

A comprehensive step-by-step tutorial for learning GraphQL with .NET 8 and Hot Chocolate.

![.NET 8](https://img.shields.io/badge/.NET-8.0-purple)
![Hot Chocolate](https://img.shields.io/badge/Hot%20Chocolate-14.1-green)
![License](https://img.shields.io/badge/License-MIT-blue)

## 📋 Table of Contents

- [Overview](#-overview)
- [Quick Start](#-quick-start)
- [Learning Path](#-learning-path)
- [Project Structure](#-project-structure)
- [Sample Queries](#-sample-queries)
- [Technologies](#-technologies)

## 🎯 Overview

This project teaches GraphQL from absolute basics to advanced patterns using a **Book Store** domain with Books, Authors, and Reviews.

### What You'll Learn

| Step | Topic | Concept |
|------|-------|---------|
| 1 | Hello World | Your first GraphQL query |
| 2 | Object Types | Complex types and nested data |
| 3 | Arguments | Query parameters and variables |
| 4 | Mutations | Create, Update, Delete operations |
| 5 | Input Types | Structured input objects |
| 6 | Subscriptions | Real-time updates via WebSocket |
| 7 | Filtering | Automatic filtering and sorting |
| 8 | Pagination | Cursor-based pagination |
| 9 | DataLoader | Solving the N+1 problem |
| 10 | Error Handling | GraphQL error patterns |

## ⚡ Quick Start

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- A modern browser (Chrome, Edge, Firefox)

### Run the Project

```bash
# Clone and navigate
cd GraphQL

# Restore packages
dotnet restore

# Run the API
dotnet run --project src/GraphQL.Learning.Api
```

### Open GraphQL IDE

Navigate to: **https://localhost:5001/graphql**

This opens **Banana Cake Pop**, Hot Chocolate's built-in GraphQL IDE.

### Try Your First Query

```graphql
query {
  hello
}
```

## 📚 Learning Path

Follow the documentation in order for the best learning experience:

1. 📖 [Step 1: Hello World](src/GraphQL.Learning.Api/Docs/Step01-HelloWorld.md)
2. 📖 [Step 2: Object Types](src/GraphQL.Learning.Api/Docs/Step02-ObjectTypes.md)
3. 📖 [Step 3: Arguments & Variables](src/GraphQL.Learning.Api/Docs/Step03-Arguments.md)
4. 📖 [Step 4: Mutations](src/GraphQL.Learning.Api/Docs/Step04-Mutations.md)
5. 📖 [Step 5: Input Types](src/GraphQL.Learning.Api/Docs/Step05-InputTypes.md)
6. 📖 [Step 6: Subscriptions](src/GraphQL.Learning.Api/Docs/Step06-Subscriptions.md)
7. 📖 [Step 7: Filtering & Sorting](src/GraphQL.Learning.Api/Docs/Step07-Filtering.md)
8. 📖 [Step 8: Pagination](src/GraphQL.Learning.Api/Docs/Step08-Pagination.md)
9. 📖 [Step 9: DataLoader](src/GraphQL.Learning.Api/Docs/Step09-DataLoader.md)
10. 📖 [Step 10: Error Handling](src/GraphQL.Learning.Api/Docs/Step10-ErrorHandling.md)

## 📁 Project Structure

```
GraphQL/
├── GraphQL.Learning.sln           # Solution file
├── README.md                      # This file
└── src/
    └── GraphQL.Learning.Api/
        ├── Program.cs             # Server configuration
        ├── Models/                # Domain models
        │   ├── Author.cs
        │   ├── Book.cs
        │   └── Review.cs
        ├── Data/                  # Data access
        │   └── BookRepository.cs
        ├── GraphQL/               # GraphQL layer
        │   ├── Queries/
        │   │   └── Query.cs
        │   ├── Mutations/
        │   │   └── Mutation.cs
        │   ├── Subscriptions/
        │   │   └── Subscription.cs
        │   ├── Types/
        │   │   ├── AuthorType.cs
        │   │   ├── BookType.cs
        │   │   └── ReviewType.cs
        │   └── DataLoaders/
        │       └── AuthorDataLoader.cs
        └── Docs/                  # Learning documentation
            ├── Step01-HelloWorld.md
            ├── Step02-ObjectTypes.md
            └── ... (all 10 steps)
```

## 🧪 Sample Queries

### Query: Get All Books with Authors
```graphql
query GetBooks {
  books {
    id
    title
    price
    author {
      name
    }
  }
}
```

### Query: Get Specific Book
```graphql
query GetBook($id: Int!) {
  book(id: $id) {
    id
    title
    description
    reviews {
      rating
      comment
    }
  }
}
```

### Mutation: Add a Book
```graphql
mutation AddBook {
  addBook(input: {
    title: "New Book"
    description: "A great book"
    price: 29.99
    authorId: 1
    isbn: "978-0000000000"
    genre: "Programming"
  }) {
    book {
      id
      title
    }
    error {
      message
    }
  }
}
```

### Subscription: Real-time Updates
```graphql
subscription OnBookAdded {
  bookAdded {
    id
    title
    author {
      name
    }
  }
}
```

### Query: Filtering and Pagination
```graphql
query FilteredBooks {
  filteredBooks(
    where: { price: { gte: 30 } }
    order: { title: ASC }
  ) {
    title
    price
  }
}

query PaginatedBooks {
  paginatedBooks(first: 2) {
    edges {
      node {
        title
      }
    }
    pageInfo {
      hasNextPage
    }
  }
}
```

## 🛠️ Technologies

| Technology | Purpose |
|------------|---------|
| **.NET 8** | Runtime |
| **Hot Chocolate 14** | GraphQL Server |
| **Banana Cake Pop** | GraphQL IDE |
| **WebSocket** | Subscriptions |

## 📖 Key Concepts

### GraphQL vs REST

| Aspect | REST | GraphQL |
|--------|------|---------|
| Endpoints | Multiple | Single |
| Data shape | Fixed | Client-defined |
| Over-fetching | Common | Never |
| Under-fetching | Common | Never |
| Real-time | Polling/SSE | Subscriptions |
| Versioning | URL-based | Schema evolution |

### GraphQL Operations

```
┌─────────────┬─────────────────────────────────────┐
│  Query      │  Read data (like GET)               │
├─────────────┼─────────────────────────────────────┤
│  Mutation   │  Modify data (like POST/PUT/DELETE) │
├─────────────┼─────────────────────────────────────┤
│  Subscription│ Real-time updates (WebSocket)      │
└─────────────┴─────────────────────────────────────┘
```

## 🎓 Next Steps

After completing this tutorial:

1. **Add Authentication** - Integrate ASP.NET Core Identity
2. **Database Integration** - Connect to SQL Server with EF Core
3. **Deploy to Azure** - Azure App Service + Azure SQL
4. **Explore Federation** - GraphQL Federation for microservices
5. **Performance** - Query complexity analysis and caching

## 📝 License

This project is for educational purposes. Feel free to use and modify!

---

**Happy Learning!** 🎉

For questions, refer to the [Hot Chocolate Documentation](https://chillicream.com/docs/hotchocolate).
