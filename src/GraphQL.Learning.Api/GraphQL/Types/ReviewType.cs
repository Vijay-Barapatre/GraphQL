using GraphQL.Learning.Api.Models;

namespace GraphQL.Learning.Api.GraphQL.Types;

/// <summary>
/// GraphQL type configuration for Review.
/// 
/// LEARNING NOTE - Step 2: Object Types
/// =====================================
/// Reviews demonstrate nested objects within the Book type.
/// </summary>
public class ReviewType : ObjectType<Review>
{
    protected override void Configure(IObjectTypeDescriptor<Review> descriptor)
    {
        descriptor.Description("Represents a review for a book.");

        descriptor
            .Field(r => r.Id)
            .Description("The unique identifier of the review.");

        descriptor
            .Field(r => r.ReviewerName)
            .Description("The name of the person who wrote the review.");

        descriptor
            .Field(r => r.Comment)
            .Description("The review text/comment.");

        descriptor
            .Field(r => r.Rating)
            .Description("Rating from 1 to 5 stars.");

        descriptor
            .Field(r => r.CreatedAt)
            .Description("When the review was created.");

        // Hide BookId - clients should navigate from Book to Reviews
        descriptor
            .Field(r => r.BookId)
            .Description("The ID of the book being reviewed.");

        // Ignore the navigation property to prevent circular references
        descriptor.Ignore(r => r.Book);
    }
}
