namespace GraphQL.Learning.Api.Models;

/// <summary>
/// Represents a review for a book.
/// 
/// LEARNING NOTE - Step 2: Object Types
/// =====================================
/// Reviews demonstrate nested object types in GraphQL.
/// A query like this is possible:
/// 
/// ```graphql
/// query {
///   book(id: 1) {
///     title
///     reviews {
///       rating
///       comment
///     }
///   }
/// }
/// ```
/// 
/// This is the power of GraphQL - clients can request exactly
/// the nested data they need in a single query!
/// </summary>
public class Review
{
    /// <summary>
    /// Unique identifier for the review.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Foreign key to the book being reviewed.
    /// </summary>
    public int BookId { get; set; }

    /// <summary>
    /// Navigation property - the book being reviewed.
    /// </summary>
    public Book? Book { get; set; }

    /// <summary>
    /// Name of the person who wrote the review.
    /// </summary>
    public string ReviewerName { get; set; } = string.Empty;

    /// <summary>
    /// The comment/text of the review.
    /// </summary>
    public string Comment { get; set; } = string.Empty;

    /// <summary>
    /// Rating from 1 to 5 stars.
    /// 
    /// LEARNING NOTE:
    /// In a production app, you might use an enum for this:
    /// enum Rating { ONE, TWO, THREE, FOUR, FIVE }
    /// 
    /// Hot Chocolate supports C# enums and converts them 
    /// automatically to GraphQL enum types!
    /// </summary>
    public int Rating { get; set; }

    /// <summary>
    /// When the review was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
