# Step 1: Hello World Query 🚀

Welcome to your first GraphQL query! This step introduces the absolute basics.

## 🎯 Learning Objective
Understand how to create a simple GraphQL query and test it in the GraphQL IDE.

## 📖 Concept

A **Query** in GraphQL is a read operation - it fetches data from the server. Unlike REST where you hit different URLs for different resources, GraphQL has a single endpoint (`/graphql`) and you specify exactly what data you want in the query.

```mermaid
graph LR
    subgraph Client
        A[GraphQL Query]
    end
    subgraph Server
        B["/graphql endpoint"]
        C[Query Resolver]
    end
    A -->|POST| B
    B --> C
    C -->|Response| A
    
    style A fill:#e1f5fe
    style B fill:#fff3e0
    style C fill:#e8f5e9
```

## 🔧 Implementation

The Query class is defined in `GraphQL/Queries/Query.cs`:

```csharp
public class Query
{
    // This becomes the "hello" field in GraphQL schema
    public string Hello() => "Hello, GraphQL World! 🚀";
}
```

**Magic Conversion:**
- Method name `Hello()` → GraphQL field `hello`
- Return type `string` → GraphQL type `String!`

## 🧪 Try It!

1. **Run the API:**
   ```bash
   dotnet run --project src/GraphQL.Learning.Api
   ```

2. **Open GraphQL IDE:**
   Navigate to `https://localhost:5001/graphql`

3. **Execute your first query:**
   ```graphql
   query {
     hello
   }
   ```

4. **Expected Response:**
   ```json
   {
     "data": {
       "hello": "Hello, GraphQL World! 🚀"
     }
   }
   ```

## 🔑 Key Takeaways

| REST | GraphQL |
|------|---------|
| GET /api/hello | query { hello } |
| Multiple endpoints | Single endpoint |
| Server decides response shape | Client decides response shape |

## 💡 Interview Question

**Q: What is the difference between a Query and a Mutation in GraphQL?**

**A:** Queries are for reading data (like GET in REST), while Mutations are for modifying data (like POST, PUT, DELETE in REST). Additionally, multiple queries in a request can be executed in parallel, but mutations are always executed sequentially to maintain data consistency.

---

**Next Step:** [Step 2: Object Types →](./Step02-ObjectTypes.md)
