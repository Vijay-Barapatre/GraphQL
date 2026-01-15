namespace GraphQL.Learning.Api.Models;

/// <summary>
/// Represents a book in our book store.
/// 
/// LEARNING NOTE - Step 2: Object Types
/// =====================================
/// This is the main entity in our GraphQL schema. A Book has:
/// - Scalar fields (Id, Title, Price, etc.)
/// - Object field (Author - a nested object type)
/// - List field (Reviews - a list of nested objects)
/// 
/// GraphQL Schema Generated:
/// ```graphql
/// type Book {
///   id: Int!
///   title: String!
///   description: String
///   price: Decimal!
///   authorId: Int!
///   author: Author!
///   publishedDate: DateTime!
///   isbn: String!
///   genre: String!
///   reviews: [Review!]!
/// }
/// ```
/// </summary>
public class Book
{
    /// <summary>
    /// Unique identifier for the book.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The book's title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Optional description of the book.
    /// 
    /// LEARNING NOTE:
    /// Nullable types (string?) become nullable in GraphQL schema.
    /// String? → String (not String!)
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The price of the book in dollars.
    /// decimal maps to GraphQL's Decimal scalar type.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Foreign key to the Author.
    /// Used for DataLoader batching in Step 9.
    /// </summary>
    public int AuthorId { get; set; }

    /// <summary>
    /// Navigation property - the author who wrote this book.
    /// </summary>
    public Author? Author { get; set; }

    /// <summary>
    /// The date the book was published.
    /// </summary>
    public DateTime PublishedDate { get; set; }

    /// <summary>
    /// International Standard Book Number (ISBN).
    /// </summary>
    public string Isbn { get; set; } = string.Empty;

    /// <summary>
    /// The genre/category of the book.
    /// </summary>
    public string Genre { get; set; } = string.Empty;

    /// <summary>
    /// Collection of reviews for this book.
    /// Demonstrates one-to-many relationships in GraphQL.
    /// </summary>
    public List<Review> Reviews { get; set; } = new();
}
