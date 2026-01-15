namespace GraphQL.Learning.Api.Models;

/// <summary>
/// Represents an author who writes books.
/// 
/// LEARNING NOTE - Step 2: Object Types
/// =====================================
/// This is a plain C# class (POCO) that represents our domain model.
/// In GraphQL, this will be exposed as an "Object Type" which clients can query.
/// 
/// Key Concepts:
/// - Each property becomes a "field" in the GraphQL schema
/// - Hot Chocolate automatically maps C# types to GraphQL types:
///   - int → Int!
///   - string → String!
///   - List<T> → [T!]!
/// </summary>
public class Author
{
    /// <summary>
    /// Unique identifier for the author.
    /// In GraphQL, this becomes: id: Int!
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The author's full name.
    /// In GraphQL, this becomes: name: String!
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// A short biography of the author.
    /// In GraphQL, this becomes: biography: String!
    /// </summary>
    public string Biography { get; set; } = string.Empty;

    /// <summary>
    /// The date the author was born.
    /// In GraphQL, Date is a scalar type.
    /// </summary>
    public DateTime BirthDate { get; set; }

    /// <summary>
    /// Navigation property - the books written by this author.
    /// 
    /// LEARNING NOTE:
    /// This creates a relationship in the GraphQL schema:
    /// Author → Books (one-to-many)
    /// 
    /// We'll resolve this using DataLoader in Step 9 to avoid N+1 queries.
    /// </summary>
    public List<Book> Books { get; set; } = new();
}
