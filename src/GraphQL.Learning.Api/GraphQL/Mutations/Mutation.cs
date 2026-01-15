using GraphQL.Learning.Api.Data;
using GraphQL.Learning.Api.Models;
using HotChocolate.Subscriptions;

namespace GraphQL.Learning.Api.GraphQL.Mutations;

/// <summary>
/// The root Mutation type for our GraphQL schema.
/// 
/// LEARNING NOTE - Step 4: Mutations
/// ==================================
/// Mutations are used for Create, Update, and Delete operations.
/// They are the GraphQL equivalent of POST, PUT, PATCH, DELETE in REST.
/// 
/// Key Differences from Queries:
/// 1. Mutations are executed SEQUENTIALLY (one after another)
/// 2. Queries are executed in PARALLEL
/// 3. Mutations should be idempotent when possible
/// 
/// GraphQL Schema Generated:
/// ```graphql
/// type Mutation {
///   addBook(input: AddBookInput!): AddBookPayload!
///   updateBook(input: UpdateBookInput!): UpdateBookPayload!
///   deleteBook(id: Int!): DeleteBookPayload!
///   addReview(input: AddReviewInput!): AddReviewPayload!
/// }
/// ```
/// </summary>
public class Mutation
{
    /// <summary>
    /// STEP 4: Basic Mutation - Add Book
    /// ===================================
    /// Creates a new book and returns it.
    /// 
    /// Example Mutation:
    /// ```graphql
    /// mutation AddBook {
    ///   addBook(input: {
    ///     title: "The Pragmatic Programmer"
    ///     description: "Your Journey to Mastery"
    ///     price: 49.99
    ///     authorId: 1
    ///     isbn: "978-0135957059"
    ///     genre: "Software Engineering"
    ///   }) {
    ///     book {
    ///       id
    ///       title
    ///       author {
    ///         name
    ///       }
    ///     }
    ///   }
    /// }
    /// ```
    /// 
    /// LEARNING NOTE:
    /// - We use an Input type (AddBookInput) for complex inputs
    /// - We return a Payload type with the created book
    /// - This follows the "Input Object" pattern recommended by GraphQL
    /// </summary>
    public async Task<AddBookPayload> AddBook(
        AddBookInput input,
        [Service] BookRepository repository,
        [Service] ITopicEventSender eventSender)
    {
        try
        {
            var book = repository.AddBook(
                input.Title,
                input.Description,
                input.Price,
                input.AuthorId,
                input.Isbn,
                input.Genre
            );

            // STEP 6: Publish event for subscriptions
            await eventSender.SendAsync(nameof(Subscription.BookAdded), book);

            return new AddBookPayload(book);
        }
        catch (ArgumentException ex)
        {
            return new AddBookPayload(new UserError(ex.Message, "INVALID_INPUT"));
        }
    }

    /// <summary>
    /// STEP 4: Update Mutation
    /// ========================
    /// Updates an existing book.
    /// 
    /// Example Mutation:
    /// ```graphql
    /// mutation UpdateBook {
    ///   updateBook(input: {
    ///     id: 1
    ///     price: 44.99
    ///     title: "Clean Code: Updated Edition"
    ///   }) {
    ///     book {
    ///       id
    ///       title
    ///       price
    ///     }
    ///   }
    /// }
    /// ```
    /// </summary>
    public UpdateBookPayload UpdateBook(
        UpdateBookInput input,
        [Service] BookRepository repository)
    {
        var book = repository.UpdateBook(
            input.Id,
            input.Title,
            input.Description,
            input.Price,
            input.Genre
        );

        if (book == null)
        {
            return new UpdateBookPayload(
                new UserError($"Book with ID {input.Id} not found", "BOOK_NOT_FOUND"));
        }

        return new UpdateBookPayload(book);
    }

    /// <summary>
    /// STEP 4: Delete Mutation
    /// ========================
    /// Deletes a book by ID.
    /// 
    /// Example Mutation:
    /// ```graphql
    /// mutation DeleteBook {
    ///   deleteBook(id: 1) {
    ///     success
    ///     message
    ///   }
    /// }
    /// ```
    /// 
    /// LEARNING NOTE:
    /// For delete operations, we return a success flag and message
    /// instead of the deleted entity (which no longer exists).
    /// </summary>
    public DeleteBookPayload DeleteBook(
        int id,
        [Service] BookRepository repository)
    {
        var success = repository.DeleteBook(id);

        if (!success)
        {
            return new DeleteBookPayload(false, $"Book with ID {id} not found");
        }

        return new DeleteBookPayload(true, $"Book with ID {id} successfully deleted");
    }

    /// <summary>
    /// STEP 4: Add Review Mutation
    /// ============================
    /// Adds a review to a book.
    /// 
    /// Example Mutation:
    /// ```graphql
    /// mutation AddReview {
    ///   addReview(input: {
    ///     bookId: 1
    ///     reviewerName: "Tech Reader"
    ///     comment: "Excellent book for beginners!"
    ///     rating: 5
    ///   }) {
    ///     review {
    ///       id
    ///       rating
    ///       comment
    ///       book {
    ///         title
    ///       }
    ///     }
    ///   }
    /// }
    /// ```
    /// </summary>
    public AddReviewPayload AddReview(
        AddReviewInput input,
        [Service] BookRepository repository)
    {
        try
        {
            var review = repository.AddReview(
                input.BookId,
                input.ReviewerName,
                input.Comment,
                input.Rating
            );

            return new AddReviewPayload(review);
        }
        catch (ArgumentException ex)
        {
            return new AddReviewPayload(new UserError(ex.Message, "INVALID_INPUT"));
        }
    }
}

#region Input Types
/// <summary>
/// STEP 5: Input Types
/// ====================
/// Input types are special types used only for mutation arguments.
/// They allow complex, nested input structures.
/// 
/// GraphQL Schema:
/// ```graphql
/// input AddBookInput {
///   title: String!
///   description: String
///   price: Decimal!
///   authorId: Int!
///   isbn: String!
///   genre: String!
/// }
/// ```
/// 
/// BEST PRACTICES:
/// 1. Use 'Input' suffix for input types
/// 2. All fields should be explicitly typed
/// 3. Use nullable types for optional fields
/// </summary>
public record AddBookInput(
    string Title,
    string? Description,
    decimal Price,
    int AuthorId,
    string Isbn,
    string Genre
);

/// <summary>
/// Input type for updating a book.
/// All fields except Id are optional.
/// </summary>
public record UpdateBookInput(
    int Id,
    string? Title = null,
    string? Description = null,
    decimal? Price = null,
    string? Genre = null
);

/// <summary>
/// Input type for adding a review.
/// </summary>
public record AddReviewInput(
    int BookId,
    string ReviewerName,
    string Comment,
    int Rating
);
#endregion

#region Payload Types
/// <summary>
/// STEP 10: Error Handling - Payload Pattern
/// ==========================================
/// Payload types wrap mutation results and can include errors.
/// This is the recommended pattern for GraphQL mutations.
/// 
/// Advantages:
/// 1. Consistent response structure
/// 2. Clear separation of success/error cases
/// 3. Multiple errors can be returned
/// 4. Client-friendly error handling
/// </summary>
public class AddBookPayload
{
    public Book? Book { get; }
    public UserError? Error { get; }

    public AddBookPayload(Book book)
    {
        Book = book;
    }

    public AddBookPayload(UserError error)
    {
        Error = error;
    }
}

public class UpdateBookPayload
{
    public Book? Book { get; }
    public UserError? Error { get; }

    public UpdateBookPayload(Book book)
    {
        Book = book;
    }

    public UpdateBookPayload(UserError error)
    {
        Error = error;
    }
}

public class DeleteBookPayload
{
    public bool Success { get; }
    public string Message { get; }

    public DeleteBookPayload(bool success, string message)
    {
        Success = success;
        Message = message;
    }
}

public class AddReviewPayload
{
    public Review? Review { get; }
    public UserError? Error { get; }

    public AddReviewPayload(Review review)
    {
        Review = review;
    }

    public AddReviewPayload(UserError error)
    {
        Error = error;
    }
}
#endregion

#region Error Types
/// <summary>
/// STEP 10: Custom Error Type
/// ===========================
/// Represents a user-facing error with a message and code.
/// 
/// LEARNING NOTE:
/// GraphQL has two types of errors:
/// 1. System errors (network, syntax) - returned in "errors" array
/// 2. Business errors (validation) - returned in payload
/// 
/// This UserError represents business/validation errors.
/// </summary>
public record UserError(string Message, string Code);
#endregion
