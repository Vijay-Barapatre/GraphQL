using GraphQL.Learning.Api.Data;
using GraphQL.Learning.Api.Models;

namespace GraphQL.Learning.Api.GraphQL.DataLoaders;

/// <summary>
/// STEP 9: DataLoader - Solving the N+1 Problem
/// =============================================
/// DataLoader is a pattern for batching and caching database requests.
/// 
/// THE N+1 PROBLEM:
/// ================
/// Without DataLoader, fetching books with authors would cause:
/// ```
/// Query: SELECT * FROM Books                    -- 1 query
/// For each book:
///   Query: SELECT * FROM Authors WHERE Id = ?   -- N queries (one per book)
/// ```
/// 
/// With 100 books, that's 101 queries! This is terrible for performance.
/// 
/// THE SOLUTION:
/// =============
/// DataLoader batches all author requests:
/// ```
/// Query: SELECT * FROM Books                    -- 1 query
/// Query: SELECT * FROM Authors WHERE Id IN (?)  -- 1 batched query
/// ```
/// 
/// Now it's just 2 queries regardless of how many books!
/// 
/// HOW IT WORKS:
/// 1. GraphQL collects all AuthorId values needed
/// 2. Passes them to DataLoader in a single batch
/// 3. DataLoader fetches all authors at once
/// 4. Results are cached for the request duration
/// </summary>
public class AuthorBatchDataLoader : BatchDataLoader<int, Author>
{
    private readonly BookRepository _repository;

    /// <summary>
    /// Constructor receives the repository and DataLoader options.
    /// 
    /// LEARNING NOTE:
    /// - IBatchScheduler controls when batches are executed
    /// - DataLoaderOptions configures caching behavior
    /// </summary>
    public AuthorBatchDataLoader(
        BookRepository repository,
        IBatchScheduler batchScheduler,
        DataLoaderOptions? options = null)
        : base(batchScheduler, options)
    {
        _repository = repository;
    }

    /// <summary>
    /// Loads authors for all requested IDs in a single batch.
    /// 
    /// LEARNING NOTE:
    /// This method is called ONCE with ALL the author IDs
    /// that are needed for the current request, not once per ID!
    /// 
    /// Example:
    /// If query requests 10 books, LoadBatchAsync receives:
    /// keys = [1, 2, 3] (unique author IDs from those 10 books)
    /// 
    /// We return a dictionary mapping each ID to its Author.
    /// </summary>
    protected override async Task<IReadOnlyDictionary<int, Author>> LoadBatchAsync(
        IReadOnlyList<int> keys,
        CancellationToken cancellationToken)
    {
        // In a real app, this would be:
        // await _context.Authors.Where(a => keys.Contains(a.Id)).ToListAsync()
        
        // Simulate async operation
        await Task.Yield();

        // Fetch all authors for the requested IDs
        var authors = _repository.GetAuthorsByIds(keys);

        // Return as dictionary: AuthorId → Author
        return authors.ToDictionary(a => a.Id);
    }
}

/// <summary>
/// DataLoader for loading books by AuthorId.
/// This is a GroupDataLoader because one author can have multiple books.
/// </summary>
public class BooksByAuthorDataLoader : GroupedDataLoader<int, Book>
{
    private readonly BookRepository _repository;

    public BooksByAuthorDataLoader(
        BookRepository repository,
        IBatchScheduler batchScheduler,
        DataLoaderOptions? options = null)
        : base(batchScheduler, options)
    {
        _repository = repository;
    }

    /// <summary>
    /// Groups books by AuthorId.
    /// 
    /// LEARNING NOTE:
    /// GroupedDataLoader is used when there's a one-to-many relationship.
    /// One author → Many books
    /// 
    /// Returns ILookup which is like a dictionary but allows multiple values per key.
    /// </summary>
    protected override async Task<ILookup<int, Book>> LoadGroupedBatchAsync(
        IReadOnlyList<int> keys,
        CancellationToken cancellationToken)
    {
        await Task.Yield();

        var allBooks = _repository.GetAllBooks()
            .Where(b => keys.Contains(b.AuthorId));

        return allBooks.ToLookup(b => b.AuthorId);
    }
}
