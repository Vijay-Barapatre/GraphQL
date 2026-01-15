using GraphQL.Learning.Api.Data;
using GraphQL.Learning.Api.GraphQL.DataLoaders;
using GraphQL.Learning.Api.Models;

namespace GraphQL.Learning.Api.GraphQL.Types;

/// <summary>
/// GraphQL type configuration for Book.
/// 
/// LEARNING NOTE - Step 2: Object Types
/// =====================================
/// This is the most important type in our schema.
/// It demonstrates:
/// - Field descriptions
/// - Related object resolution (Author)
/// - Using DataLoader for efficient data loading
/// </summary>
public class BookType : ObjectType<Book>
{
    protected override void Configure(IObjectTypeDescriptor<Book> descriptor)
    {
        descriptor.Description("Represents a book in the book store.");

        descriptor
            .Field(b => b.Id)
            .Description("The unique identifier of the book.");

        descriptor
            .Field(b => b.Title)
            .Description("The title of the book.");

        descriptor
            .Field(b => b.Description)
            .Description("A brief description of the book's content.");

        descriptor
            .Field(b => b.Price)
            .Description("The price of the book in USD.");

        descriptor
            .Field(b => b.Isbn)
            .Description("The International Standard Book Number.");

        descriptor
            .Field(b => b.Genre)
            .Description("The genre or category of the book.");

        descriptor
            .Field(b => b.PublishedDate)
            .Description("The date the book was published.");

        // Hide the AuthorId field from GraphQL schema
        // Clients should use the 'author' field instead
        descriptor
            .Field(b => b.AuthorId)
            .Description("Foreign key to the author (use 'author' field for full data).");

        // Configure the Author field to use DataLoader
        descriptor
            .Field(b => b.Author)
            .Description("The author who wrote this book.")
            .ResolveWith<BookResolvers>(r => r.GetAuthor(default!, default!));

        // Configure the Reviews field
        descriptor
            .Field(b => b.Reviews)
            .Description("Reviews for this book.")
            .ResolveWith<BookResolvers>(r => r.GetReviews(default!, default!));
    }

    /// <summary>
    /// Resolver methods for Book type.
    /// </summary>
    private class BookResolvers
    {
        /// <summary>
        /// Resolves the author using DataLoader.
        /// 
        /// STEP 9: DataLoader
        /// This automatically batches all author requests!
        /// </summary>
        public async Task<Author> GetAuthor(
            [Parent] Book book,
            AuthorBatchDataLoader dataLoader)
        {
            return await dataLoader.LoadAsync(book.AuthorId);
        }

        /// <summary>
        /// Resolves reviews for the book.
        /// In a real app, this would also use a DataLoader.
        /// </summary>
        public IEnumerable<Review> GetReviews(
            [Parent] Book book,
            [Service] BookRepository repository)
        {
            return repository.GetReviewsByBookId(book.Id);
        }
    }
}
